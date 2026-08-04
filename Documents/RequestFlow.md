# Kapsamlı İstek Akışı (Request Lifecycle)

Bir kullanıcının Frontend üzerinden uygulamaya giriş (Login) yapma sürecinde isteğin sunucuya ulaşıp nasıl çözümlendiğini ve hangi middleware'lerden (katmanlardan) geçtiğini gösteren akış.

```mermaid
sequenceDiagram
    autonumber
    participant User as Kullanici
    participant UI as Frontend (Blazor)
    participant Pipe as Kestrel Pipeline
    participant Sec as Security Middlewares
    participant Cache as OutputCache
    participant Endpoint as LoginEndpoint
    participant DB as AuthService & DB

    User->>UI: E-posta & Sifre girer
    UI->>Pipe: POST /api/auth/login (JSON Body)
    
    Note over Pipe: ExceptionHandlerMiddleware tum sureci sarmalar
    
    Pipe->>Sec: Istek App Pipeline'a girer
    
    Note over Sec: HSTS, HttpsRedirection & UseStaticFiles
    
    Sec->>Sec: IpRestrictionMiddleware (Yasakli IP Kontrolu)
    Sec->>Sec: OriginValidationMiddleware (Origin & Referer)
    Sec->>Sec: UseCors (Preflight OPTIONS)
    Sec->>Sec: UseRateLimiter (AuthLimit - 10/sn)
    
    Sec->>Sec: UseAuthentication (JWT Token Dogrulamasi)
    
    Sec->>Cache: UseOutputCache (Onbellekte yanit var mi?)
    Cache-->>Sec: Metod POST oldugu icin cache atlanir
    
    Sec->>Endpoint: Istek Endpoint Katmanina Ulasir
    
    Endpoint->>Endpoint: ValidationFilter (LoginRequest)
    Endpoint->>DB: IAuthService.LoginAsync(req)
    DB-->>Endpoint: Kullanici Dogrulandi (AuthResponse)
    Endpoint->>Endpoint: JWT AccessToken & RefreshToken Uretilir
    
    Endpoint->>Pipe: ResponseHelper.Success()
    Note right of Endpoint: Token body yerine Set-Cookie (HttpOnly) eklenir
    
    Pipe-->>UI: Set-Cookie: X-Access-Token=...
    UI-->>User: Anasayfaya Yonlendirilir (Index.razor)
```
