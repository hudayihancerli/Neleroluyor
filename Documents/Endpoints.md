# Backend Endpoints ve Servis Mimarisi

API Endpoint'leri ve sinyal bazlı Hub yapılarının mimari dizilimi.

```mermaid
graph TD
    subgraph API_Gateway_Middleware
        M["Rate Limiter & CSRF"]
    end

    subgraph Authentication
        AUTH_API["/api/auth"]
        Login["/login"]
        Register["/register"]
        Refresh["/refresh"]
        Logout["/logout"]
    end

    subgraph Profile
        PROFILE_API["/api/profile"]
        GetProfile["/api/profile/"]
        UpdateUsername["/username"]
        UpdateAvatar["/avatar"]
    end

    subgraph Comments
        COMMENT_API["/api/comments"]
        GetComments["/api/comments/"]
        CreateComment["/api/comments (POST)"]
        VoteComment["/{id}/vote"]
    end
    
    subgraph Notifications
        NOTIF_API["/api/notifications"]
        GetNotifs["/api/notifications/"]
        MarkRead["/{id}/read"]
    end

    subgraph Realtime_SignalR
        HUBS["/hubs"]
        CommentHub["/comments"]
        GameHub["/game"]
    end

    M --> AUTH_API
    M --> PROFILE_API
    M --> COMMENT_API
    M --> NOTIF_API
    M --> HUBS

    AUTH_API --> |POST| Login
    AUTH_API --> |POST| Register
    AUTH_API --> |POST| Refresh
    AUTH_API --> |POST| Logout

    PROFILE_API --> |GET| GetProfile
    PROFILE_API --> |PUT| UpdateUsername
    PROFILE_API --> |PUT| UpdateAvatar

    COMMENT_API --> |GET| GetComments
    COMMENT_API --> |POST| CreateComment
    COMMENT_API --> |POST| VoteComment

    NOTIF_API --> |GET| GetNotifs
    NOTIF_API --> |PUT| MarkRead

    HUBS --> CommentHub
    HUBS --> GameHub
```
