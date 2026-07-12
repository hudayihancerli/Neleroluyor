namespace NelerOluyor.Backend.Services;

public interface IUsernameGeneratorService
{
    string GenerateUsername(string languageCode = "tr");
}
