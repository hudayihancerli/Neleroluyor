using System.Collections.Frozen;

namespace NelerOluyor.Backend.Infrastructure;

public interface ITranslationStore
{
    FrozenDictionary<string, FrozenDictionary<string, string>> Languages { get; }
}
