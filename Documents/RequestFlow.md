# Kapsamlı İstek Akışı (Request Lifecycle)

Bir kullanıcının Frontend üzerinden uygulamaya giriş (Login) yapma sürecinde isteğin sunucuya ulaşıp nasıl çözümlendiğini ve hangi middleware'lerden (katmanlardan) geçtiğini gösteren akış.

```mermaid
sequenceDiagram
    autonumber
    actor User as Kullanıcı
    participant UI as Frontend (Blazor)
    participant Pipe as Kestrel / Pipeline
    participant Sec as Security Middlewares
    participant Cache as OutputCache
    participant Endpoint as API Endpoint
    participant DB as Veritabanı

    User->>UI: E-posta & Şifre girer ve "Giriş Yap" butonuna basar
    UI->>Pipe: POST /api/auth/login <br/> (JSON Body)
    
    Note over Pipe: ExceptionHandler tüm süreci sarmalar
    
    Pipe->>Sec: İstek Pipeline'a girer
    
    Note over Sec: HSTS, HttpsRedirection (Prod)<br/>StaticFiles kontrolü
    
    Sec->>Sec: IpRestrictionMiddleware (Yasaklı IP mi?)
    Sec->>Sec: OriginValidationMiddleware (Güvenli Site mi?)
    Sec->>Sec: CORS Preflight (İzinli Alan Adı mı?)
    Sec->>Sec: RateLimiter (Spam İstek Sınırı aşıldı mı?)
    
    Sec->>Sec: Authentication / JWT (Login için anonymous geçiş)
    
    Sec->>Cache: OutputCache kontrolü (Cache'te var mı?)
    Cache-->>Sec: Login POST olduğu için cache atlanır
    
    Sec->>Endpoint: İstek Endpoint'e ulaştı (LoginEndpoint)
    
    Endpoint->>Endpoint: FluentValidation (Email formatı, zorunlu alanlar)
    Endpoint->>DB: AuthServices.LoginAsync() (Kullanıcı bul)
    DB-->>Endpoint: Kullanıcı Doğrulandı
    Endpoint->>Endpoint: JWT ve Refresh Token Üretimi
    
    Endpoint->>Pipe: ResponseHelper ile 200 OK yanıtı
    Note right of Endpoint: Token body yerine Set-Cookie (HttpOnly) olarak eklenir
    
    Pipe-->>UI: Set-Cookie: X-Access-Token=... <br/> Body: "Hidden for security"
    UI-->>User: Anasayfaya yönlendir (Index.razor)
```
