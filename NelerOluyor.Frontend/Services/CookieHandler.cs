using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace NelerOluyor.Frontend.Services;

/// <summary>
/// Tüm HTTP isteklerine "Include" kimlik bilgisi yetkisi ekler.
/// Bu sayede tarayıcı, backend'e HTTP-Only cookie'leri (access ve refresh token) otomatik gönderir.
/// </summary>
public class CookieHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        return base.SendAsync(request, cancellationToken);
    }
}
