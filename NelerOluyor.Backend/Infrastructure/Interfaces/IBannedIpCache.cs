namespace NelerOluyor.Backend.Infrastructure.Interfaces;

/// <summary>
/// Yasaklı IP adreslerinin sorgulanması için cache arayüzü.
/// Her HTTP isteğinde DB sorgusu yapmak yerine bellekten okur (performans).
/// </summary>
public interface IBannedIpCache
{
    /// <summary>Verilen IP adresinin yasaklı olup olmadığını kontrol eder.</summary>
    Task<bool> IsBannedAsync(string ipAddress);

    /// <summary>Veritabanından yasaklı IP listesini yeniden yükler.</summary>
    Task RefreshAsync();
}
