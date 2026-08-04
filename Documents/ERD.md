# Veritabanı İlişki Diyagramı (ERD)

NelerOluyor projesindeki veritabanı varlıklarının (Entities) ve aralarındaki ilişkilerin detaylı diyagramı.

```mermaid
erDiagram
    USER ||--o| USER_DETAIL : "has 1"
    USER ||--o{ COMMENT : "writes"
    USER ||--o{ NOTIFICATION : "receives"
    USER ||--o{ REACTION : "gives"
    
    COMMENT ||--o{ REACTION : "has many"
    COMMENT ||--o{ COMMENT : "parent-child (replies)"

    USER {
        uuid Id PK
        string Username
        string Email
        string PasswordHash
        datetime CreatedAt
        string RefreshToken
    }

    USER_DETAIL {
        uuid Id PK
        uuid UserId FK
        string FullName
        string Bio
        string AvatarUrl
    }

    COMMENT {
        uuid Id PK
        uuid UserId FK
        uuid ParentId FK
        string Content
        datetime CreatedAt
        bool IsDeleted
    }

    REACTION {
        uuid Id PK
        uuid CommentId FK
        uuid UserId FK
        int Type
        datetime CreatedAt
    }

    NOTIFICATION {
        uuid Id PK
        uuid UserId FK
        int Type
        string Message
        bool IsRead
        datetime CreatedAt
    }

    BANNED_IP {
        uuid Id PK
        string IpAddress
        string Reason
        datetime CreatedAt
        datetime ExpiresAt
    }

    OUTBOX_MESSAGE {
        uuid Id PK
        string Type
        string Payload
        datetime CreatedAt
        datetime ProcessedAt
    }
```
