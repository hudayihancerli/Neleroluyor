using System.Collections.Generic;

namespace NelerOluyor.Backend.Infrastructure;

public interface ITranslationStore
{
    Dictionary<string, Dictionary<string, string>> Languages { get; }
}
