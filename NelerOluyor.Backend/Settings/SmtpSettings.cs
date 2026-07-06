using System.ComponentModel.DataAnnotations;

namespace NelerOluyor.Backend.Settings;

public class SmtpSettings
{
    public const string Name = "Smtp";
    
    [Required]
    public string From { get; init; } = string.Empty;
    
    [Required]
    public string Host { get; init; } = string.Empty;
    
    [Required]
    public int Port { get; init; }
    
    [Required]
    public string Username { get; init; } = string.Empty;
    
    [Required]
    public string Password { get; init; } = string.Empty;
    
    public bool EnableSsl { get; init; } = true;
}
