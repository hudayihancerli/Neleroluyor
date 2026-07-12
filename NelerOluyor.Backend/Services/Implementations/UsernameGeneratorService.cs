using NelerOluyor.Backend.Infrastructure;

namespace NelerOluyor.Backend.Services.Implementations;

public class UsernameGeneratorService(IJsonLocalizer localizer) : IUsernameGeneratorService
{
    private readonly Random _random = new();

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

        var noun = nouns[_random.Next(nouns.Length)];
        var verb = verbs[_random.Next(verbs.Length)];
        
        var letter = lettersStr[_random.Next(lettersStr.Length)];
        var digits = _random.Next(0, 1000).ToString("D3"); // 000 to 999

        return $"{noun}{verb}{letter}{digits}";
    }
}
