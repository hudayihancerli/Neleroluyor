namespace NelerOluyor.Backend.Infrastructure.Implementations;

public class JsonLocalizer(ITranslationStore store) : IJsonLocalizer
{
    private string _currentLang = "tr";
    private const string FallbackLang = "en"; // Temel / Güvenlik ağı dili

    public void SetLanguage(string lang) => _currentLang = lang;
    
    public string CurrentLanguage => _currentLang;

    public string this[string key]
    {
        get
        {
            // 1. İstenen dilde ara
            if (store.Languages.TryGetValue(_currentLang, out var dict) && dict.TryGetValue(key, out var val))
            {
                return val;
            }
            
            // 2. Bulunamazsa varsayılan (Fallback) dile bak (Eksik çeviri hatasını engeller)
            if (_currentLang != FallbackLang && store.Languages.TryGetValue(FallbackLang, out var fallbackDict) && fallbackDict.TryGetValue(key, out var fallbackVal))
            {
                return fallbackVal;
            }

            // 3. Hiçbir yerde yoksa anahtarın (Key) kendisini dön
            return key;
        }
    }

    public string GetString(string key, params object[]? args)
    {
        var template = this[key]; // Yukarıdaki Fallback mantığını kullanır
        
        // Örn: "Hoş geldin {0}" metnindeki {0} yerine parametreleri yerleştirir.
        return args is { Length: > 0 } ? string.Format(template, args) : template;
    }
}
