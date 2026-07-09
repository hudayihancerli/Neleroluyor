namespace NelerOluyor.Backend.Settings;

public class JwtSettings
{
    public const string Name = "Token";
    
    public string SecurityKey { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
}
