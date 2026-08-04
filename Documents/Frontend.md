# Frontend (Razor) Sayfa ve İşlevleri Diyagramı

Kullanıcı arayüzündeki (Blazor/Razor) sayfa navigasyonları ve temel işlevleri.

```mermaid
graph LR
    User["Kullanıcı"]
    AppRouter["App.razor (Blazor Router)"]

    subgraph Kimlik_Dogrulama
        Login["Pages/Auth/Login.razor"]
        Register["Pages/Auth/Register.razor"]
        Forgot["Pages/Auth/ForgotPassword.razor"]
    end

    subgraph Ana_Uygulama_Duzeni
        Nav["Shared/NavMenu.razor"]
        Index["Pages/Index.razor"]
        Discover["Pages/Discover.razor"]
        Notifications["Pages/Notifications.razor"]
        Account["Pages/Account/Index.razor"]
        Settings["Pages/Settings.razor"]
        Sandbox["Pages/Sandbox.razor"]
    end

    CommentHub["CommentHub (SignalR Connection)"]
    CommentApi["Comment API (HttpClient)"]

    User --> AppRouter
    
    AppRouter --> |Unauthenticated| Login
    AppRouter --> |Authenticated| Index

    Login --> |Başarılı Giriş| Index
    Index --> |Gerçek Zamanlı Yorum| CommentHub
    Index --> |HTTP Yorum İşlemleri| CommentApi
    
    Nav -.-> Discover
    Nav -.-> Notifications
    Nav -.-> Account
    Nav -.-> Settings
```
