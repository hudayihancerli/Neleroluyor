using NelerOluyor.Backend.Infrastructure;

namespace NelerOluyor.Backend.Services.Implementations;

public class UsernameGeneratorService(IJsonLocalizer localizer) : IUsernameGeneratorService
{
    public string GenerateUsername(string languageCode = "tr")
    {
        var nounsStr = localizer["UsernameNouns"];
        var verbsStr = localizer["UsernameVerbs"];
        var lettersStr = localizer["UsernameLetters"];

        // Fallback to defaults if missing in json
        if (nounsStr == "UsernameNouns" || string.IsNullOrWhiteSpace(nounsStr))
            nounsStr = "User,Person,Hero";
            
        if (verbsStr == "UsernameVerbs" || string.IsNullOrWhiteSpace(verbsStr))
            verbsStr = "Runs,Jumps,Flies";
            
        if (lettersStr == "UsernameLetters" || string.IsNullOrWhiteSpace(lettersStr))
            lettersStr = "abcdefghijklmnopqrstuvwxyz";

        var nouns = nounsStr.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var verbs = verbsStr.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        // Thread-safe: Random.Shared, instance field yerine kullanılır
        var noun = nouns[Random.Shared.Next(nouns.Length)];
        var verb = verbs[Random.Shared.Next(verbs.Length)];
        
        var letter = lettersStr[Random.Shared.Next(lettersStr.Length)];
        var digits = Random.Shared.Next(0, 1000).ToString("D3");

        return $"{noun}{verb}{letter}{digits}";
    }
}
