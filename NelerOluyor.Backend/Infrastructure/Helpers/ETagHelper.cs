using NelerOluyor.Backend.Infrastructure.Exceptions;

namespace NelerOluyor.Backend.Infrastructure.Helpers;

public static class ETagHelper
{
    public static void SetETag(HttpResponse response, string etag)
    {
        // RFC 9110 Standartlarına uygun ETag (Çift tırnak içinde)
        response.Headers.ETag = $"\"{etag}\"";
        
        // Yanıtın ortak CDN veya aracı proxy'ler tarafından yanlışlıkla önbelleklenmesini önle
        response.Headers.CacheControl = "private, must-revalidate"; 
    }

    public static bool IsNotModified(HttpRequest request, string currentETag)
    {
        var clientETag = request.Headers.IfNoneMatch.ToString().Trim('"');
        return !string.IsNullOrWhiteSpace(clientETag) && clientETag == currentETag;
    }

    public static void ValidateIfMatch(HttpRequest request, string currentETag)
    {
        var ifMatch = request.Headers.IfMatch.ToString();
        if (string.IsNullOrWhiteSpace(ifMatch))
        {
            throw new AppException("If-Match header is required for safe update operations.", System.Net.HttpStatusCode.PreconditionRequired); // 428
        }

        var clientETag = ifMatch.Trim('"');
        
        // Wildcard (*) kullanımı her duruma izin verir, ancak belirli bir ETag varsa birebir eşleşmesi şarttır.
        if (clientETag != "*" && clientETag != currentETag)
        {
            throw new AppException("The resource has been modified by another process. Fetch the latest version and retry.", System.Net.HttpStatusCode.PreconditionFailed); // 412
        }
    }
}
