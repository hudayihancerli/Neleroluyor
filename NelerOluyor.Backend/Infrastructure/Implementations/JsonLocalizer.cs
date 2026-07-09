namespace NelerOluyor.Backend.Infrastructure;

public class JsonLocalizer(ITranslationStore store) : IJsonLocalizer
{
    private string _currentLang = "tr";

    public void SetLanguage(string lang) => _currentLang = lang;

    public string this[string key]
    {
        get
        {
            if (store.Languages.TryGetValue(_currentLang, out var dict) && dict.TryGetValue(key, out var val))
                return val;
            return key;
        }
    }
}
