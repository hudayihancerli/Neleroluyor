namespace NelerOluyor.Backend.Services;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendPasswordResetEmailAsync(string email, string username, string passwordResetToken);
}
