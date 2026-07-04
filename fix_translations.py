import json

frontend_path = "/home/hudayi/Developments/NelerOluyor/NelerOluyor.Frontend/wwwroot/i18n"

additions = {
    "en": {
        "NoAccount": "Don't have an account?", "ForgotPasswordLink": "Forgot Password?", "RegisterTitle": "Sign Up",
        "RegisterDesc": "Create a new account", "Email": "Email", "Username": "Username", "AlreadyHaveAccount": "Already have an account?",
        "ForgotTitle": "Forgot Password", "ForgotDesc": "We will send a reset code", "SendCode": "Send Code", "BackToLogin": "Back to Login",
        "ProfileTitle": "My Profile", "ChangeUsername": "Change Username", "NewUsername": "New Username", "Save": "Save",
        "ChangePassword": "Change Password", "CurrentPassword": "Current Password", "NewPassword": "New Password", "UpdatePassword": "Update",
        "MyComments": "My Comments", "MyLikes": "My Likes", "DeleteAccount": "Delete Account", "DiscoverTitle": "Trending Pages",
        "DiscoverDesc": "Most discussed right now", "NotificationsTitle": "Notifications", "NotificationsDesc": "Recent interactions",
        "Loading": "Loading...", "Footer": "NelerOluyor · Anonymous", "NotFoundTitle": "Not Found", "NotFoundDesc": "Sorry, nothing found.",
        "PlaceholderComment": "Thoughts on this page...", "Randomize": "Randomize", "SortNewest": "Newest", "SortPopular": "Popular 🔥"
    },
    "de": {
        "NoAccount": "Kein Konto?", "ForgotPasswordLink": "Passwort vergessen?", "RegisterTitle": "Registrieren",
        "RegisterDesc": "Neues Konto erstellen", "Email": "E-Mail", "Username": "Benutzername", "AlreadyHaveAccount": "Haben Sie bereits ein Konto?",
        "ForgotTitle": "Passwort vergessen", "ForgotDesc": "Wir senden einen Code", "SendCode": "Code senden", "BackToLogin": "Zurück zum Login",
        "ProfileTitle": "Mein Profil", "ChangeUsername": "Benutzername ändern", "NewUsername": "Neuer Benutzer", "Save": "Speichern",
        "ChangePassword": "Passwort ändern", "CurrentPassword": "Aktuelles Passwort", "NewPassword": "Neues Passwort", "UpdatePassword": "Aktualisieren",
        "MyComments": "Meine Kommentare", "MyLikes": "Meine Likes", "DeleteAccount": "Konto löschen", "DiscoverTitle": "Beliebte Seiten",
        "DiscoverDesc": "Am meisten diskutiert", "NotificationsTitle": "Benachrichtigungen", "NotificationsDesc": "Letzte Interaktionen",
        "Loading": "Wird geladen...", "Footer": "NelerOluyor · Anonym", "NotFoundTitle": "Nicht gefunden", "NotFoundDesc": "Nichts gefunden.",
        "PlaceholderComment": "Gedanken zu dieser Seite...", "Randomize": "Zufällig", "SortNewest": "Neueste", "SortPopular": "Beliebt 🔥"
    },
    "es": {
        "NoAccount": "¿No tienes cuenta?", "ForgotPasswordLink": "¿Olvidaste tu contraseña?", "RegisterTitle": "Regístrate",
        "RegisterDesc": "Crea una cuenta", "Email": "Correo", "Username": "Usuario", "AlreadyHaveAccount": "¿Ya tienes una cuenta?",
        "ForgotTitle": "Contraseña olvidada", "ForgotDesc": "Enviaremos un código", "SendCode": "Enviar código", "BackToLogin": "Volver",
        "ProfileTitle": "Mi Perfil", "ChangeUsername": "Cambiar Usuario", "NewUsername": "Nuevo Usuario", "Save": "Guardar",
        "ChangePassword": "Cambiar Contraseña", "CurrentPassword": "Contraseña Actual", "NewPassword": "Nueva Contraseña", "UpdatePassword": "Actualizar",
        "MyComments": "Mis Comentarios", "MyLikes": "Mis Likes", "DeleteAccount": "Eliminar Cuenta", "DiscoverTitle": "Tendencias",
        "DiscoverDesc": "Lo más discutido", "NotificationsTitle": "Notificaciones", "NotificationsDesc": "Interacciones",
        "Loading": "Cargando...", "Footer": "NelerOluyor · Anónimo", "NotFoundTitle": "No Encontrado", "NotFoundDesc": "Nada por aquí.",
        "PlaceholderComment": "Tus pensamientos...", "Randomize": "Aleatorio", "SortNewest": "Reciente", "SortPopular": "Popular 🔥"
    },
    "zh": {
        "NoAccount": "没有账户吗？", "ForgotPasswordLink": "忘记密码？", "RegisterTitle": "注册",
        "RegisterDesc": "创建一个新账户", "Email": "电子邮件", "Username": "用户名", "AlreadyHaveAccount": "已经有账户了吗？",
        "ForgotTitle": "忘记密码", "ForgotDesc": "我们将发送重置代码", "SendCode": "发送代码", "BackToLogin": "返回登录",
        "ProfileTitle": "我的资料", "ChangeUsername": "更改用户名", "NewUsername": "新用户名", "Save": "保存",
        "ChangePassword": "更改密码", "CurrentPassword": "当前密码", "NewPassword": "新密码", "UpdatePassword": "更新",
        "MyComments": "我的评论", "MyLikes": "我的点赞", "DeleteAccount": "删除账户", "DiscoverTitle": "热门页面",
        "DiscoverDesc": "当前最受讨论的", "NotificationsTitle": "通知", "NotificationsDesc": "最新互动",
        "Loading": "加载中...", "Footer": "NelerOluyor · 匿名", "NotFoundTitle": "未找到", "NotFoundDesc": "抱歉，什么也没找到。",
        "PlaceholderComment": "关于此页面的想法...", "Randomize": "随机", "SortNewest": "最新", "SortPopular": "最热 🔥"
    },
    "fa": {
        "NoAccount": "حساب کاربری ندارید؟", "ForgotPasswordLink": "رمز عبور را فراموش کرده‌اید؟", "RegisterTitle": "ثبت نام",
        "RegisterDesc": "ایجاد حساب جدید", "Email": "ایمیل", "Username": "نام کاربری", "AlreadyHaveAccount": "قبلاً ثبت نام کرده‌اید؟",
        "ForgotTitle": "فراموشی رمز عبور", "ForgotDesc": "ما یک کد ارسال خواهیم کرد", "SendCode": "ارسال کد", "BackToLogin": "بازگشت به ورود",
        "ProfileTitle": "پروفایل من", "ChangeUsername": "تغییر نام کاربری", "NewUsername": "نام جدید", "Save": "ذخیره",
        "ChangePassword": "تغییر رمز عبور", "CurrentPassword": "رمز فعلی", "NewPassword": "رمز جدید", "UpdatePassword": "بروزرسانی",
        "MyComments": "نظرات من", "MyLikes": "پسندیده‌ها", "DeleteAccount": "حذف حساب", "DiscoverTitle": "صفحات داغ",
        "DiscoverDesc": "بیشترین بحث شده", "NotificationsTitle": "اعلان‌ها", "NotificationsDesc": "تعاملات اخیر",
        "Loading": "در حال بارگذاری...", "Footer": "NelerOluyor · ناشناس", "NotFoundTitle": "پیدا نشد", "NotFoundDesc": "متاسفیم چیزی پیدا نشد.",
        "PlaceholderComment": "نظر شما...", "Randomize": "تصادفی", "SortNewest": "جدیدترین", "SortPopular": "محبوب 🔥"
    },
    "ru": {
        "NoAccount": "Нет аккаунта?", "ForgotPasswordLink": "Забыли пароль?", "RegisterTitle": "Регистрация",
        "RegisterDesc": "Создать аккаунт", "Email": "Почта", "Username": "Имя пользователя", "AlreadyHaveAccount": "Уже есть аккаунт?",
        "ForgotTitle": "Забыли пароль", "ForgotDesc": "Мы отправим код", "SendCode": "Отправить", "BackToLogin": "Назад",
        "ProfileTitle": "Мой Профиль", "ChangeUsername": "Изменить имя", "NewUsername": "Новое имя", "Save": "Сохранить",
        "ChangePassword": "Изменить пароль", "CurrentPassword": "Текущий", "NewPassword": "Новый", "UpdatePassword": "Обновить",
        "MyComments": "Мои комментарии", "MyLikes": "Мои лайки", "DeleteAccount": "Удалить аккаунт", "DiscoverTitle": "Популярное",
        "DiscoverDesc": "Обсуждаемое сейчас", "NotificationsTitle": "Уведомления", "NotificationsDesc": "Последние действия",
        "Loading": "Загрузка...", "Footer": "NelerOluyor · Анонимно", "NotFoundTitle": "Не найдено", "NotFoundDesc": "Ничего не найдено.",
        "PlaceholderComment": "Ваши мысли...", "Randomize": "Случайно", "SortNewest": "Новые", "SortPopular": "Топ 🔥"
    }
}

for lang, extra_data in additions.items():
    try:
        with open(f"{frontend_path}/{lang}.json", "r", encoding="utf-8") as f:
            data = json.load(f)
        
        data.update(extra_data)
        
        with open(f"{frontend_path}/{lang}.json", "w", encoding="utf-8") as f:
            json.dump(data, f, ensure_ascii=False, indent=2)
    except Exception as e:
        print(f"Failed for {lang}: {e}")

print("Fixed translations.")
