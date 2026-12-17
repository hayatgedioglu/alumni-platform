# Alumni - University Communication and Alumni Tracking Platform

Bu proje, **.NET 8** üzerinde **Clean Architecture** ve **MVC (Model-View-Controller)** mimari prensipleri doğrultusunda geliştirilmiş kurumsal bir üniversite mezun takip ve iletişim platformudur.

---

## 🏛️ 1. MVC Mimarisi (Model - View - Controller)

Uygulama, sorumlulukların ayrılması (*Separation of Concerns*) ilkesine dayanarak klasik **MVC** deseni ile katmanlı Clean Architecture mimarisini harmanlamaktadır:

```text
       ┌────────────────────────────────────────────────────────┐
       │                        BROWSER                         │
       └────────────────────┬──────────────▲────────────────────┘
                            │ HTTP Request │ HTML / JSON Response
                            ▼              │
       ┌────────────────────────────────────────────────────────┐
       │                      CONTROLLER                        │
       │  • UserController (/users)      -> MVC View Controller │
       │  • ApiUserController (/api/users)-> REST API Controller│
       │  • AnnouncementsViewController  -> MVC View Controller │
       │  • AnnouncementsController      -> REST API Controller │
       │  • AutoController (/, /hello)   -> Basic Route Cont.   │
       └──────────────┬───────────────────────────▲─────────────┘
                      │ İşlemi Yürüt              │ Modeli Gönder
                      ▼                           │
       ┌───────────────────────────┐  ┌───────────┴─────────────┐
       │           MODEL           │  │          VIEW           │
       │  • User (CRUD Functions)  │  │  • Razor Views (.cshtml)│
       │  • Announcement           │──┼─>• Users/Index, Create, │
       │  • DTOs (Data Transfer)   │  │    Details, Edit        │
       │  • InMemory Stores        │  │  • Announcements Views  │
       └───────────────────────────┘  └─────────────────────────┘
```

### 🔹 Model (M)
* **Konum:** `src/Alumni.Domain/Entities/` ve `src/Alumni.Business/DTOs/`
* **Görevi:** Veri yapılarını, iş nesnelerini ve iş kurallarını barındırır.
* **Örnek:** `User` modeli, veritabanı bağlantısı olmaksızın (*without database connection*) bellek içi `Create`, `GetAll`, `GetById`, `Update` ve `Delete` CRUD fonksiyonlarını içerir.

### 🔹 View (Görünüm - V)
* **Konum:** `src/Alumni.API/Views/`
* **Görevi:** Kullanıcıya sunulan arayüz katmanıdır. Razor (`.cshtml`) şablonları ve modern Bootstrap tasarımı kullanılarak dinamik HTML çıktısı üretir.
* **Rotalar:**
  * `Views/Users/Index.cshtml` → Kullanıcı listeleme ve hızlı ekleme formu
  * `Views/Users/Create.cshtml` → Yeni kullanıcı oluşturma sayfası
  * `Views/Users/Details.cshtml` → Kullanıcı profil kartı ve detayları
  * `Views/Users/Edit.cshtml` → Kullanıcı bilgilerini güncelleme formu
  * `Views/Announcements/...` → Duyuru görüntüleme ve CRUD sayfaları

### 🔹 Controller (Denetleyici - C)
* **Konum:** `src/Alumni.API/Controllers/`
* **Görevi:** Gelen HTTP isteklerini karşılar, Model katmanındaki metodları çağırır ve uygun View'ı veya JSON yanıtını döner.
* **Controller Yapısı:**
  * `UserController` (`/users`) → HTML View katmanını yöneten MVC Controller.
  * `ApiUserController` (`/api/users`) → REST API isteklerini karşılayan API Controller.
  * `AnnouncementsViewController` (`/announcements`) → Duyuru HTML View Controller.
  * `AnnouncementsController` (`/api/announcements`) → Duyuru REST API Controller.
  * `AutoController` (`/`, `/hello`, `/sum`) → Temel rota alıştırmaları controller'ı.

---

## 📂 2. Proje Dizin, Klasör ve Dosya Yapısı (Directories, Folders, Files)

```text
Alumni-Backend/
│
├── Alumni.sln                             # Visual Studio / .NET Ana Solution Çözüm Dosyası
├── README.md                              # Proje Dokümantasyonu ve MVC Mimarisi Açıklaması
├── .gitignore                             # Git kaynak kontrolü istisna tanımları
│
└── src/
    │
    ├── Alumni.Domain/                     # [MODEL KATMANI] Temel Varlıklar ve Arayüzler
    │   ├── Alumni.Domain.csproj           # Domain katmanı proje dosyası
    │   ├── Entities/                      # Veri Modelleri (Entities)
    │   │   ├── User.cs                    # User Modeli (Bellek içi CRUD fonksiyonları dahil)
    │   │   ├── Announcement.cs            # Duyuru Modeli
    │   │   ├── AlumniProfile.cs           # Mezun profil bilgileri
    │   │   ├── Academician.cs             # Akademisyen profil bilgileri
    │   │   ├── Department.cs              # Üniversite bölümleri modeli
    │   │   ├── Company.cs                 # Şirket bilgileri modeli
    │   │   └── EmploymentHistory.cs       # Mezun iş geçmişi ilişkisi
    │   ├── Enums/
    │   │   └── UserRole.cs                # Roller: Admin, Alumni, Academician
    │   └── Interfaces/                    # Veri erişim soyutlamaları (IRepository, IUserRepository vb.)
    │
    ├── Alumni.Business/                   # [İŞ MANTIĞI] Servisler, DTO'lar ve Doğrulamalar
    │   ├── Alumni.Business.csproj         # Business katmanı proje dosyası
    │   ├── DTOs/                          # Veri Transfer Nesneleri (Data Transfer Objects)
    │   │   ├── User/                      # User DTO'ları (Create, Update, Patch, UserDto)
    │   │   ├── Announcement/              # Duyuru DTO'ları
    │   │   ├── Auth/                      # Giriş/Kayıt DTO'ları
    │   │   ├── Alumni/                    # Mezun profili DTO'ları
    │   │   └── Academician/               # Akademisyen DTO'ları
    │   └── Services/                      # İş Mantığı ve Bellek İçi Veri Yöneticileri
    │       ├── InMemoryUserStore.cs       # Veritabanı olmadan User CRUD arayüzü ve implementasyonu
    │       ├── IAnnouncementStore.cs      # Duyuru CRUD arayüzü ve in-memory yöneticisi
    │       ├── AuthService.cs             # Kimlik doğrulama ve JWT servisi
    │       ├── AlumniService.cs           # Mezun servis mantığı
    │       └── AcademicianService.cs      # Akademisyen servis mantığı
    │
    ├── Alumni.DataAccess/                 # [VERİ ERİŞİM] DbContext ve Repository Deseni
    │   ├── Alumni.DataAccess.csproj       # DataAccess katmanı proje dosyası
    │   ├── Context/
    │   │   └── AlumniDbContext.cs         # EF Core DbContext ve ModelBuilder konfigürasyonları
    │   ├── Migrations/                    # EF Core SQLite veritabanı migration dosyaları
    │   └── Repositories/                  # Generic ve varlığa özel repository implementasyonları
    │
    ├── Alumni.API/                        # [SUNUM & CONTROLLER] Web API, MVC Controller ve View'lar
        ├── Alumni.API.csproj              # API katmanı proje dosyası (MVC & Swagger etkin)
        ├── Program.cs                     # Uygulama başlangıç yapılandırması (DI, Middleware, Swagger)
        ├── appsettings.json               # Konfigürasyon ve bağlantı dizesi ayarları
        │
        ├── Middlewares/                   # [GÜVENLİK, LOG & HATA YÖNETİMİ]
        │   ├── ExceptionGuardianMiddleware.cs # 5xx Global Exception Handler & logs/error.logs dosya loglayıcı
        │   ├── LoggerMiddleware.cs        # Formatlı istek/yanıt terminal loglayıcı (time|method|route|status|duration)
        │   └── NotFoundGuardianMiddleware.cs  # 404 Guardian (JSON reason hata dönüşü & 404.html yönlendirmesi)
        │
        ├── Controllers/                   # [CONTROLLER KATMANI]
        │   ├── HomeController.cs          # Modern portal ana sayfası & /404 endpoint'i
        │   ├── JobPostingsController.cs   # İş ilanları REST API (Doğrudan & İç İçe Rotalar)
        │   ├── JobPostingsViewController.cs# İş ilanları MVC Razor Controller
        │   ├── ApplicationsViewController.cs # Başvurular paneli Razor Controller
        │   ├── ApplicationsController.cs  # Başvurular REST API Controller
        │   ├── UserController.cs          # MVC Controller -> /users (View tabanlı CRUD)
        │   ├── ApiUserController.cs       # API Controller -> /api/users (REST API CRUD)
        │   ├── AnnouncementsViewController.cs # MVC Controller -> /announcements
        │   ├── AnnouncementsController.cs # API Controller -> /api/announcements
        │   ├── AutoController.cs          # Temel Rotalar: /, /hello, /hello/{name}, /sum/{n1}/{n2}
        │   ├── AuthController.cs          # JWT Login / Register
        │   ├── AlumniController.cs        # Mezun API işlemleri
        │   ├── AcademicianController.cs   # Akademisyen API işlemleri
        │   ├── DepartmentController.cs    # Bölüm API işlemleri
        │   └── HealthController.cs        # Sağlık kontrolü (/api/health)
        │
        ├── Views/                         # [VIEW GÖRÜNÜM KATMANI - Razor .cshtml]
        │   ├── Home/
        │   │   └── Index.cshtml           # Modern portal ana sayfası (Hero, İstatistikler)
        │   ├── JobPostings/
        │   │   ├── Index.cshtml           # İlan listesi ve filtreleme
        │   │   ├── Create.cshtml          # Yeni ilan yayınlama formu (Validation destekli)
        │   │   ├── Details.cshtml         # İlan detay ve başvuru kartı
        │   │   └── Apply.cshtml           # Başvuru formu
        │   ├── Applications/
        │   │   └── Index.cshtml           # Başvuru yönetim paneli
        │   ├── Users/
        │   │   ├── Index.cshtml           # Kullanıcı tablosu & hızlı kayıt görünümü
        │   │   ├── Create.cshtml          # Yeni kullanıcı ekleme sayfası
        │   │   ├── Details.cshtml         # Kullanıcı detay kartı görünümü
        │   │   └── Edit.cshtml            # Kullanıcı güncelleme sayfası
        │   └── Announcements/
        │       ├── Index.cshtml           # Duyurular listesi görünümü
        │       ├── Create.cshtml          # Duyuru oluşturma sayfası
        │       ├── Details.cshtml         # Duyuru detay sayfası
        │       └── Edit.cshtml            # Duyuru düzenleme sayfası
        │
        └── wwwroot/                       # [STATİK VARLIKLAR & HIZLI HTML ARAYÜZLERİ]
            ├── 404.html                   # 404 Guardian generic hata sayfası
            ├── index.html                 # Statik portal ana sayfası
            ├── users.html                 # Fetch API tabanlı kullanıcılar sayfası
            ├── job-postings.html          # Fetch API tabanlı iş ilanları sayfası
            └── announcements.html         # Fetch API tabanlı duyurular sayfası
```

---

## 🚦 3. Rotalar ve Uç Noktalar (Routes & Endpoints)

### A. Kullanıcı Yönetimi Rotaları (User & ApiUser)

| Controller | Method | Rota | Açıklama |
|---|---|---|---|
| **UserController** (View) | `GET` | `/users` | Kullanıcı listesi HTML arayüzü |
| **UserController** (View) | `GET` | `/users/create` | Yeni kullanıcı oluşturma sayfası |
| **UserController** (View) | `POST` | `/users/create` | Yeni kullanıcı oluşturma formu gönderimi |
| **UserController** (View) | `GET` | `/users/details/{id}` | Kullanıcı detay sayfası |
| **UserController** (View) | `GET` | `/users/edit/{id}` | Kullanıcı düzenleme sayfası |
| **UserController** (View) | `POST` | `/users/edit/{id}` | Güncellenen bilgileri kaydetme |
| **UserController** (View) | `POST` | `/users/delete/{id}` | Kullanıcıyı silme |
| **ApiUserController** (API) | `GET` | `/api/users` | Tüm kullanıcıları JSON olarak listeler |
| **ApiUserController** (API) | `GET` | `/api/users/{id}` | ID'ye göre kullanıcı detayını döner |
| **ApiUserController** (API) | `POST` | `/api/users` | Yeni kullanıcı kaydeder (JSON) |
| **ApiUserController** (API) | `PUT` | `/api/users/{id}` | Kullanıcıyı tamamen günceller |
| **ApiUserController** (API) | `PATCH` | `/api/users/{id}` | Kullanıcıyı kısmi günceller |
| **ApiUserController** (API) | `DELETE`| `/api/users/{id}` | Kullanıcıyı siler (204 No Content) |

### B. Temel Tahta Rotaları (AutoController)

* `GET /` → `"ok"`
* `GET /hello` → `"Hello, World!"`
* `GET /hello/{name}` → `"Hello, {Name}!"` *(Örn: `/hello/emre` → `"Hello, Emre!"`)*
* `GET /sum/{number1}/{number2}` → Toplam sonucu *(Örn: `/sum/5/3` → `"8"`)*

---

## 🛡️ 4. Middleware & Koruma Mimarisi (Guardians & Logging)

Sistem mimarisi, gelen HTTP isteklerini güvenlik, izlenebilirlik ve hata toleransı sağlamak adına sıralı özel middleware katmanlarıyla donatılmıştır:

```text
HTTP Request
    │
    ▼
┌───────────────────────────────────┐
│ 1. ExceptionGuardianMiddleware     │ -> 5xx Hataları yakalar, logs/error.logs'a yazar, JSON 500 döner
└─────────────────┬─────────────────┘
                  ▼
┌───────────────────────────────────┐
│ 2. LoggerMiddleware               │ -> Terminale "time | method | route | status | duration" yazar
└─────────────────┬─────────────────┘
                  ▼
┌───────────────────────────────────┐
│ 3. NotFoundGuardianMiddleware     │ -> 404 durumunda API için detaylı JSON 'reason', tarayıcı için 404.html sunar
└─────────────────┬─────────────────┘
                  ▼
┌───────────────────────────────────┐
│ 4. Controllers & Static Endpoints │ -> İş mantığı, API endpoint'leri ve Razor/HTML görünümleri
└───────────────────────────────────┘
```

### 1. 5xx Guardian (`ExceptionGuardianMiddleware`)
* **Görevi:** Uygulama genelinde fırlatılan yakalanmamış istisnaları (Unhandled Exceptions) ele alır.
* **İstemci Yanıtı:** Standardize edilmiş anlaşılır `500 Internal Server Error` JSON modeli döner:
  ```json
  {
    "statusCode": 500,
    "error": "Internal Server Error",
    "message": "Sunucuda beklenmeyen bir hata meydana geldi.",
    "detail": "Hata detayı (Development modunda)",
    "path": "/api/...",
    "method": "POST",
    "timestamp": "2026-11-16T21:27:00Z"
  }
  ```
* **Dosya Loglama (`logs/error.logs`):** İstisna detaylarını (tarih-saat, HTTP metodu, rota, exception tipi, mesaj ve stack trace) `logs/error.logs` dosyasına yazar. Dizin yoksa otomatik oluşturulur; `.gitignore` ile repodan hariç tutulur.

### 2. Formatlı İstek Loglayıcı (`LoggerMiddleware`)
* **Görevi:** Gelen her HTTP isteğini işleme süresiyle birlikte konsola loglar.
* **Format:** `time | method | route | res type (status code) | duration`
* **Örnek Konsol Çıktısı:**
  ```text
  10:20:30 POST /api/users 201 18ms
  10:20:35 GET /job-postings 200 4ms
  10:21:02 GET /api/bilinmeyen-rota 404 1ms
  ```

### 3. 404 Guardian (`NotFoundGuardianMiddleware`) & Generic 404 Sayfası
* **Görevi:** Sunucuda tanımlı olmayan rotalara yapılan istekleri yakalar.
* **API / JSON İstekleri:** Açıklayıcı bir `reason` ve öneri içeren JSON formatında hata döner:
  ```json
  {
    "statusCode": 404,
    "error": "Not Found",
    "reason": "Belirtilen rota veya kaynak sunucuda bulunamadı: 'GET /api/bilinmeyen-rota'",
    "path": "/api/bilinmeyen-rota",
    "method": "GET",
    "timestamp": "2026-11-16T21:12:27Z",
    "suggestion": "Lütfen rota adını, parametreleri veya Swagger dokümantasyonunu (/swagger) kontrol ediniz."
  }
  ```
* **Tarayıcı / HTML İstekleri:** Kullanıcıyı modern tasarımlı `/404` (`wwwroot/404.html`) sayfasına yönlendirerek güvenli geri dönüş butonları sunar.

---

## 📘 5. Swagger Dokümantasyonu

* **Swagger UI Adresi:** **`http://localhost:5185/swagger`**
* Tüm REST API rotaları (`/api/users`, `/api/announcements`, `/api/auth` vb.) Swagger üzerinde şemaları, durum kodları ve parametreleriyle eksiksiz belgelenmiştir.

---

## 🎨 Tasarım

Platformun görsel kimliği ve arayüz standartları iki temel dokümanda tanımlanmıştır:

* **[brand.md](./brand.md):** Marka adı, misyon, ses tonu, metin tabanlı logo kuralları, WCAG AA uyumlu renk paleti, tipografi ve Bootstrap Icons ikonografi standartlarını içerir.
* **[DESIGN.md](./DESIGN.md):** CSS değişken token'larını, bileşen kurallarını (navbar, footer, kartlar, formlar, tablolar, rozetler, uyarılar, boş durumlar), erişilebilirlik ilkelerini, responsive davranışları ve sayfa düzenlerini belgeler.

[`src/Alumni.API/wwwroot/css/site.css`](./src/Alumni.API/wwwroot/css/site.css) dosyası bu tasarım sisteminin tek doğruluk kaynağıdır (`single source of truth`). `brand.md` ve `DESIGN.md`'de tanımlanan tüm renk, tipografi, boşluk, köşe yuvarlaklığı ve gölge token'larını `:root` CSS değişkenleri olarak barındırır; tüm Razor görünümleri (`Views/`) ve statik HTML sayfaları (`wwwroot/`) sayfa içi `<style>` blokları olmadan ortak `site.css` üzerinden aynı görsel bütünlüğü paylaşır.

---

## 🔐 Kimlik Doğrulama ve Roller

Platform, web arayüzü ve REST API için **Policy Scheme** tabanlı çift kimlik doğrulama yapısı kullanır:

* **Cookie + JWT Policy Scheme:** Gelen istekte `Authorization: Bearer ...` başlığı bulunuyorsa **JWT Bearer**, aksi halde **Cookie Authentication (`Alumni.Auth`)** şeması devreye girer. Tüm kullanıcılar SQLite veritabanında (`IUserRepository`) BCrypt şifre hash'i ile saklanır ve tüm web POST formları `[ValidateAntiForgeryToken]` ile korunur.
* **`AuthGuardMiddleware`:** `Program.cs` pipeline'ında `UseAuthentication → UseAuthorization → AuthGuardMiddleware` sırasıyla çalışır. Korunan web sayfalarına (`/Admin`, `/Account/Profile`, `/applications`, ilan oluşturma ve başvuru sayfaları) giriş yapmadan erişenleri `/Account/Login?returnUrl=...` adresine, yetkisiz rollere sahip kullanıcıları `/Account/AccessDenied` sayfasına yönlendirir; `/api` isteklerine dokunmaz.
* **Roller ve Yetkiler:** Sistemde **Ziyaretçi**, **Alumni (Mezun)**, **Academician (Akademisyen)** ve **Admin (Yönetici)** rolleri bulunur (ayrıntılı yetki matrisi için bkz. [`ddd.md`](./ddd.md)). Hem web (`/Account/Register`) hem API (`POST /api/auth/register`) kaydında rol her zaman varsayılan olarak `Alumni` atanır; pasif (`IsActive = false`) kullanıcılar giriş yapamaz.
* **Kullanıcı ve Yönetim Sayfaları:**
  * `/Account/Register`, `/Account/Login`, `/Account/Logout`, `/Account/AccessDenied`, `/Account/Profile` (profil düzenleme ve şifre değiştirme)
  * `/applications` (Alumni için yalnızca kendi başvurularını gösteren **Başvurularım** görünümü)
  * `/Admin` ve `/Admin/Users` (sadece `Admin` rolü için özet paneli, arama/filtre, rol değiştirme ve aktif/pasif yönetimi)

> **Başlangıç Admin Hesabı (Ortam Değişkeni / User Secrets ile):**
> Uygulama ilk açıldığında veritabanında hiç `Admin` hesabı yoksa `AdminSeed:Email` (`AdminSeed__Email`) ve `AdminSeed:Password` (`AdminSeed__Password`) değerleri tanımlıysa başlangıç yöneticisi otomatik oluşturulur. Bu değerler güvenlik nedeniyle repoya veya `appsettings.json` dosyasına yazılmaz; yerelde `dotnet user-secrets`, canlıda ise Render Environment Variables üzerinden verilir.

---

## 📧 Servis Katmanı

İş mantığı servis arayüzleri `Alumni.Business` katmanında tanımlanır ve `Program.cs` içinde Dependency Injection (DI) konteynerine kaydedilir:

### 1. E-Posta Servisi (`IEmailService` / `SmtpEmailService`)
* **MailKit SMTP:** E-posta gönderimi `MailKit` kütüphanesi (`SmtpClient` + `MimeMessage`) ile Mailtrap SMTP üzerinden yapılır; `brand.md` renk paletine uygun kurumsal HTML şablonları kullanılır.
* **Hata Dayanıklılığı:** SMTP bağlantı veya kimlik doğrulama hatasında uygulama çökmez; hata loglanır ve kullanıcıya gizli bilgi içermeyen anlaşılır bir bildirim gösterilir.
* **Kayıtta Hoş Geldin Maili:** Web veya API üzerinden yeni kayıt olan her kullanıcıya adı, rolü ve giriş bağlantısını içeren hoş geldin e-postası gönderilir (mail gönderilemese bile kayıt başarılı sayılır).
* **Admin Mail Testi (`/Admin/MailTest`):** Yalnızca `Admin` rolünün erişebildiği test ekranından herhangi bir adrese test e-postası gönderilerek SMTP bağlantısı doğrulanabilir.

#### User Secrets ile Mailtrap Yapılandırması (Gizli Bilgiler Repoya Konulmaz)
`appsettings.json` içinde `MailSettings:Username` ve `MailSettings:Password` alanları boş bırakılır. Yerel geliştirme ortamında gerçek Mailtrap bilgilerinizi şu komutlarla kaydedin:

```bash
dotnet user-secrets init --project src/Alumni.API/Alumni.API.csproj
dotnet user-secrets set "MailSettings:Host" "sandbox.smtp.mailtrap.io" --project src/Alumni.API/Alumni.API.csproj
dotnet user-secrets set "MailSettings:Port" "2525" --project src/Alumni.API/Alumni.API.csproj
dotnet user-secrets set "MailSettings:Username" "<MAILTRAP_USERNAME>" --project src/Alumni.API/Alumni.API.csproj
dotnet user-secrets set "MailSettings:Password" "<MAILTRAP_PASSWORD>" --project src/Alumni.API/Alumni.API.csproj
```

### 2. Şifremi Unuttum Akışı (`IPasswordResetService` / `PasswordResetService`)
* **`/Account/ForgotPassword`:** Girilen e-posta kayıtlı olsun ya da olmasın kullanıcı varlığını sızdırmamak için her zaman *"Bu e-posta kayıtlıysa sıfırlama bağlantısı gönderildi"* mesajı gösterilir.
* **Güvenli Token:** Kriptografik olarak rastgele (`RandomNumberGenerator`) üretilir, veritabanında (`PasswordResetTokens`) yalnızca **SHA-256 hash** değeri saklanır, **1 saat** geçerlidir ve **tek kullanımlıktır**. Yeni talep geldiğinde eski kullanılmamış tokenlar otomatik geçersiz kılınır.
* **`/Account/ResetPassword?token=...`:** Geçerli bağlantıyla yeni şifre belirlenir (en az 8 karakter, 1 harf + 1 rakam), token kullanıldı olarak işaretlenir ve kullanıcıya *"Şifreniz değiştirildi"* bilgilendirme e-postası gönderilir.

### 3. Denetim Kaydı Servisi (`IAuditLogService` / `AuditLogService`)
* Başarılı/başarısız giriş, çıkış, kayıt, şifre sıfırlama talebi/tamamlama, şifre değişikliği, admin rol değişikliği, hesap aktif/pasif yapma ve admin test maili gönderimi olayları `AuditLogs` tablosuna kaydedilir (şifre, token veya gizli bilgi asla loglanmaz).
* Yöneticiler **`/Admin/AuditLogs`** sayfasından en yeni olaylar üstte olacak şekilde işlem türüne göre filtreleme ve sayfalama yapabilir.

---

## 🚀 Deploy (Render)

* **Canlı URL:** `https://<uygulama-adiniz>.onrender.com` *(Render deploy tamamlandıktan sonra güncellenir)*
* **Sağlık Kontrolü (Health Check):** `GET /api/health` — Giriş gerektirmez (`AllowAnonymous`), `AlumniDbContext` veritabanı bağlantısını doğrular ve sistem sağlıklıysa `200 OK` JSON yanıtı döner.

### Docker ile Yerel Çalıştırma
```bash
docker build -t alumni-platform .
docker run --rm -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e PORT=8080 \
  -e ConnectionStrings__DefaultConnection="Data Source=/app/data/alumni.db" \
  -e MailSettings__Host="sandbox.smtp.mailtrap.io" \
  -e MailSettings__Port="2525" \
  -e MailSettings__Username="<MAILTRAP_USERNAME>" \
  -e MailSettings__Password="<MAILTRAP_PASSWORD>" \
  -e AdminSeed__Email="<ADMIN_EMAIL>" \
  -e AdminSeed__Password="<ADMIN_PASSWORD>" \
  alumni-platform
```

### Gerekli Ortam Değişkenleri (Render Environment Variables)
| Değişken Adı | Açıklama |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` olarak ayarlanır (`render.yaml` ile tanımlıdır) |
| `ConnectionStrings__DefaultConnection` | SQLite bağlantı dizesi (Production varsayılanı: `Data Source=/app/data/alumni.db`) |
| `MailSettings__Host` | SMTP sunucu adresi (`sandbox.smtp.mailtrap.io`) |
| `MailSettings__Port` | SMTP portu (`2525`) |
| `MailSettings__Username` | Mailtrap SMTP kullanıcı adı *(Render panelinden gizli olarak girilir)* |
| `MailSettings__Password` | Mailtrap SMTP şifresi *(Render panelinden gizli olarak girilir)* |
| `AdminSeed__Email` | İlk açılışta oluşturulacak Admin e-posta adresi *(Render panelinden girilir)* |
| `AdminSeed__Password` | İlk açılışta oluşturulacak Admin şifresi *(Render panelinden gizli olarak girilir)* |

> **SQLite ve Ücretsiz Plan Notu:** Render'ın ücretsiz (`free`) web service planında konteyner dosya sistemi kalıcı (persistent disk) değildir. Uygulama yeniden deploy edildiğinde veya uyku modundan yeniden başlatıldığında `/app/data/alumni.db` içindeki SQLite verileri sıfırlanabilir; ancak EF Core migration'ları ve `AdminSeed` / seed verileri her açılışta otomatik olarak yeniden uygulanır.
