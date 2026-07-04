using System.Globalization;
using System.Net.Http.Json;
using Microsoft.JSInterop;

namespace NelerOluyor.Frontend.Services;

public class LocalizationService
{
    private readonly HttpClient _http;
    private readonly Microsoft.JSInterop.IJSRuntime _js;
    private Dictionary<string, string> _translations = new();

    public LocalizationService(HttpClient http, Microsoft.JSInterop.IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    public async Task ChangeLanguageAsync(string lang)
    {
        try
        {
            var dict = await _http.GetFromJsonAsync<Dictionary<string, string>>($"i18n/{lang}.json?v={DateTime.Now.Ticks}");
            if (dict != null)
            {
                _translations = dict;
                
                // l10n (Yerelleştirme) ayarı: Tarih, para birimi formatları
                var culture = new CultureInfo(lang == "tr" ? "tr-TR" : "en-US");
                CultureInfo.DefaultThreadCurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentUICulture = culture;

                // p13n (Kişiselleştirme) ayarı: Dili hafızada tut
                await _js.InvokeVoidAsync("localStorage.setItem", "preferredLang", lang);

                OnChange?.Invoke(); // Bileşenlerin yeniden render edilmesini tetikler
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Dil dosyası yüklenemedi: {ex.Message}");
        }
    }

    public string this[string key] => _translations.TryGetValue(key, out var val) ? val : key;
    
    public event Action? OnChange;
}
