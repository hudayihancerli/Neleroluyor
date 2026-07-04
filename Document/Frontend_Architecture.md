# NelerOluyor - Frontend Mimarisi ve API Gereksinimleri

Bu doküman, uygulamanın (Web/Mobil/Chrome Eklentisi) ön yüz (frontend) bileşenlerini, sayfa işlevlerini ve bu işlevleri destekleyecek arka plan (backend API) yapısını tanımlar.

## 1. Sayfalar (Pages)

Uygulamanın ana ekranları ve bu ekranlarda gerçekleşen kullanıcı eylemleri:

### 1.1. Ana Sayfa (`/` - `Index.razor`)
*   **İşlev:** Kullanıcının bulunduğu web sayfası (URL) için yazılmış yorumları listeler ve yeni yorum yazmasına olanak tanır.
*   **Aksiyonlar:**
    *   **Yorum Yazma:** "Kullanıcı Adı" ve "Yorum" girilerek `Gönder` butonuna basılır.
    *   **Zar Butonu (🎲):** Rastgele anonim bir isim üretir (Frontend'de veya Backend'de oluşturulabilir).
    *   **Sıralama (Select):** "En Yeniler" veya "Popüler" seçeneklerine göre yorumları filtreler.
    *   **Yorum Aksiyonları:** Bir yoruma "Beğen (👍)", "Beğenme (👎)" tıklanabilir. 
    *   **Seçenekler (⋮):** Tıklandığında `ReportModal` bileşenini açar.

### 1.2. Keşfet (`/discover` - `Discover.razor`)
*   **İşlev:** İnternet genelinde o an en çok yorum alan veya trend olan (🔥) sayfaların listesini gösterir.
*   **Aksiyonlar:** Listeden bir adrese tıklandığında o web sayfasının yorum akışına (`Index.razor`) geçiş yapılır.

### 1.3. Bildirimler (`/notifications` - `Notifications.razor`)
*   **İşlev:** Kullanıcının geçmişte attığı yorumlara gelen beğenileri veya yanıtları kronolojik olarak listeler.
*   **Aksiyonlar:** Bildirime tıklandığında ilgili yorumun bulunduğu sayfaya yönlendirir.

### 1.4. Kimlik Doğrulama Sayfaları (`/Auth`)
*   **`Login.razor`:** E-posta/Kullanıcı Adı ve Şifre ile giriş. Google ve Apple OAuth butonları. Başarılı girişte `/profile` sayfasına veya anasayfaya yönlendirir.
*   **`Register.razor`:** Yeni hesap oluşturma ekranı.
*   **`ForgotPassword.razor`:** Şifre sıfırlama kodu talep etme ekranı.

### 1.5. Hesabım (`/profile` - `Profile.razor`)
*   **İşlev:** Giriş yapmış kullanıcının profil bilgilerini ve geçmiş aktivitelerini yönettiği ekran.
*   **Aksiyonlar:**
    *   **Kullanıcı Adı Değiştir:** Yeni kullanıcı adı girilip "Kaydet" butonuna basılır.
    *   **Şifre Değiştir:** Eski ve yeni şifre girilerek güncellenir.
    *   **Geçmiş Aktiviteler:** "Yazdığım Yorumlar" veya "Beğendiğim Yorumlar" listelerine tıklanarak detaylar görülür.
    *   **Hesabı Sil:** Onay alınarak kullanıcı hesabı (ve isteğe bağlı olarak tüm yorumları) anonimleştirilir veya silinir.

### 1.6. Ayarlar (`/settings` - `Settings.razor`)
*   **İşlev:** Uygulama çapındaki tercihlerin yönetilmesi.
*   **Aksiyonlar:** Tema seçimi (Dark/Light) ve Bildirimleri (Push Notification) açıp/kapatma tetikleyicileri.

### 1.7. Karşılama (`/onboarding` - `Onboarding.razor`)
*   **İşlev:** Uygulamayı ilk defa kuran kullanıcılara mantığı anlatan tanıtım ekranı. Sadece ilk açılışta gösterilir.

---

## 2. Ortak Bileşenler (Components)

*   **`MainLayout.razor`:** Tüm sayfaları saran ana iskelet. Üst bilgi (Header), Navigasyon sekmeleri (Ana Sayfa/Keşfet) ve üst butonları barındırır.
*   **`ReportModal.razor`:** Herhangi bir sayfanın (genellikle yorumların) üzerine açılan şikayet ve engelleme penceresidir. 
*   **`Loader.razor`:** Veri çekilirken ekranda dönen Google renklerindeki bekleme animasyonu.

---

## 3. Planlanan Backend (API) Mimarisi

Yukarıdaki Frontend gereksinimlerini karşılamak için yazılması gereken RESTful (veya GraphQL/Supabase) API uç noktaları (Endpoints) şunlardır:

### 3.1. Auth API (`/api/auth`)
Kimlik doğrulama, JWT Token üretimi ve oturum yönetimi.
*   `POST /api/auth/login` - Gelen Email/Şifre ile kimlik doğrulayıp Access Token döner.
*   `POST /api/auth/register` - Yeni kullanıcı kaydı oluşturur.
*   `POST /api/auth/forgot-password` - Belirtilen e-posta adresine sıfırlama kodu yollar.
*   `POST /api/auth/oauth` - Google veya Apple'dan gelen doğrulama kodlarını (Provider Token) alıp kendi sistemimize kaydeder.

### 3.2. Yorum API (`/api/comments`)
Web sayfalarına atılan yorumların yönetimi.
*   `GET /api/comments?url={encodedUrl}&sort=newest|popular` - Belirli bir URL'ye ait yorumları getirir (Sayfalama - Pagination desteklemeli).
*   `POST /api/comments` - İlgili URL'ye yeni bir yorum ekler. (Gövde: `Content`, `Url`).
*   `POST /api/comments/{id}/vote` - Yorumu beğenme veya beğenmeme işlemi. (Gövde: `VoteType: 1 | -1`).
*   `POST /api/comments/{id}/report` - Yorumu spam veya hakaret olarak şikayet eder.

### 3.3. Kullanıcı (Profil) API (`/api/users`)
Oturum açmış kullanıcının (veya cihazın) verileri.
*   `GET /api/users/me` - Oturum açmış kullanıcının profil bilgilerini (kullanıcı adı, rolü, istatistikleri) döner.
*   `PUT /api/users/me/username` - Kullanıcı adını (benzersiz olmalı) günceller.
*   `PUT /api/users/me/password` - Kullanıcının şifresini günceller.
*   `DELETE /api/users/me` - Kullanıcı hesabını siler (Soft delete veya tam silme).
*   `GET /api/users/me/notifications` - Bildirimler sayfasını dolduracak veriyi getirir.
*   `GET /api/users/me/activity` - Kullanıcının önceden attığı yorumları veya beğendiği gönderileri döner.

### 3.4. Keşfet API (`/api/discover`)
*   `GET /api/discover/trending` - Son 24 saatte (veya haftada) en çok yorum alan URL listesini (Görüntülenme, başlık ve trend skoru ile birlikte) döner.

---
*Not: Sistem anonimliği vurguladığı için, API'de kullanıcı verileri sıkı güvenlik politikaları (RLS - Row Level Security) ile korunmalı ve IP adresleri loglanırken (veya engellenirken) hash'lenmelidir.*
