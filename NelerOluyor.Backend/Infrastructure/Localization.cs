using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace NelerOluyor.Backend.Infrastructure;

public class TranslationStore
{
    public Dictionary<string, Dictionary<string, string>> Languages { get; } = new();

    public TranslationStore(IWebHostEnvironment env)
    {
        var localesPath = Path.Combine(env.ContentRootPath, "locales");
        if (Directory.Exists(localesPath))
        {
            foreach (var file in Directory.GetFiles(localesPath, "*.json"))
            {
                var lang = Path.GetFileNameWithoutExtension(file);
                var json = File.ReadAllText(file);
                Languages[lang] = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
            }
        }
    }
}

public class JsonLocalizer
{
    private readonly TranslationStore _store;
    private string _currentLang = "tr";

    public JsonLocalizer(TranslationStore store)
    {
        _store = store;
    }

    public void SetLanguage(string lang) => _currentLang = lang;

    public string this[string key]
    {
        get
        {
            if (_store.Languages.TryGetValue(_currentLang, out var dict) && dict.TryGetValue(key, out var val))
                return val;
            return key;
        }
    }
}
