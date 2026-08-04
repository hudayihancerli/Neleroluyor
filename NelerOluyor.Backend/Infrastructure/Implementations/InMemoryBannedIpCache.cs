using System.Collections.Frozen;
using Microsoft.EntityFrameworkCore;
using NelerOluyor.Backend.Infrastructure.Interfaces;
using NelerOluyor.Models;

namespace NelerOluyor.Backend.Infrastructure.Implementations;

/// <summary>
/// Yasaklı IP adreslerini bellekte FrozenSet olarak tutar.
/// Her HTTP isteğinde DB sorgusu yapılması yerine O(1) bellekten okuma yapılır.
/// IP listesi periyodik olarak (veya talep üzerine) RefreshAsync ile güncellenir.
/// </summary>
public class InMemoryBannedIpCache : IBannedIpCache
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<InMemoryBannedIpCache> _logger;
    private volatile FrozenSet<string> _bannedIps = FrozenSet<string>.Empty;

    public InMemoryBannedIpCache(IServiceProvider serviceProvider, ILogger<InMemoryBannedIpCache> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;

        // İlk yükleme — fire-and-forget ile başlangıçta listeyi çek
        _ = RefreshAsync();
    }

    public Task<bool> IsBannedAsync(string ipAddress)
    {
        return Task.FromResult(_bannedIps.Contains(ipAddress));
    }

    public async Task RefreshAsync()
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var ips = await db.BannedIps
                .Select(b => b.IpAddress)
                .ToListAsync();

            _bannedIps = ips.ToFrozenSet();

            _logger.LogInformation("BannedIp cache refreshed. {Count} IPs loaded.", ips.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to refresh BannedIp cache.");
        }
    }
}
