namespace NelerOluyor.Backend.Infrastructure;

public interface IJsonLocalizer
{
    void SetLanguage(string lang);
    string this[string key] { get; }
}
