# Veritabanı İlişki Diyagramı (ERD)

NelerOluyor projesindeki veritabanı varlıklarının (Entities) ve aralarındaki ilişkilerin detaylı diyagramı.

```mermaid
erDiagram
    USER ||--o| USER_DETAIL : has_1
    USER ||--o{ COMMENT : writes
    USER ||--o{ NOTIFICATION : receives
    USER ||--o{ REACTION : gives
    COMMENT ||--o{ REACTION : has_many
    COMMENT ||--o{ COMMENT : replies

    USER {
        string Id
        string Username
    }
    USER_DETAIL {
        string Id
        string UserId
    }
    COMMENT {
        string Id
        string UserId
        string ParentId
    }
    REACTION {
        string Id
        string CommentId
        string UserId
    }
    NOTIFICATION {
        string Id
        string UserId
    }
    BANNED_IP {
        string Id
        string IpAddress
    }
    OUTBOX_MESSAGE {
        string Id
        string Type
    }
```
