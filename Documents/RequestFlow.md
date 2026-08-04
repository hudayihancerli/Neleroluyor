# Kapsamlı İstek Akışı (Request Lifecycle)

Bir kullanıcının Frontend üzerinden uygulamaya giriş (Login) yapma sürecinde isteğin sunucuya ulaşıp nasıl çözümlendiğini ve hangi middleware'lerden (katmanlardan) geçtiğini gösteren akış.

```mermaid
sequenceDiagram
    autonumber
    participant User as Kullanici
    participant UI as Frontend
    participant Pipe as Pipeline
    participant Sec as Security
    participant Cache as OutputCache
    participant Endpoint as API_Endpoint
    participant DB as Veritabani

    User->>UI: E-posta & Sifre girer ve Giris Yap butonuna basar
    UI->>Pipe: POST /api/auth/login (JSON Body)
    
    Note over Pipe: ExceptionHandler tum sureci sarmalar
    
    Pipe->>Sec: Istek Pipeline'a girer
    
    Note over Sec: HSTS, HttpsRedirection (Prod)<br/>StaticFiles kontrolu
    
    Sec->>Sec: IpRestrictionMiddleware (Yasakli IP mi?)
    Sec->>Sec: OriginValidationMiddleware (Guvenli Site mi?)
    Sec->>Sec: CORS Preflight (Izinli Alan Adi mi?)
    Sec->>Sec: RateLimiter (Spam Istek Siniri asildi mi?)
    
    Sec->>Sec: Authentication / JWT (Login icin anonymous gecis)
    
    Sec->>Cache: OutputCache kontrolu (Cache'te var mi?)
    Cache-->>Sec: Login POST oldugu icin cache atlanir
    
    Sec->>Endpoint: Istek Endpoint'e ulasti (LoginEndpoint)
    
    Endpoint->>Endpoint: FluentValidation (Email formati, zorunlu alanlar)
    Endpoint->>DB: AuthServices.LoginAsync (Kullanici bul)
    DB-->>Endpoint: Kullanici Dogrulandi
    Endpoint->>Endpoint: JWT ve Refresh Token Uretimi
    
    Endpoint->>Pipe: ResponseHelper ile 200 OK yaniti
    Note right of Endpoint: Token body yerine Set-Cookie (HttpOnly) olarak eklenir
    
    Pipe-->>UI: Set-Cookie: X-Access-Token=... <br/> Body: Hidden for security
    UI-->>User: Anasayfaya yonlendir (Index.razor)
```
