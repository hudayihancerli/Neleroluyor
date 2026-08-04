namespace NelerOluyor.Backend.Settings;

/// <summary>
/// Middleware pipeline davranışını environment bazında kontrol eden ayarlar.
/// <para>
/// <c>appsettings.json</c>: Production değerleri (tümü açık).
/// <c>appsettings.Development.json</c>: Geliştirme değerleri (HSTS, HTTPS redirect kapalı).
/// </para>
/// </summary>
public sealed class PipelineSettings
{
    /// <summary>appsettings.json bölüm adı.</summary>
    public const string Name = "Pipeline";

    /// <summary>
    /// Response Compression middleware'ini aktif eder.
    /// Nginx/Caddy reverse proxy varsa <c>false</c> yap (proxy seviyesinde sıkıştır).
    /// </summary>
    public bool EnableResponseCompression { get; init; } = true;

    /// <summary>
    /// HSTS (HTTP Strict-Transport-Security) header'ını aktif eder.
    /// Yalnızca production'da açık olmalı.
    /// </summary>
    public bool EnableHsts { get; init; } = true;

    /// <summary>
    /// HTTP → HTTPS yönlendirmesini aktif eder.
    /// Yalnızca production'da açık olmalı.
    /// </summary>
    public bool EnableHttpsRedirection { get; init; } = true;

    /// <summary>
    /// OutputCache varsayılan TTL (saniye). Policy tanımlamayan endpoint'ler bu değeri kullanır.
    /// </summary>
    public int OutputCacheDefaultSeconds { get; init; } = 30;
}
