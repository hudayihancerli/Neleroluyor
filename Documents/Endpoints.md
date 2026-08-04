# Backend Endpoints ve Servis Mimarisi

API Endpoint'leri ve sinyal bazlı Hub yapılarının mimari dizilimi.

```mermaid
graph LR
    subgraph API_Gateway_Middlewares
        M["Rate Limiter, Origin Validation & CSRF"]
    end

    subgraph Authentication_API
        AUTH_API["Auth Endpoint Route Builder (/api/auth)"]
        Login["POST /login"]
        Register["POST /register"]
        Refresh["POST /refresh"]
        Logout["POST /logout"]
    end

    subgraph Profile_API
        PROFILE_API["Profile Endpoint Route Builder (/api/profile)"]
        GetProfile["GET /"]
        UpdateUsername["PUT /username"]
        UpdateAvatar["PUT /avatar"]
    end

    subgraph Comments_API
        COMMENT_API["Comment Endpoint Route Builder (/api/comments)"]
        GetComments["GET /"]
        CreateComment["POST /"]
        VoteComment["POST /{id}/vote"]
    end
    
    subgraph Notifications_API
        NOTIF_API["Notification Endpoint Route Builder (/api/notifications)"]
        GetNotifs["GET /"]
        MarkRead["PUT /{id}/read"]
    end

    subgraph Realtime_SignalR
        HUBS["SignalR Hubs (/hubs)"]
        CommentHub["/comments (CommentHub)"]
        GameHub["/game (GameHub)"]
    end

    M --> AUTH_API
    M --> PROFILE_API
    M --> COMMENT_API
    M --> NOTIF_API
    M --> HUBS

    AUTH_API --> Login
    AUTH_API --> Register
    AUTH_API --> Refresh
    AUTH_API --> Logout

    PROFILE_API --> GetProfile
    PROFILE_API --> UpdateUsername
    PROFILE_API --> UpdateAvatar

    COMMENT_API --> GetComments
    COMMENT_API --> CreateComment
    COMMENT_API --> VoteComment

    NOTIF_API --> GetNotifs
    NOTIF_API --> MarkRead

    HUBS --> CommentHub
    HUBS --> GameHub
```
