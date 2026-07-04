using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace NelerOluyor.Backend.Services;

public class EmailService : IEmailService
{
    private readonly SmtpSettings _smtpSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<SmtpSettings> smtpSettings, ILogger<EmailService> logger)
    {
        _smtpSettings = smtpSettings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            if (string.IsNullOrEmpty(_smtpSettings.Host))
            {
                _logger.LogWarning("SMTP Host is not configured. Email to {to} was skipped. Body: {body}", to, body);
                return; // mock mode
            }

            var mailMessage = new MailMessage()
            {
                From = new MailAddress(_smtpSettings.From),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(to);

            using var smtpClient = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port);
            smtpClient.Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password);
            smtpClient.EnableSsl = _smtpSettings.EnableSsl;

            await smtpClient.SendMailAsync(mailMessage);
            _logger.LogInformation("Email successfully sent to: {to}", to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email to {to}", to);
            throw;
        }
    }

    public async Task SendPasswordResetEmailAsync(string email, string username, string passwordResetToken)
    {
        const string subject = "NelerOluyor - Şifre Sıfırlama";
        var body = $$"""
            <!DOCTYPE html>
            <html>
            <head>
                <style>
                    body { font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px; }
                    .header { background-color: #000; color: white; padding: 20px; text-align: center; border-radius: 5px; }
                    .content { background-color: #f9f9f9; padding: 20px; border-radius: 5px; margin: 20px 0; }
                    .footer { text-align: center; font-size: 12px; color: #666; margin-top: 20px; }
                </style>
            </head>
            <body>
                <div class='header'><h2>Şifre Sıfırlama</h2></div>
                <div class='content'>
                    <p>Merhaba {{username}},</p>
                    <p>Şifrenizi sıfırlamak için aşağıdaki kodu kullanabilirsiniz:</p>
                    <h1 style="text-align:center; letter-spacing: 2px;">{{passwordResetToken}}</h1>
                    <p><strong>Önemli:</strong> Bu kod 2 saat süreyle geçerlidir.</p>
                </div>
                <div class='footer'><p>NelerOluyor</p></div>
            </body>
            </html>
            """;

        await SendEmailAsync(email, subject, body);
    }
}
