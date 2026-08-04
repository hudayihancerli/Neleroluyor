# Frontend (Blazor/Razor) Mimari ve Bileşen Diyagramı

NelerOluyor Frontend (İstemci) uygulamasının sayfa hiyerarşisi, state (durum) yönetimi, bileşenleri ve dış servis (API/SignalR) bağlantılarının detaylı haritası.

```mermaid
graph LR
    subgraph Blazor_App_Core
        AppRouter["App.razor (Blazor Router)"]
        AuthState["AuthenticationStateProvider"]
    end

    subgraph API_Services
        IAuthService["IAuthService (HTTP)"]
        IProfileService["IProfileService (HTTP)"]
        SignalR["SignalR HubConnectionBuilder"]
    end

    subgraph Auth_Pages
        Login["Pages/Auth/Login.razor"]
        Register["Pages/Auth/Register.razor"]
        Forgot["Pages/Auth/ForgotPassword.razor"]
    end

    subgraph App_Layouts
        MainLayout["Layout/MainLayout.razor"]
    end

    subgraph Main_Pages
        Index["Pages/Index.razor (Ana Akış)"]
        Discover["Pages/Discover.razor (Keşfet)"]
        Notifications["Pages/Notifications.razor"]
        Settings["Pages/Settings.razor"]
        Onboarding["Pages/Onboarding.razor"]
        Sandbox["Pages/Sandbox.razor"]
    end

    subgraph Shared_Components
        Loader["Components/Loader.razor"]
        ReportModal["Components/ReportModal.razor"]
    end

    User["User (Kullanıcı)"] --> AppRouter

    AppRouter --> AuthState
    
    AuthState --> |Unauthenticated| Login
    AuthState --> |Unauthenticated| Register
    AuthState --> |Unauthenticated| Forgot

    AuthState --> |Authenticated| MainLayout

    MainLayout -.-> Index
    MainLayout -.-> Discover
    MainLayout -.-> Notifications
    MainLayout -.-> Settings
    MainLayout -.-> Onboarding
    MainLayout -.-> Sandbox
    MainLayout -.-> Loader
    MainLayout -.-> ReportModal

    Login --> |Giriş Başarılı| Index
    Register --> |Kayıt Başarılı| Login
    Forgot --> |Şifre Sıfırlama| Login

    Index --> SignalR
    Notifications --> SignalR

    Login --> IAuthService
    Register --> IAuthService
    Forgot --> IAuthService

    Index --> IProfileService
    Discover --> IProfileService
    Settings --> IProfileService
```
