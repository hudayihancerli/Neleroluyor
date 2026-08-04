# Backend Endpoints ve Servis Mimarisi

API Endpoint'leri ve sinyal bazlı Hub yapılarının mimari dizilimi.

```mermaid
graph LR
    subgraph API_Gateway
        M[Rate_Limiter_and_CSRF]
    end

    subgraph Authentication
        AUTH_API[api_auth]
        Login[login]
        Register[register]
        Refresh[refresh]
        Logout[logout]
    end

    subgraph Profile
        PROFILE_API[api_profile]
        GetProfile[get_profile]
        UpdateUsername[username]
        UpdateAvatar[avatar]
    end

    subgraph Comments
        COMMENT_API[api_comments]
        GetComments[get_comments]
        CreateComment[post_comment]
        VoteComment[vote]
    end
    
    subgraph Notifications
        NOTIF_API[api_notifications]
        GetNotifs[get_notifications]
        MarkRead[read]
    end

    subgraph Realtime_SignalR
        HUBS[hubs]
        CommentHub[comments_hub]
        GameHub[game_hub]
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

