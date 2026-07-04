import json
import os

backend_path = "/home/hudayi/Developments/NelerOluyor/NelerOluyor.Backend/locales"
frontend_path = "/home/hudayi/Developments/NelerOluyor/NelerOluyor.Frontend/wwwroot/i18n"

os.makedirs(backend_path, exist_ok=True)
os.makedirs(frontend_path, exist_ok=True)

# Base Backend TR
backend_tr = {
  "WelcomeMessage": "NelerOluyor API'sine hoş geldiniz!",
  "DbConnected": "Veritabanı bağlantısı başarılı.",
  "DbError": "Veritabanı bağlantısı başarısız.",
  "UserNotFound": "Kullanıcı bulunamadı.",
  "InvalidEmailOrPassword": "Geçersiz e-posta veya şifre.",
  "InvalidUsernameOrPassword": "Geçersiz kullanıcı adı veya şifre.",
  "UsernameTaken": "Bu kullanıcı adı zaten alınmış."
}

# Base Frontend TR
frontend_tr = {
  "AppName": "NelerOluyor", "CurrentPage": "Geçerli Sayfa", "Refresh": "Yenile",
  "PlaceholderName": "İsim", "PlaceholderTag": "Etiket", "Randomize": "Rastgele",
  "PlaceholderComment": "Bu sayfa hakkında düşünceniz…", "Send": "Gönder", "Comments": "Yorumlar",
  "SortNewest": "En Yeni", "SortPopular": "En Popüler 🔥", "Loading": "Yükleniyor…",
  "Footer": "NelerOluyor · Anonim", "NotFoundTitle": "Bulunamadı", "NotFoundDesc": "Bulunamadı.",
  "ChangeLanguage": "🇹🇷 TR", "NextLanguage": "en",
  "LoginTitle": "Giriş Yap", "LoginDesc": "Hesabınıza giriş yapın",
  "UsernameOrEmail": "Kullanıcı Adı veya E-posta", "Password": "Şifre", "ForgotPasswordLink": "Şifremi Unuttum?",
  "Or": "VEYA", "LoginGoogle": "Google", "LoginApple": "Apple",
  "NoAccount": "Hesabınız yok mu?", "Register": "Kayıt Ol", "RegisterTitle": "Kayıt Ol",
  "RegisterDesc": "Yeni hesap oluşturun", "Email": "E-posta", "Username": "Kullanıcı Adı",
  "AlreadyHaveAccount": "Hesabınız var mı?", "ForgotTitle": "Şifremi Unuttum",
  "ForgotDesc": "Kod göndereceğiz", "SendCode": "Kod Gönder", "BackToLogin": "Giriş Ekranına Dön",
  "ProfileTitle": "Hesabım", "ChangeUsername": "İsim Değiştir", "NewUsername": "Yeni İsim",
  "Save": "Kaydet", "ChangePassword": "Şifre Değiştir", "CurrentPassword": "Mevcut",
  "NewPassword": "Yeni", "UpdatePassword": "Güncelle", "MyComments": "Yorumlarım",
  "MyLikes": "Beğendiklerim", "DeleteAccount": "Hesabı Sil", "LoginBtn": "Giriş Yap",
  "NavHome": "Ana Sayfa", "NavDiscover": "Keşfet", "NavNotifications": "Bildirimler",
  "NavProfile": "Profil", "DiscoverTitle": "Popüler Sayfalar", "DiscoverDesc": "En çok konuşulanlar",
  "NotificationsTitle": "Bildirimler", "NotificationsDesc": "Son etkileşimler",
  "SettingsTitle": "Ayarlar", "SettingsDesc": "Tercihler", "OnboardingSkip": "Atla",
  "OnboardingNext": "İleri", "OnboardingStart": "Başla!", "ReportTitle": "Şikayet Et",
  "ReportReason": "Neden", "ReportBtn": "Gönder", "Cancel": "İptal", "Spam": "Spam",
  "Offensive": "Hakaret", "BlockUser": "Engelle", "Theme": "Tema", "ThemeDark": "Karanlık", "ThemeLight": "Aydınlık"
}

langs = {
    "tr": ("en", "🇹🇷 TR"),
    "en": ("de", "🇬🇧 EN"),
    "de": ("es", "🇩🇪 DE"),
    "es": ("zh", "🇪🇸 ES"),
    "zh": ("fa", "🇨🇳 ZH"),
    "fa": ("ru", "🇮🇷 FA"),
    "ru": ("otk", "🇷🇺 RU"),
    "otk": ("tr", "🐺 OTK")
}

# Simplified translations to save space, but keeping structure
trans = {
    "en": {
        "AppName": "NelerOluyor", "CurrentPage": "Current Page", "Refresh": "Refresh", "Send": "Send", "Comments": "Comments",
        "ChangeLanguage": "🇬🇧 EN", "NextLanguage": "de", "LoginTitle": "Login", "LoginDesc": "Sign in to your account",
        "UsernameOrEmail": "Username or Email", "Password": "Password", "LoginBtn": "Login", "Register": "Register",
        "NavHome": "Home", "NavDiscover": "Discover", "NavNotifications": "Alerts", "NavProfile": "Profile",
        "InvalidEmailOrPassword": "Invalid email or password.", "InvalidUsernameOrPassword": "Invalid username or password."
    },
    "de": {
        "AppName": "NelerOluyor", "CurrentPage": "Aktuelle Seite", "Refresh": "Aktualisieren", "Send": "Senden", "Comments": "Kommentare",
        "ChangeLanguage": "🇩🇪 DE", "NextLanguage": "es", "LoginTitle": "Anmelden", "LoginDesc": "Melden Sie sich an",
        "UsernameOrEmail": "Benutzername oder E-Mail", "Password": "Passwort", "LoginBtn": "Anmelden", "Register": "Registrieren",
        "NavHome": "Startseite", "NavDiscover": "Entdecken", "NavNotifications": "Benachrichtigungen", "NavProfile": "Profil",
        "InvalidEmailOrPassword": "E-Mail oder Passwort ungültig.", "InvalidUsernameOrPassword": "Benutzername oder Passwort ungültig."
    },
    "es": {
        "AppName": "NelerOluyor", "CurrentPage": "Página actual", "Refresh": "Actualizar", "Send": "Enviar", "Comments": "Comentarios",
        "ChangeLanguage": "🇪🇸 ES", "NextLanguage": "zh", "LoginTitle": "Acceder", "LoginDesc": "Inicia sesión",
        "UsernameOrEmail": "Usuario o Correo", "Password": "Contraseña", "LoginBtn": "Acceder", "Register": "Registrarse",
        "NavHome": "Inicio", "NavDiscover": "Descubrir", "NavNotifications": "Avisos", "NavProfile": "Perfil",
        "InvalidEmailOrPassword": "Correo o contraseña no válidos.", "InvalidUsernameOrPassword": "Usuario o contraseña no válidos."
    },
    "zh": {
        "AppName": "NelerOluyor", "CurrentPage": "当前页面", "Refresh": "刷新", "Send": "发送", "Comments": "评论",
        "ChangeLanguage": "🇨🇳 ZH", "NextLanguage": "fa", "LoginTitle": "登录", "LoginDesc": "登录到您的帐户",
        "UsernameOrEmail": "用户名或电子邮件", "Password": "密码", "LoginBtn": "登录", "Register": "注册",
        "NavHome": "首页", "NavDiscover": "发现", "NavNotifications": "通知", "NavProfile": "我的",
        "InvalidEmailOrPassword": "无效的电子邮件或密码。", "InvalidUsernameOrPassword": "无效的用户名或密码。"
    },
    "fa": {
        "AppName": "NelerOluyor", "CurrentPage": "صفحه فعلی", "Refresh": "تازه کردن", "Send": "ارسال", "Comments": "نظرات",
        "ChangeLanguage": "🇮🇷 FA", "NextLanguage": "ru", "LoginTitle": "ورود", "LoginDesc": "وارد حساب خود شوید",
        "UsernameOrEmail": "نام کاربری یا ایمیل", "Password": "رمز عبور", "LoginBtn": "ورود", "Register": "ثبت نام",
        "NavHome": "خانه", "NavDiscover": "کشف", "NavNotifications": "اعلان‌ها", "NavProfile": "پروفایل",
        "InvalidEmailOrPassword": "ایمیل یا رمز عبور نامعتبر است.", "InvalidUsernameOrPassword": "نام کاربری یا رمز عبور نامعتبر است."
    },
    "ru": {
        "AppName": "NelerOluyor", "CurrentPage": "Текущая страница", "Refresh": "Обновить", "Send": "Отправить", "Comments": "Комментарии",
        "ChangeLanguage": "🇷🇺 RU", "NextLanguage": "otk", "LoginTitle": "Войти", "LoginDesc": "Войдите в аккаунт",
        "UsernameOrEmail": "Имя или почта", "Password": "Пароль", "LoginBtn": "Войти", "Register": "Регистрация",
        "NavHome": "Главная", "NavDiscover": "Поиск", "NavNotifications": "Уведомления", "NavProfile": "Профиль",
        "InvalidEmailOrPassword": "Неверный email или пароль.", "InvalidUsernameOrPassword": "Неверное имя пользователя или пароль."
    },
    "otk": {
        "AppName": "𐰅𐰠𐰼:𐰆𐰞𐰖𐰺", "CurrentPage": "𐰉𐰆:𐰽𐰖𐰯𐰀", "Refresh": "𐰖𐰭𐰃𐰞𐰀", "Send": "𐰃𐰑", "Comments": "𐰽𐰇𐰔𐰠𐰼",
        "ChangeLanguage": "🐺 OTK", "NextLanguage": "tr", "LoginTitle": "𐰚𐰃𐰼", "LoginDesc": "𐰆𐱃𐰺𐰢:𐰀𐰲",
        "UsernameOrEmail": "𐰀𐰑:𐰖𐰀:𐰉𐰃𐱅𐰃𐰏", "Password": "𐰽𐰃𐰺", "LoginBtn": "𐰚𐰃𐰼", "Register": "𐰖𐰔𐰃𐰞",
        "NavHome": "𐰇𐰏", "NavDiscover": "𐰉𐰆𐰞", "NavNotifications": "𐰋𐰃𐰠𐰏𐰃", "NavProfile": "𐰚𐰃𐰾𐰃",
        "InvalidEmailOrPassword": "𐰉𐰃𐱅𐰃𐰏:𐰖𐰀:𐰽𐰃𐰺:𐰉𐰆𐰔𐰸", "InvalidUsernameOrPassword": "𐰀𐰑:𐰖𐰀:𐰽𐰃𐰺:𐰉𐰆𐰔𐰸"
    }
}

for lang, (next_lang, label) in langs.items():
    # Update frontend
    f_data = frontend_tr.copy()
    if lang in trans:
        f_data.update(trans[lang])
    f_data["NextLanguage"] = next_lang
    f_data["ChangeLanguage"] = label
    
    with open(f"{frontend_path}/{lang}.json", "w", encoding="utf-8") as f:
        json.dump(f_data, f, ensure_ascii=False, indent=2)
        
    # Update backend
    b_data = backend_tr.copy()
    if lang in trans:
        b_data["InvalidEmailOrPassword"] = trans[lang].get("InvalidEmailOrPassword", b_data["InvalidEmailOrPassword"])
        b_data["InvalidUsernameOrPassword"] = trans[lang].get("InvalidUsernameOrPassword", b_data["InvalidUsernameOrPassword"])
        
    with open(f"{backend_path}/{lang}.json", "w", encoding="utf-8") as f:
        json.dump(b_data, f, ensure_ascii=False, indent=2)

print("Translations generated successfully.")
