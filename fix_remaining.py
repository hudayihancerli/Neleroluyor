import json

frontend_path = "/home/hudayi/Developments/NelerOluyor/NelerOluyor.Frontend/wwwroot/i18n"

additions = {
    "en": {
        "PlaceholderName": "Name", "PlaceholderTag": "Tag", "Or": "OR", "SettingsTitle": "Settings", "SettingsDesc": "Preferences",
        "OnboardingSkip": "Skip", "OnboardingNext": "Next", "OnboardingStart": "Start!", "ReportTitle": "Report",
        "ReportReason": "Reason", "ReportBtn": "Submit", "Cancel": "Cancel", "Spam": "Spam", "Offensive": "Offensive",
        "BlockUser": "Block User", "Theme": "Theme", "ThemeDark": "Dark", "ThemeLight": "Light"
    },
    "de": {
        "PlaceholderName": "Name", "PlaceholderTag": "Tag", "Or": "ODER", "SettingsTitle": "Einstellungen", "SettingsDesc": "Präferenzen",
        "OnboardingSkip": "Überspringen", "OnboardingNext": "Weiter", "OnboardingStart": "Start!", "ReportTitle": "Melden",
        "ReportReason": "Grund", "ReportBtn": "Senden", "Cancel": "Abbrechen", "Spam": "Spam", "Offensive": "Beleidigend",
        "BlockUser": "Benutzer blockieren", "Theme": "Design", "ThemeDark": "Dunkel", "ThemeLight": "Hell"
    },
    "es": {
        "PlaceholderName": "Nombre", "PlaceholderTag": "Etiqueta", "Or": "O", "SettingsTitle": "Ajustes", "SettingsDesc": "Preferencias",
        "OnboardingSkip": "Omitir", "OnboardingNext": "Siguiente", "OnboardingStart": "¡Empezar!", "ReportTitle": "Reportar",
        "ReportReason": "Motivo", "ReportBtn": "Enviar", "Cancel": "Cancelar", "Spam": "Spam", "Offensive": "Ofensivo",
        "BlockUser": "Bloquear usuario", "Theme": "Tema", "ThemeDark": "Oscuro", "ThemeLight": "Claro"
    },
    "zh": {
        "PlaceholderName": "名称", "PlaceholderTag": "标签", "Or": "或", "SettingsTitle": "设置", "SettingsDesc": "首选项",
        "OnboardingSkip": "跳过", "OnboardingNext": "下一步", "OnboardingStart": "开始！", "ReportTitle": "举报",
        "ReportReason": "原因", "ReportBtn": "提交", "Cancel": "取消", "Spam": "垃圾信息", "Offensive": "冒犯性",
        "BlockUser": "屏蔽用户", "Theme": "主题", "ThemeDark": "深色", "ThemeLight": "浅色"
    },
    "fa": {
        "PlaceholderName": "نام", "PlaceholderTag": "برچسب", "Or": "یا", "SettingsTitle": "تنظیمات", "SettingsDesc": "ترجیحات",
        "OnboardingSkip": "رد شدن", "OnboardingNext": "بعدی", "OnboardingStart": "شروع!", "ReportTitle": "گزارش",
        "ReportReason": "دلیل", "ReportBtn": "ارسال", "Cancel": "لغو", "Spam": "اسپم", "Offensive": "توهین‌آمیز",
        "BlockUser": "مسدود کردن کاربر", "Theme": "پوسته", "ThemeDark": "تاریک", "ThemeLight": "روشن"
    },
    "ru": {
        "PlaceholderName": "Имя", "PlaceholderTag": "Тег", "Or": "ИЛИ", "SettingsTitle": "Настройки", "SettingsDesc": "Предпочтения",
        "OnboardingSkip": "Пропустить", "OnboardingNext": "Далее", "OnboardingStart": "Начать!", "ReportTitle": "Жалоба",
        "ReportReason": "Причина", "ReportBtn": "Отправить", "Cancel": "Отмена", "Spam": "Спам", "Offensive": "Оскорбление",
        "BlockUser": "Заблокировать", "Theme": "Тема", "ThemeDark": "Темная", "ThemeLight": "Светлая"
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

print("Fixed remaining translations.")
