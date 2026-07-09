using System.Collections.Frozen;
using System.Text.Json;

namespace NelerOluyor.Backend.Infrastructure.Implementations;

public class TranslationStore : ITranslationStore
{
    public FrozenDictionary<string, FrozenDictionary<string, string>> Languages { get; }

    public TranslationStore(IWebHostEnvironment env)
    {
        var tempLanguages = new Dictionary<string, FrozenDictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        
        var localesPath = Path.Combine(env.ContentRootPath, "locales");
        if (Directory.Exists(localesPath))
        {
            foreach (var file in Directory.GetFiles(localesPath, "*.json"))
            {
                var lang = Path.GetFileNameWithoutExtension(file);
                var json = File.ReadAllText(file);
                var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
                
                // [PERFORMANS - 100k TPS KURALI] 
                // Diller bir kere belleğe okunduğunda bir daha asla değişmez. 
                // Bu yüzden 'FrozenDictionary' (Dondurulmuş Sözlük) oluşturuyoruz. Okuma hızı normal Dictionary'den çok daha yüksektir.
                tempLanguages[lang] = dict.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
            }
        }
        
        Languages = tempLanguages.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    }
}
