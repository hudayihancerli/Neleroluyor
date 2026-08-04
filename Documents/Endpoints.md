# Backend Endpoints ve Servis Mimarisi

API Endpoint'leri ve sinyal bazlı Hub yapılarının mimari dizilimi.

```mermaid
graph TD
    subgraph API Gateway / Middleware
        M["Rate Limiter & CSRF"]
    end

    M --> AUTH_API
    M --> PROFILE_API
    M --> COMMENT_API
    M --> NOTIF_API
    M --> HUBS

    subgraph Authentication
        AUTH_API["/api/auth"]
        AUTH_API --> |POST| Login["/login"]
        AUTH_API --> |POST| Register["/register"]
        AUTH_API --> |POST| Refresh["/refresh"]
        AUTH_API --> |POST| Logout["/logout"]
    end

    subgraph Profile
        PROFILE_API["/api/profile"]
        PROFILE_API --> |GET| GetProfile["/"]
        PROFILE_API --> |PUT| UpdateUsername["/username"]
        PROFILE_API --> |PUT| UpdateAvatar["/avatar"]
    end

    subgraph Comments
        COMMENT_API["/api/comments"]
        COMMENT_API --> |GET| GetComments["/"]
        COMMENT_API --> |POST| CreateComment["/"]
        COMMENT_API --> |POST| VoteComment["/{id}/vote"]
    end
    
    subgraph Notifications
        NOTIF_API["/api/notifications"]
        NOTIF_API --> |GET| GetNotifs["/"]
        NOTIF_API --> |PUT| MarkRead["/{id}/read"]
    end

    subgraph Realtime (SignalR)
        HUBS["/hubs"]
        HUBS --> CommentHub["/comments"]
        HUBS --> GameHub["/game"]
    end
```
