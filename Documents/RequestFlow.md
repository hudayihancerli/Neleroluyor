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

    User->>UI: E-posta Sifre girer
    UI->>Pipe: POST api_auth_login
    
    Note over Pipe: ExceptionHandler
    
    Pipe->>Sec: Istek Pipeline a girer
    
    Note over Sec: HSTS ve StaticFiles
    
    Sec->>Sec: IpRestrictionMiddleware
    Sec->>Sec: OriginValidationMiddleware
    Sec->>Sec: CORS Preflight
    Sec->>Sec: RateLimiter
    
    Sec->>Sec: Authentication JWT
    
    Sec->>Cache: OutputCache kontrolu
    Cache-->>Sec: Login POST atlanir
    
    Sec->>Endpoint: Istek Endpoint e ulasti
    
    Endpoint->>Endpoint: FluentValidation
    Endpoint->>DB: AuthServices LoginAsync
    DB-->>Endpoint: Kullanici Dogrulandi
    Endpoint->>Endpoint: JWT Uretimi
    
    Endpoint->>Pipe: ResponseHelper 200 OK
    Note right of Endpoint: Token Set-Cookie
    
    Pipe-->>UI: Set-Cookie X-Access-Token
    UI-->>User: Anasayfaya yonlendir
```
