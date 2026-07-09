using System.Text.Json;

namespace NelerOluyor.Backend.Infrastructure;

public class TranslationStore : ITranslationStore
{
    public Dictionary<string, Dictionary<string, string>> Languages { get; } = new();

    public TranslationStore(IWebHostEnvironment env)
    {
        var localesPath = Path.Combine(env.ContentRootPath, "locales");
        if (!Directory.Exists(localesPath)) return;
        foreach (var file in Directory.GetFiles(localesPath, "*.json"))
        {
            var lang = Path.GetFileNameWithoutExtension(file);
            var json = File.ReadAllText(file);
            Languages[lang] = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
        }
    }
}
