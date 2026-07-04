using System.ComponentModel.DataAnnotations;

namespace NelerOluyor.Backend.Services;

public class SmtpSettings
{
    public const string Name = "Smtp";
    
    [Required]
    public string From { get; set; } = string.Empty;
    
    [Required]
    public string Host { get; set; } = string.Empty;
    
    [Required]
    public int Port { get; set; }
    
    [Required]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    public string Password { get; set; } = string.Empty;
    
    public bool EnableSsl { get; set; } = true;
}
