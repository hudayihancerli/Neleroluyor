# Frontend (Razor) Sayfa ve İşlevleri Diyagramı

Kullanıcı arayüzündeki (Blazor/Razor) sayfa navigasyonları ve temel işlevleri.

```mermaid
graph LR
    User([Kullanıcı]) --> AppRouter[Blazor App Router]
    
    AppRouter --> |Unauthenticated| AuthPages
    AppRouter --> |Authenticated| MainLayout

    subgraph AuthPages [Kimlik Doğrulama]
        Login["Auth/Login.razor"]
        Register["Auth/Register.razor"]
        Forgot["Auth/ForgotPassword.razor"]
    end

    subgraph MainLayout [Ana Uygulama Düzeni]
        Nav["Sidebar / Navbar"]
        Index["Index.razor (Ana Akış)"]
        Discover["Discover.razor (Keşfet)"]
        Notifications["Notifications.razor (Bildirimler)"]
        Account["Account / Profile"]
        Settings["Settings.razor (Ayarlar)"]
        Sandbox["Sandbox.razor (Oyun/Test)"]
    end

    Login --> |Success| Index
    Index --> |SignalR| CommentHub
    Index --> |Write/Vote| CommentApi
    
    Nav -.-> Discover
    Nav -.-> Notifications
    Nav -.-> Account
    Nav -.-> Settings
```
