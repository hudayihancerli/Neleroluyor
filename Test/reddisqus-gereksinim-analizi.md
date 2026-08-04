# Reddisqus — Gereksinim Analizi ve Şartname Dokümanı

> Bu doküman, "Reddisqus" (web genelinde URL bazlı yorum/tartışma sistemi) için hazırlanan yönetici özeti ve teknik plandan çıkarılmıştır. Fonksiyonel ve fonksiyonel olmayan gereksinimleri numaralandırılmış, izlenebilir bir biçimde sunar.

## 1. Giriş

### 1.1 Amaç
Bu doküman, herhangi bir web sayfası URL'sine bağlı yorum/tartışma thread'leri oluşturmayı sağlayan; tarayıcı eklentisi ve PWA üzerinden erişilen; kimlik doğrulama, moderasyon ve bildirim alt sistemlerine sahip bir platformun gereksinimlerini tanımlar.

### 1.2 Kapsam
**Kapsam dahilinde:** URL normalizasyonu, thread/yorum yönetimi, kimlik doğrulama, moderasyon, bildirimler, tarayıcı eklentisi + PWA, keşif (trend/kategori/arama), temel analitik.

**Kapsam dışı (bu sürümde):** federasyon (ActivityPub), gerçek zamanlı sohbet (WebSocket), çoklu medya yorumlar, anketler, gamification — bkz. Bölüm 8, "Won't have".

### 1.3 Terimler ve Kısaltmalar
| Terim | Açıklama |
|---|---|
| Thread | Tek bir kanonik URL'ye bağlı yorum kümesi |
| Canonical URL | Normalizasyon kurallarından geçirilmiş, tekilleştirilmiş URL |
| JWT | JSON Web Token, kimlik doğrulama için kullanılan imzalı erişim tokenı |
| PWA | Progressive Web App |
| FR / NFR | Fonksiyonel Gereksinim / Fonksiyonel Olmayan Gereksinim |

## 2. Paydaşlar ve Roller

| Rol | Yetkiler |
|---|---|
| Ziyaretçi (anonim) | Yorumları okuyabilir; yorum yapamaz (yapılandırılabilir) |
| Kayıtlı Kullanıcı | Yorum yapar, oy verir, tepki verir, abone olur, şikayet eder |
| Moderatör | Yorumları düzenler/kaldırır, kullanıcı/IP yasaklar, rapor kuyruğunu yönetir |
| Doğrulanmış Site Sahibi | Kendi alan adı altındaki thread'leri onaylar, gizler veya kapatır |
| Sistem Yöneticisi | Genel platform, altyapı ve kullanıcı/rol yönetimi |

## 3. Fonksiyonel Gereksinimler

### 3.1 URL Normalizasyonu ve Thread Yönetimi (FR-URL)

| ID | Gereksinim |
|---|---|
| FR-URL-1 | Sistem, gelen her URL'yi RFC 3986'ya uygun biçimde normalize ETMELİDİR: şema/host küçük harfe çevrilir, ayrılmamış karakterlerdeki yüzde-kodlamalar çözülür, varsayılan portlar (80/443) kaldırılır, `.`/`..` yol segmentleri çözümlenir, boş yol için sonuna `/` eklenir, `#fragment` kaldırılır. |
| FR-URL-2 | Sorgu parametreleri alfabetik sıralanmalı; bilinen izleme parametreleri (`utm_*`, `fbclid`, `gclid` vb.) kaldırılmalı; içerik açısından anlamlı parametreler alan adı bazında beyaz listeye alınabilmelidir. |
| FR-URL-3 | `www` ve `www` olmayan biçimler, yapılandırılabilir bir kuralla tek bir kanonik forma indirgenmelidir. |
| FR-URL-4 | Hedef sayfada `<link rel="canonical">` etiketi veya `Link: rel=canonical` HTTP başlığı bulunuyorsa, sistem bunu normalize edilmiş URL'nin önüne geçirerek kanonik anahtar olarak kullanmalıdır. |
| FR-URL-5 | Bir thread, ilgili URL için ilk kez **kullanıcı eylemiyle** (görüntüleme/oluşturma isteği) sorgulandığında oluşturulmalıdır; salt sayfa ziyareti tek başına sunucu isteği veya kayıt tetiklememelidir (bkz. NFR-PRIV-1). |
| FR-URL-6 | Alan adı bazlı özel normalizasyon kuralları (bilinen parametre listeleri) yapılandırılabilir olmalıdır. |

### 3.2 Yorum Sistemi (FR-COM)

| ID | Gereksinim |
|---|---|
| FR-COM-1 | Sistem, yorumları `parent_id` ile self-join yapılan bir adjacency-list, materialized path (PostgreSQL `ltree`) veya closure table modeliyle saklamalıdır — model seçimi mimari kararla netleştirilmelidir (bkz. Bölüm 9, açık soru 4). |
| FR-COM-2 | Kimliği doğrulanmış kullanıcılar bir thread içindeki herhangi bir yorumu yanıtlayarak iç içe (nested) yorum oluşturabilmelidir. |
| FR-COM-3 | Yorumlar düzenlenebilmeli; en azından bir "düzenlendi" işareti tutulmalıdır. |
| FR-COM-4 | Silinen yorumlar sert silme yerine soft-delete ile işaretlenmeli ve thread bütünlüğünü koruyacak bir yer tutucu ile gösterilmelidir. |
| FR-COM-5 | Yorum listeleme sayfalama veya cursor tabanlı olmalı; büyük thread'lerin tamamı tek istekte döndürülmemelidir. |
| FR-COM-6 | Kullanıcılar yorumlara oy (+1/-1) ve emoji tepkisi ekleyebilmelidir. |
| FR-COM-7 | Yorum içerikleri tam metin aramaya açık olmalıdır (bkz. FR-DISC-3). |
| FR-COM-8 | Tüm yorum içerikleri sunucu tarafında XSS'e karşı sanitize edilmelidir (bkz. NFR-SEC-1). |

### 3.3 Kimlik Doğrulama ve Yetkilendirme (FR-AUTH)

| ID | Gereksinim |
|---|---|
| FR-AUTH-1 | OAuth 2.0 / OpenID Connect ile üçüncü taraf girişi (Google, GitHub) desteklenmelidir. |
| FR-AUTH-2 | E-posta/parola ile yerel kayıt desteklenmeli; hesap yalnızca e-posta doğrulaması tamamlandıktan sonra aktifleşmelidir. |
| FR-AUTH-3 | Girişte kısa ömürlü (dakika–saat) ve RS256 ile imzalanmış bir JWT erişim tokenı ile birlikte, kullanımda rotasyona uğrayan, daha uzun ömürlü bir refresh token verilmelidir. |
| FR-AUTH-4 | "Şifremi unuttum" ve şifre sıfırlama, tek kullanımlık, süreli token'lar üzerinden yapılmalıdır. |
| FR-AUTH-5 | Kullanıcı çıkış yaptığında ilgili refresh token(lar) sunucu tarafında iptal edilebilmelidir. |
| FR-AUTH-6 | Sistem, Bölüm 2'de tanımlanan rolleri (Ziyaretçi, Kayıtlı Kullanıcı, Moderatör, Doğrulanmış Site Sahibi, Sistem Yöneticisi) desteklemelidir. |

### 3.4 Moderasyon (FR-MOD)

| ID | Gereksinim |
|---|---|
| FR-MOD-1 | Yeni yorumlar otomatik küfür/kelime filtresinden geçirilmelidir. |
| FR-MOD-2 | IP ve kullanıcı bazlı hız sınırlama (rate limiting) uygulanmalıdır. |
| FR-MOD-3 | Spam/toksisite tespiti için bir ML sınıflandırıcı veya harici bir servis (ör. Perspective API) entegre edilebilmeli; sonuçlar moderasyon kuyruğunda önceliklendirme için kullanılmalıdır. |
| FR-MOD-4 | Anonim veya düşük itibarlı kullanıcı gönderileri için CAPTCHA/hCaptcha tetiklenebilmelidir. |
| FR-MOD-5 | Kullanıcılar herhangi bir yorumu raporlayabilmeli; raporlar moderasyon kuyruğuna düşmelidir. |
| FR-MOD-6 | Moderatörler yorumu düzenleyebilmeli, kaldırabilmeli veya kullanıcı/IP'yi geçici ya da kalıcı olarak yasaklayabilmelidir. |
| FR-MOD-7 | Site sahipleri, DNS TXT kaydı veya HTML meta etiketi ile alan adı sahipliğini doğrulayabilmelidir. |
| FR-MOD-8 | Doğrulanmış site sahipleri kendi alan adları altındaki thread'leri onaylayabilmeli, gizleyebilmeli veya tamamen kapatabilmelidir. |
| FR-MOD-9 | Sahibi doğrulanmamış bir alan adında yeni oluşturulan thread'ler ek incelemeye (ör. daha sıkı oran sınırlama, otomatik gözden geçirme) tabi tutulmalıdır (bkz. Bölüm 9, açık soru 1). |

### 3.5 Bildirimler (FR-NOT)

| ID | Gereksinim |
|---|---|
| FR-NOT-1 | Web Push (VAPID) ile tarayıcı bildirimleri desteklenmelidir. |
| FR-NOT-2 | E-posta bildirimleri, kullanıcı tercihine göre anlık veya özet (digest) sıklığında gönderilmelidir. |
| FR-NOT-3 | Uygulama içi bildirim akışı sağlanmalıdır. |
| FR-NOT-4 | Kullanıcılar thread, kategori veya anahtar kelime bazında abone olabilmeli/aboneliği bırakabilmelidir. |
| FR-NOT-5 | Tüm bildirim kanalları için açık bir opt-out mekanizması bulunmalıdır. |

### 3.6 Tarayıcı Eklentisi ve PWA (FR-UX)

| ID | Gereksinim |
|---|---|
| FR-UX-1 | Tarayıcı eklentisi, kullanıcı araç çubuğu simgesine tıkladığında geçerli sekmenin URL'si için thread'i getirmeli veya oluşturmalıdır. |
| FR-UX-2 | Eklenti, sayfa yüklendiğinde **arka planda otomatik** sunucu isteği göndermemelidir; ağ isteği yalnızca açık kullanıcı eylemiyle tetiklenmelidir (bkz. NFR-PRIV-1). |
| FR-UX-3 | PWA, service worker ile statik varlıkları önbelleğe almalı ve mobilde yüklenebilir olmalıdır. |
| FR-UX-4 | Kullanıcılar OAuth akışlarıyla hem eklenti hem PWA üzerinden oturum açabilmeli; oturum iki yüzey arasında paylaşılmalıdır. |
| FR-UX-5 | Her thread için kısa/paylaşılabilir bir bağlantı üretilmelidir. |

### 3.7 Keşif: Trend, Kategori, Arama, Analitik (FR-DISC)

| ID | Gereksinim |
|---|---|
| FR-DISC-1 | "Hot", "New" ve "Top" sıralama seçenekleri sunulmalı; "Hot" skoru oy sayısı ve zaman azalımını (time-decay) birlikte kullanan bir formülle hesaplanmalıdır. |
| FR-DISC-2 | Thread'ler otomatik (ML tabanlı metin sınıflandırma) veya kullanıcı etiketleme yoluyla kategorilere ayrılabilmelidir. |
| FR-DISC-3 | Thread ve yorumlar üzerinde tam metin arama sağlanmalıdır. |
| FR-DISC-4 | Yöneticiler için temel kullanım metriklerini (aktif thread, yorum hacmi, yeni kayıt) gösteren bir analitik panosu bulunmalıdır. |

### 3.8 API (FR-API)

- **FR-API-1:** Tüm uç noktalar bir sürüm ön ekiyle (`/v1/…`) yayımlanmalı; kırıcı değişiklikler yeni bir sürümde yapılmalıdır (bkz. Bölüm 9, açık soru 5).
- **FR-API-2:** Sistem en azından aşağıdaki endpoint setini sağlamalıdır:

| Metod | Endpoint | Kimlik Doğ. | Açıklama |
|---|---|---|---|
| GET | `/v1/threads?url=` | Hayır | URL için thread getir/oluştur |
| GET | `/v1/threads/{tid}/comments` | Hayır | Yorumları sayfalı listele |
| POST | `/v1/threads/{tid}/comments` | Evet | Yorum ekle |
| POST | `/v1/comments/{cid}/vote` | Evet | Oy ver |
| POST | `/v1/comments/{cid}/reactions` | Evet | Tepki ekle |
| POST | `/v1/threads/{tid}/subscribe` | Evet | Thread aboneliği |
| POST | `/v1/auth/register`, `/login`, `/refresh`, `/forgot-password`, `/reset-password` | Karışık | Kimlik doğrulama akışları |
| POST | `/v1/moderation/report` | Evet | Yorum raporla |
| GET | `/v1/search?q=` | Hayır | Arama |

- **FR-API-3:** Tüm yazma işlemleri (yorum, oy, rapor) kimlik doğrulama gerektirmeli; okuma işlemleri varsayılan olarak herkese açık olmalıdır.
- **FR-API-4:** Her endpoint için hız sınırı (ör. 60 istek/dk/kullanıcı) tanımlanmalı, aşımda HTTP 429 döndürülmelidir.

## 4. Fonksiyonel Olmayan Gereksinimler

### 4.1 Performans (NFR-PERF)
- **NFR-PERF-1:** Sistem, referans yük senaryosunda dakikada ~10.000 yazma ve ~100.000 okuma isteğini karşılayabilmelidir.
- **NFR-PERF-2:** Popüler thread'ler için önbellek katmanı (Redis/Memcached), tipik okuma isteklerinin büyük kısmını veritabanına dokunmadan yanıtlamalıdır.
- **NFR-PERF-3:** Yorum ağacı yeniden hesaplama gibi ağır işler senkron istek döngüsünden çıkarılıp arka plan işçilerine devredilmelidir.

### 4.2 Ölçeklenebilirlik (NFR-SCALE)
- **NFR-SCALE-1:** Veri, `thread_id` üzerinden yatay olarak parçalanabilir (shardable) olmalıdır.
- **NFR-SCALE-2:** Yazma-ağır işlemler için birincil ilişkisel veritabanı, okuma-ağır yorum ağaçları için ayrı, okumaya optimize bir depo (ör. Cassandra) kullanılabilmelidir.
- **NFR-SCALE-3:** Birden fazla depo arasında veri çoğaltıldığında (dual-write) bir uzlaştırma/senkronizasyon mekanizması (ör. change-data-capture) tanımlanmalı; sessiz veri sapması kabul edilemez.

### 4.3 Güvenlik (NFR-SEC)
- **NFR-SEC-1:** Tüm kullanıcı girdileri XSS'e karşı sanitize edilmeli; içerik güvenliği politikası (CSP) uygulanmalıdır.
- **NFR-SEC-2:** CSRF token'ları veya SameSite çerez politikalarıyla CSRF saldırıları engellenmelidir.
- **NFR-SEC-3:** JWT doğrulamasında imza algoritması sabitlenmeli/allow-list olmalı; JWT içinde kişisel veri (PII) taşınmamalıdır.
- **NFR-SEC-4:** Tarayıcı eklentisi, gerekli olan **asgari** izin setiyle tasarlanmalıdır (mümkünse geniş `<all_urls>` yerine `activeTab` gibi dar kapsamlı bir izin modeli).

### 4.4 Gizlilik ve Uyumluluk (NFR-PRIV)
- **NFR-PRIV-1:** Sistem, kullanıcının yalnızca ziyaret ettiği ancak hiçbir etkileşimde bulunmadığı URL'leri sunucuya iletmemeli/loglamamalıdır; thread sorgusu yalnızca açık kullanıcı eylemiyle tetiklenmelidir.
- **NFR-PRIV-2:** Kişisel veri toplama asgari düzeyde tutulmalı (data minimization); gerekiyorsa IP adresleri hash'lenerek saklanmalıdır.
- **NFR-PRIV-3:** Kullanıcı hesap/veri silme talep edebilmeli; silme işlemi birincil veritabanı, okuma-optimize depo, önbellek, arama indeksi, bildirim kuyruğu ve yedekler dahil **tüm** depolara yayılmalıdır.
- **NFR-PRIV-4:** Sistem, GDPR ve (Türkiye'de faaliyet söz konusuysa) KVKK kapsamında bir veri işleme envanteri ve aydınlatma metni sağlamalıdır.
- **NFR-PRIV-5:** Alan adı sahibi doğrulanmamış bir sayfada thread oluşturma akışı için ayrı bir gizlilik/hukuki risk değerlendirmesi yapılmalıdır (bkz. Bölüm 9).

### 4.5 Kullanılabilirlik ve Erişilebilirlik (NFR-A11Y)
- **NFR-A11Y-1:** PWA ve eklenti arayüzleri WCAG 2.1 AA düzeyinde erişilebilir olmalıdır.
- **NFR-A11Y-2:** Arayüz çok dilli olmalı; moderasyon filtreleri dil bazında ayrı listeler içermelidir.

### 4.6 Sürdürülebilirlik ve Gözlemlenebilirlik (NFR-OPS)
- **NFR-OPS-1:** Üçüncü taraf bağımlılıklarının (OAuth sağlayıcı, spam API'si) kesintisinde zarif bozulma (graceful degradation) sağlanmalıdır.
- **NFR-OPS-2:** Temel metrikler (yorum hacmi, hata oranı, gecikme) için izleme/loglama sağlanmalıdır.
- **NFR-OPS-3:** Kod tabanı otomatik testlerle (birim, entegrasyon, temel yük testi) desteklenmeli; canlı öncesi güvenlik testi planlanmalıdır.

## 5. Veri Modeli

```mermaid
erDiagram
    USER ||--o{ THREAD : creates
    USER ||--o{ COMMENT : authors
    THREAD ||--o{ COMMENT : contains
    COMMENT ||--o{ COMMENT : replies
    COMMENT ||--o{ NOTIFICATION : triggers
    USER ||--o{ NOTIFICATION : receives
    USER ||--o{ REACTION : makes
    COMMENT ||--o{ REACTION : has
```
*(Not: Orijinal dokümandaki diyagram, dönüştürme sırasında düz bir kenar/etiket listesine indirgenmiş görünüyordu. Yukarıdaki ilişkiler, o listedeki 8 etiket ile eşlik eden açıklama metninden yeniden inşa edilmiştir.)*

**Temel varlıklar:**

| Varlık | Anahtar Alanlar |
|---|---|
| Thread | thread_id, url (kanonik), title, created_at, created_by |
| Comment | id, thread_id, parent_id, user_id, content, created_at, updated_at, is_deleted |
| User | id, email, oauth_provider(lar), role |
| Reaction | id, comment_id, user_id, type |
| Notification | id, user_id, comment_id/thread_id, type, read_at |

## 6. Sistem Kısıtları ve Önerilen Teknoloji Yığını

| Katman | Öneri |
|---|---|
| Backend | Node.js/Express veya Python/Django; GraphQL isteğe bağlı |
| Birincil veritabanı | PostgreSQL (`ltree` desteğiyle) |
| Okumaya-optimize depo | Cassandra / ScyllaDB (ölçekleme fazında) |
| Önbellek | Redis / Memcached |
| Arama | Elasticsearch |
| Kimlik doğrulama | Passport.js / django-allauth veya Keycloak / Auth0 |
| Bildirim | web-push (VAPID), SendGrid / Amazon SES |
| Moderasyon | Perspective API / AWS Comprehend, reCAPTCHA / hCaptcha |
| Frontend | React (PWA), WebExtension API |
| DevOps | Docker, Kubernetes, Terraform, Prometheus/Grafana, ELK |

## 7. Varsayımlar

- Başlangıç ölçeği ~10M sayfa × ortalama 20 yorum ≈ 200M yorum olarak planlanmıştır.
- İlk sürümü 2–3 kişilik bir ekip geliştirecektir.
- Ürün, self-hosted/açık kaynak bileşenlere öncelik verecek, tescilli sağlayıcılara kilitlenmeyecektir.
- Kullanıcılar İngilizce dışı içerikte de yorum yapabilecektir (moderasyon/i18n etkisi Bölüm 9'da).

## 8. Öncelik Matrisi (MoSCoW)

| Öncelik | Kapsam |
|---|---|
| **Must have** | Temel URL normalizasyonu, yorum CRUD + tekil veri modeli, yerel kimlik doğrulama + JWT, temel moderasyon (filtre, rate-limit, rapor), Postgres + Redis altyapısı |
| **Should have** | OAuth sosyal giriş, e-posta doğrulama/şifre sıfırlama, bildirimler (push + e-posta), eklenti + PWA (asgari izinle), site sahibi doğrulama |
| **Could have** | Trend algoritması, otomatik kategori sınıflandırma, tam metin arama, analitik panosu, kısa URL, Cassandra/ölçekleme katmanı |
| **Won't have (bu fazda)** | Federasyon (ActivityPub), gerçek zamanlı (WebSocket) sohbet, çoklu medya yorumlar, anketler, gamification, offline sync |

## 9. Açık Sorular (Karar Bekleyen Noktalar)

1. **Rıza modeli:** Doğrulanmamış alan adlarında thread oluşturma varsayılan olarak açık (opt-out) mı kalmalı, yoksa kişisel/kurumsal olmayan siteler için opt-in bir doğrulama ön koşulu mu getirilmeli?
2. **"Chat" kapsamı:** Ürün adında geçen "chat" gerçek zamanlı (WebSocket/SSE) bir deneyimi mi ifade ediyor, yoksa geleneksel yorum/yenileme modeli mi yeterli?
3. **İş modeli:** Gelir stratejisi (ücretsiz/ücretli katman, reklamsız model, kurumsal SSO) netleştirilmeli; bu, altyapı bütçesini ve hız sınırı politikalarını doğrudan etkiler.
4. **Veri modeli seçimi:** Adjacency list / materialized path (`ltree`) / closure table arasında nihai seçim yapılmalı.
5. **Eklenti izin modeli:** `activeTab` gibi dar kapsamlı mı, yoksa arka plan ön-getirme (prefetch) yapabilen geniş izinli mi bir model benimsenecek? (Mağaza inceleme süreci ve kullanıcı güveni üzerinde doğrudan etkisi var.)
6. **Efor tahmini:** Mevcut 30–45 kişi-hafta / 2–3 geliştirici tahmini, yüksek karmaşıklıklı bileşenler (dağıtık veritabanı işletimi, ML moderasyon) için uzman kaynak ihtiyacını ve tarayıcı mağazası inceleme takvimini (ayrı bir dış bağımlılık olarak) hesaba katıyor mu?

## 10. Kaynak

Bu doküman, kullanıcının paylaştığı "Reddisqus" yönetici özeti ve teknik plan dokümanından çıkarılmış ve yapılandırılmıştır.
