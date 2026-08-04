#!/usr/bin/env -S dotnet --
#:sdk Microsoft.NET.Sdk.Web
#:package MailKit@4.10.0
#:package protobuf-net@3.2.30
#:package Microsoft.Extensions.Hosting.Systemd@9.0.0
#:property JsonSerializerIsReflectionEnabledByDefault=true

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProtoBuf;
using ProtoBuf.Meta;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components;
using MiniGmail;

[ProtoContract]
public class EmailMessage
{
    [ProtoMember(1)] public string Id { get; set; } = Guid.NewGuid().ToString();
    [ProtoMember(2)] public string Folder { get; set; } = "Inbox";
    [ProtoMember(3)] public string From { get; set; } = "";
    [ProtoMember(4)] public string To { get; set; } = "";
    [ProtoMember(5)] public string Subject { get; set; } = "";
    [ProtoMember(6)] public string BodyHtml { get; set; } = "";
    [ProtoMember(7)] public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    [ProtoMember(8)] public uint Uid { get; set; }
}

[ProtoContract]
public class UserSettings
{
    [ProtoMember(1)] public string DisplayName { get; set; } = "My User";
    [ProtoMember(2)] public string Signature { get; set; } = "<br><br><i>Sent from Mini Gmail</i>";
}

public class MailSettings
{
    public ServerSettings Imap { get; set; } = new();
    public ServerSettings Smtp { get; set; } = new();
    
    public class ServerSettings
    {
        public string Host { get; set; } = "";
        public int Port { get; set; }
        public bool UseSsl { get; set; } = true;
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}

public class MailRepository
{
    private readonly string _filePath = "mailstore.bin";
    private readonly ConcurrentDictionary<string, EmailMessage> _store = new();
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly ILogger<MailRepository> _logger;

    public event Action? OnStateChanged;

    public MailRepository(ILogger<MailRepository> logger)
    {
        _logger = logger;
        LoadFromDisk();
    }

    private void LoadFromDisk()
    {
        if (!File.Exists(_filePath)) return;
        
        using var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        while (fs.Position < fs.Length)
        {
            try
            {
                var msg = Serializer.DeserializeWithLengthPrefix<EmailMessage>(fs, PrefixStyle.Base128);
                if (msg != null)
                {
                    _store[msg.Id] = msg; // Upsert
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Corrupt data at position {Position}. Continuing...", fs.Position);
                // Attempt to skip bad bytes or just break depending on severity. For safety, break.
                break;
            }
        }
    }

    public async Task SaveAsync(EmailMessage msg)
    {
        await _lock.WaitAsync();
        try
        {
            _store[msg.Id] = msg;
            using var fs = new FileStream(_filePath, FileMode.Append, FileAccess.Write, FileShare.Read);
            Serializer.SerializeWithLengthPrefix(fs, msg, PrefixStyle.Base128);
            fs.Flush();
        }
        finally
        {
            _lock.Release();
        }
        OnStateChanged?.Invoke();
    }

    public IEnumerable<EmailMessage> GetByFolder(string folder)
    {
        return _store.Values.Where(m => m.Folder.Equals(folder, StringComparison.OrdinalIgnoreCase)).OrderByDescending(m => m.ReceivedAt);
    }
    
    public IEnumerable<EmailMessage> GetAll() => _store.Values;
}

public class SettingsRepository
{
    private readonly string _filePath = "settings.bin";
    private readonly SemaphoreSlim _lock = new(1, 1);
    public UserSettings Current { get; private set; } = new UserSettings();

    public SettingsRepository()
    {
        Load();
    }

    private void Load()
    {
        if (!File.Exists(_filePath)) return;
        try
        {
            using var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read);
            Current = Serializer.Deserialize<UserSettings>(fs) ?? new UserSettings();
        }
        catch { }
    }

    public async Task SaveAsync(UserSettings settings)
    {
        await _lock.WaitAsync();
        try
        {
            Current = settings;
            using var fs = new FileStream(_filePath, FileMode.Create, FileAccess.Write);
            Serializer.Serialize(fs, settings);
        }
        finally
        {
            _lock.Release();
        }
    }
}

public class ImapWorker : BackgroundService
{
    private readonly IOptionsMonitor<MailSettings> _options;
    private readonly MailRepository _repo;
    private readonly ILogger<ImapWorker> _logger;

    public ImapWorker(IOptionsMonitor<MailSettings> options, MailRepository repo, ILogger<ImapWorker> logger)
    {
        _options = options;
        _repo = repo;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var settings = _options.CurrentValue.Imap;
                if (string.IsNullOrEmpty(settings.Host))
                {
                    await Task.Delay(5000, stoppingToken);
                    continue;
                }

                using var client = new ImapClient();
                await client.ConnectAsync(settings.Host, settings.Port, settings.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.Auto, stoppingToken);
                await client.AuthenticateAsync(settings.Username, settings.Password, stoppingToken);
                
                client.Inbox.Open(FolderAccess.ReadWrite);

                CancellationTokenSource? idleCts = null;
                void OnCountChanged(object? sender, EventArgs e) => idleCts?.Cancel();
                client.Inbox.CountChanged += OnCountChanged;

                while (!stoppingToken.IsCancellationRequested && client.IsConnected)
                {
                    int count = client.Inbox.Count;
                    if (count > 0)
                    {
                        var uids = new HashSet<UniqueId>();
                        var unread = await client.Inbox.SearchAsync(MailKit.Search.SearchQuery.NotSeen, stoppingToken);
                        foreach(var u in unread) uids.Add(u);
                        
                        int start = Math.Max(0, count - 10);
                        var recent = await client.Inbox.FetchAsync(start, -1, MessageSummaryItems.UniqueId, stoppingToken);
                        foreach(var msg in recent) uids.Add(msg.UniqueId);

                        var existingUids = _repo.GetAll().Where(m => m.Folder == "Inbox").Select(m => m.Uid).ToHashSet();

                        foreach (var uid in uids)
                        {
                            if (existingUids.Contains(uid.Id)) continue;

                            var message = await client.Inbox.GetMessageAsync(uid, stoppingToken);
                            var emailMsg = new EmailMessage
                            {
                                Folder = "Inbox",
                                Subject = message.Subject ?? "(No Subject)",
                                From = message.From?.ToString() ?? "",
                                To = message.To?.ToString() ?? "",
                                BodyHtml = message.HtmlBody ?? message.TextBody ?? "(No Content)",
                                ReceivedAt = DateTime.UtcNow,
                                Uid = uid.Id
                            };
                            
                            await _repo.SaveAsync(emailMsg);
                            await client.Inbox.AddFlagsAsync(uid, MessageFlags.Seen, true, stoppingToken);
                            existingUids.Add(uid.Id);
                        }
                    }

                    if (client.Capabilities.HasFlag(ImapCapabilities.Idle))
                    {
                        idleCts = new CancellationTokenSource();
                        using var linked = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken, idleCts.Token);
                        linked.CancelAfter(TimeSpan.FromMinutes(9));
                        try { await client.IdleAsync(linked.Token); } catch (OperationCanceledException) { }
                        idleCts.Dispose();
                        idleCts = null;
                    }
                    else
                    {
                        await Task.Delay(30000, stoppingToken);
                        await client.NoOpAsync(stoppingToken);
                    }
                }
                client.Inbox.CountChanged -= OnCountChanged;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "ImapWorker Error");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}

public class SmtpWorker : BackgroundService
{
    private readonly IOptionsMonitor<MailSettings> _options;
    private readonly MailRepository _repo;
    private readonly SettingsRepository _settingsRepo;
    private readonly ILogger<SmtpWorker> _logger;

    public SmtpWorker(IOptionsMonitor<MailSettings> options, MailRepository repo, SettingsRepository settingsRepo, ILogger<SmtpWorker> logger)
    {
        _options = options;
        _repo = repo;
        _settingsRepo = settingsRepo;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var settings = _options.CurrentValue.Smtp;
                if (string.IsNullOrEmpty(settings.Host))
                {
                    await Task.Delay(5000, stoppingToken);
                    continue;
                }

                var outboxMails = _repo.GetByFolder("Outbox").ToList();
                if (outboxMails.Any())
                {
                    using var client = new SmtpClient();
                    await client.ConnectAsync(settings.Host, settings.Port, settings.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.Auto, stoppingToken);
                    await client.AuthenticateAsync(settings.Username, settings.Password, stoppingToken);

                    foreach (var mail in outboxMails)
                    {
                        try
                        {
                            var mimeMsg = new MimeKit.MimeMessage();
                            mimeMsg.From.Add(new MimeKit.MailboxAddress(_settingsRepo.Current.DisplayName, settings.Username));
                            mimeMsg.To.Add(MimeKit.MailboxAddress.Parse(mail.To));
                            mimeMsg.Subject = mail.Subject;
                            
                            var bodyBuilder = new MimeKit.BodyBuilder { HtmlBody = mail.BodyHtml };
                            mimeMsg.Body = bodyBuilder.ToMessageBody();

                            await client.SendAsync(mimeMsg, stoppingToken);
                            
                            mail.Folder = "Sent";
                            await _repo.SaveAsync(mail); // Upsert new state
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to send mail {Id}", mail.Id);
                            mail.Folder = "Failed";
                            await _repo.SaveAsync(mail);
                        }
                    }
                    await client.DisconnectAsync(true, stoppingToken);
                }
                
                await Task.Delay(5000, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "SmtpWorker Error");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Host.UseSystemd();
        builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
        builder.Services.AddSingleton<MailRepository>();
        builder.Services.AddSingleton<SettingsRepository>();
        
        builder.Services.AddHostedService<ImapWorker>();
        builder.Services.AddHostedService<SmtpWorker>();

        builder.Services.AddRazorComponents().AddInteractiveServerComponents();
        
        var app = builder.Build();

        app.UseStaticFiles();
        app.UseAntiforgery();
        app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

        app.Run();
    }
}
