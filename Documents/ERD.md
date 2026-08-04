# Veritabanı İlişki Diyagramı (ERD)

NelerOluyor projesindeki veritabanı varlıklarının (Entities) ve aralarındaki ilişkilerin detaylı diyagramı.

```mermaid
erDiagram
    User ||--o| UserDetail : "has 1"
    User ||--o{ Comment : "writes"
    User ||--o{ Notification : "receives"
    User ||--o{ Reaction : "gives"
    Comment ||--o{ Reaction : "has many"
    Comment ||--o{ Comment : "replies to"

    User {
        Guid Id PK
        string Username
        string Email
        string PasswordHash
        DateTime CreatedAt
        string RefreshToken
        DateTime RefreshTokenExpiryTime
    }
    UserDetail {
        Guid Id PK
        Guid UserId FK
        string FullName
        string Bio
        string AvatarUrl
    }
    Comment {
        Guid Id PK
        Guid UserId FK
        Guid ParentId FK
        string Content
        DateTime CreatedAt
        bool IsDeleted
    }
    Reaction {
        Guid Id PK
        Guid CommentId FK
        Guid UserId FK
        int Type
        DateTime CreatedAt
    }
    Notification {
        Guid Id PK
        Guid UserId FK
        int Type
        string Message
        bool IsRead
        DateTime CreatedAt
    }
    BannedIp {
        Guid Id PK
        string IpAddress
        string Reason
        DateTime CreatedAt
        DateTime ExpiresAt
    }
    OutboxMessage {
        Guid Id PK
        string Type
        string Payload
        DateTime CreatedAt
        DateTime ProcessedAt
        string Error
    }
```
