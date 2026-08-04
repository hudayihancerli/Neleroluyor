# Frontend (Razor) Sayfa ve İşlevleri Diyagramı

Kullanıcı arayüzündeki (Blazor/Razor) sayfa navigasyonları ve temel işlevleri.

```mermaid
graph LR
    User[Kullanici]
    AppRouter[Blazor_App_Router]

    subgraph Kimlik_Dogrulama
        Login[Auth_Login]
        Register[Auth_Register]
        Forgot[Auth_ForgotPassword]
    end

    subgraph Ana_Uygulama_Duzeni
        Nav[Sidebar_Navbar]
        Index[Index_Ana_Akis]
        Discover[Discover_Kesfet]
        Notifications[Notifications_Bildirimler]
        Account[Account_Profile]
        Settings[Settings_Ayarlar]
        Sandbox[Sandbox_Oyun]
    end

    CommentHub[CommentHub]
    CommentApi[Comment_API]

    User --> AppRouter
    
    AppRouter --> Login
    AppRouter --> Index

    Login --> Index
    Index --> CommentHub
    Index --> CommentApi
    
    Nav -.-> Discover
    Nav -.-> Notifications
    Nav -.-> Account
    Nav -.-> Settings
```
