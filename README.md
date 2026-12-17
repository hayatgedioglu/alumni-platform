# Alumni Platform — University Communication and Alumni Tracking System

**.NET 8**, **ASP.NET Core MVC & Web API**, **EF Core (SQLite)** ve **Clean Architecture** prensipleriyle geliştirilmiş üniversite mezun takip, kariyer ve topluluk iletişim platformudur. Mezunlar, akademisyenler ve yöneticiler için rol bazlı web arayüzü, JWT destekli REST API, Mailtrap SMTP e-posta servisi ve denetim kaydı (audit log) altyapısını tek çatı altında sunar.

> **🌐 Canlı Demo:** [https://alumni-platform-pylv.onrender.com](https://alumni-platform-pylv.onrender.com)
>
> *Not: Ücretsiz Render sunucusu boştayken uyur; ilk açılış ~1 dakika sürebilir.*

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%26%20API-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core/)
[![EF Core](https://img.shields.io/badge/EF%20Core-8.0.8-512BD4)](https://learn.microsoft.com/ef/core/)
[![SQLite](https://img.shields.io/badge/SQLite-Database-003B57?logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![Docker](https://img.shields.io/badge/Docker-Multi--Stage-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)
[![Render](https://img.shields.io/badge/Render-Deployed-46E3B7?logo=render&logoColor=black)](https://alumni-platform-pylv.onrender.com)
[![Mailtrap](https://img.shields.io/badge/Mailtrap-SMTP-1A2E44)](https://mailtrap.io/)

### 🔗 Hızlı Canlı Bağlantılar
* **Canlı Uygulama:** [https://alumni-platform-pylv.onrender.com](https://alumni-platform-pylv.onrender.com)
* **Sağlık Kontrolü (Health Check):** [https://alumni-platform-pylv.onrender.com/api/health](https://alumni-platform-pylv.onrender.com/api/health)
* **Swagger API Dokümantasyonu:** [https://alumni-platform-pylv.onrender.com/swagger](https://alumni-platform-pylv.onrender.com/swagger)

---

## 📑 İçindekiler
- [✨ Özellikler](#-özellikler)
- [🏗️ Mimari](#️-mimari)
- [🏛️ MVC Mimarisi (Model - View - Controller)](#️-mvc-mimarisi-model---view---controller)
- [📂 Proje Dizin, Klasör ve Dosya Yapısı](#-proje-dizin-klasör-ve-dosya-yapısı)
- [🛠️ Yerelde Çalıştırma](#️-yerelde-çalıştırma)
- [🚦 Rotalar ve Uç Noktalar](#-rotalar-ve-uç-noktalar)
- [🛡️ Middleware & Koruma Mimarisi](#️-middleware--koruma-mimarisi)
- [📘 Swagger Dokümantasyonu](#-swagger-dokümantasyonu)
- [🎨 Tasarım](#-tasarım)
- [🔐 Kimlik Doğrulama ve Roller](#-kimlik-doğrulama-ve-roller)
- [📧 Servis Katmanı](#-servis-katmanı)
- [🚀 Deploy (Render)](#-deploy-render)

---

## ✨ Özellikler

* **Kayıt, Giriş, Çıkış & Profil Yönetimi:** Cookie tabanlı web oturum yönetimi (`Beni hatırla` destekli), BCrypt şifre hashleme, tüm POST formlarında `[ValidateAntiForgeryToken]` CSRF koruması, `/Account/Profile` üzerinden ad/soyad güncelleme ve mevcut şifre doğrulamalı şifre değiştirme.
* **Rol Bazlı Yetkilendirme (RBAC):** **Ziyaretçi**, **Alumni (Mezun)**, **Academician (Akademisyen)** ve **Admin (Yönetici)** rolleri; `AuthGuardMiddleware` + controller düzeyinde `[Authorize(Roles = "...")]` koruması, role göre dinamik üst menü (navbar) ve `/Account/AccessDenied` sayfası.
* **Admin Paneli (`/Admin`):** Toplam ve rol bazlı kullanıcı, ilan, başvuru ve duyuru özet kartları; `/Admin/Users` üzerinde arama/rol/durum filtreleme, rol değiştirme ve aktif/pasif yönetimi (Admin kendi rolünü düşüremez ve kendini pasif yapamaz).
* **Kayıtta Hoş Geldin Maili & Mailtrap SMTP:** `MailKit` tabanlı `IEmailService` / `SmtpEmailService` ile yeni kayıt olan kullanıcılara marka kimliğine uygun HTML hoş geldin e-postası gönderimi.
* **Şifremi Unuttum Akışı:** `/Account/ForgotPassword` ve `/Account/ResetPassword` sayfaları; kullanıcı varlığını sızdırmayan sabit yanıt, kriptografik rastgele token, veritabanında yalnızca SHA-256 hash saklama, 1 saat geçerlilik, tek kullanımlık doğrulama ve şifre değişim bildirim maili.
* **Admin Test Maili (`/Admin/MailTest`):** Yöneticilerin SMTP yapılandırmasını canlı test etmesi için tek tıkla test e-postası gönderim ve sonuç izleme ekranı.
* **Denetim Kayıtları (Audit Logs — `/Admin/AuditLogs`):** Başarılı/başarısız giriş, çıkış, kayıt, şifre sıfırlama/değiştirme, rol/durum değişikliği ve test maili olaylarının IP ve zaman damgasıyla (şifre/token olmadan) kaydedilmesi, işlem türüne göre filtreleme ve sayfalama.
* **İş İlanları, Başvurular ve Duyurular:** Doğrudan ve iç içe (nested) rotalar, `JobPosting` doğrulama kuralları, giriş yapmış kullanıcı (claims) üzerinden başvuru oluşturma, Alumni için kişisel **Başvurularım** ekranı ve duyuru CRUD yönetimi.
* **REST API, Swagger & Sağlık Kontrolü:** JWT Bearer destekli REST API uç noktaları (`/api/auth`, `/api/alumni`, `/api/academician`, `/api/department`, `/api/job-postings`, `/api/applications`, `/api/announcements`, `/api/users`), interaktif `/swagger` arayüzü ve EF Core veritabanı bağlantısını doğrulayan `/api/health` uç noktası.
* **Ortak Tasarım Sistemi & Guardian Middleware'ler:** `brand.md`, `DESIGN.md` ve `wwwroot/css/site.css` ile WCAG AA uyumlu arayüz; `ExceptionGuardianMiddleware` (`logs/error.logs`), `LoggerMiddleware` ve `NotFoundGuardianMiddleware` (`404.html`).

---

## 🏗️ Mimari

Proje, sorumlulukların ayrılması ilkesine uygun olarak **Clean Architecture** yaklaşımıyla 4 ana katmandan oluşur:

| Katman | Proje | Görevi |
|---|---|---|
| **Domain** | `src/Alumni.Domain` | Temel varlıklar (`User`, `AlumniProfile`, `Academician`, `Department`, `Company`, `EmploymentHistory`, `JobPosting`, `JobApplication`, `Announcement`, `PasswordResetToken`, `AuditLog`), enum'lar (`UserRole`) ve repository arayüzleri (`IUserRepository`, `IRepository<T>` vb.). |
| **DataAccess** | `src/Alumni.DataAccess` | EF Core SQLite `AlumniDbContext`, fluent varlık yapılandırmaları, seed verileri, veritabanı migration'ları ve repository implementasyonları. |
| **Business** | `src/Alumni.Business` | İş mantığı servisleri ve arayüzleri (`AuthService`, `AlumniService`, `AcademicianService`, `IEmailService`/`SmtpEmailService`, `IPasswordResetService`/`PasswordResetService`, `IAuditLogService`/`AuditLogService`, in-memory store'lar), `MailSettings` ve doğrulamalı DTO'lar. |
| **Presentation / API** | `src/Alumni.API` | Tek çalışan web uygulaması (`net8.0`): Razor MVC görünümleri ve controller'ları, REST API controller'ları, özel middleware'ler (`ExceptionGuardian`, `Logger`, `NotFoundGuardian`, `AuthGuard`), Swagger, Health Checks, `Program.cs` DI yapılandırması ve `wwwroot` statik varlıkları. |

---

## 🏛️ MVC Mimarisi (Model - View - Controller)

Uygulama, katmanlı Clean Architecture üzerinde klasik **MVC** desenini hem sunucu taraflı Razor sayfaları hem de REST API için uygular:

```text
       ┌────────────────────────────────────────────────────────────┐
       │                          BROWSER                           │
       └──────────────────────┬──────────────▲──────────────────────┘
                              │ HTTP Request │ HTML / JSON Response
                              ▼              │
       ┌────────────────────────────────────────────────────────────┐
       │                        CONTROLLER                          │
       │  • HomeController (/, /404)          -> Portal Ana Sayfa   │
       │  • AccountController (/Account/*)    -> Auth & Profil MVC  │
       │  • AdminController (/Admin/*)        -> Yönetim Paneli MVC │
       │  • JobPostingsViewController         -> İş İlanları MVC    │
       │  • ApplicationsViewController        -> Başvurularım MVC   │
       │  • AnnouncementsViewController       -> Duyurular MVC      │
       │  • UserController (/users)           -> Kullanıcılar MVC   │
       │  • REST API Controllers (/api/*)     -> JSON Web API       │
       └────────────────┬───────────────────────────▲───────────────┘
                        │ Servis / Repository       │ Model / ViewModel
                        ▼                           │
       ┌───────────────────────────┐  ┌─────────────┴───────────────┐
       │       MODEL & SERVICES    │  │             VIEW            │
       │  • Domain Entities        │  │  • Shared/_Layout.cshtml    │
       │  • EF Core (SQLite)       │──┼─>• Account/* & Admin/*      │
       │  • Business Services/DTOs │  │  • JobPostings & Apps       │
       │  • InMemory Stores        │  │  • Users & Announcements    │
       └───────────────────────────┘  └─────────────────────────────┘
```

---

## 📂 Proje Dizin, Klasör ve Dosya Yapısı

```text
alumni-platform/
│
├── Alumni.sln                             # .NET 8 Solution Dosyası
├── Dockerfile                             # Çok aşamalı .NET 8 SDK -> ASP.NET Runtime Docker imajı
├── .dockerignore                          # Docker build istisna tanımları
├── render.yaml                            # Render Blueprint (Docker, Free Plan, /api/health)
├── README.md                              # Proje dokümantasyonu ve kurulum rehberi
├── ddd.md                                 # Domain-Driven Design, roller ve varlık şemaları
├── brand.md                               # Marka kimliği, renk paleti ve tipografi rehberi
├── DESIGN.md                              # Tasarım sistemi, token'lar ve bileşen kuralları
├── .gitignore                             # Git istisna tanımları
│
└── src/
    ├── Alumni.Domain/                     # [DOMAIN] Varlıklar, Enum'lar ve Arayüzler
    │   ├── Entities/                      # User, JobPosting, JobApplication, PasswordResetToken, AuditLog vb.
    │   ├── Enums/                         # UserRole (Admin, Alumni, Academician)
    │   └── Interfaces/                    # IRepository, IUserRepository, IAlumniRepository vb.
    │
    ├── Alumni.Business/                   # [BUSINESS] Servisler, Options ve DTO'lar
    │   ├── Options/                       # MailSettings
    │   ├── DTOs/                          # Auth, User, Announcement, JobPosting, JobApplication, Alumni, Academician
    │   └── Services/                      # AuthService, IEmailService/SmtpEmailService,
    │                                      # IPasswordResetService/PasswordResetService,
    │                                      # IAuditLogService/AuditLogService, AlumniService, AcademicianService
    │
    ├── Alumni.DataAccess/                 # [DATA ACCESS] EF Core SQLite & Repository'ler
    │   ├── Context/                       # AlumniDbContext
    │   ├── Migrations/                    # EF Core SQLite migration dosyaları
    │   └── Repositories/                  # Repository, UserRepository, AlumniRepository vb.
    │
    └── Alumni.API/                        # [SUNUM & API] MVC Controller'lar, API, Middleware & View'lar
        ├── Program.cs                     # DI, Policy Scheme Auth, HealthChecks, ForwardedHeaders, Migration & Seed
        ├── appsettings.json               # Temel ayarlar (gizli değerler boş yer tutucu)
        ├── Models/                        # AccountViewModels, AdminViewModels
        ├── Middlewares/                   # ExceptionGuardianMiddleware, LoggerMiddleware,
        │                                  # NotFoundGuardianMiddleware, AuthGuardMiddleware
        ├── Controllers/                   # Home, Account, Admin, JobPostings(View), Applications(View),
        │                                  # Announcements(View), User, ApiUser, Auth, Alumni, Academician, Department, Auto
        ├── Views/                         # Shared/_Layout, Home, Account, Admin, JobPostings, Applications, Users, Announcements
        └── wwwroot/                       # css/site.css, 404.html, index.html, users.html, job-postings.html, announcements.html
```

---

## 🛠️ Yerelde Çalıştırma

### Ön Gereksinimler
* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* *(İsteğe bağlı)* EF Core CLI aracı: `dotnet tool install --global dotnet-ef`

### Kurulum Adımları

1. **Depoyu klonlayın ve bağımlılıkları yükleyin:**
```bash
git clone https://github.com/hayatgedioglu/alumni-platform.git
cd alumni-platform
dotnet restore Alumni.sln
```

2. **Gizli ayarları `dotnet user-secrets` ile tanımlayın** *(değerler asla `appsettings.json`'a yazılmaz)*:
```bash
dotnet user-secrets init --project src/Alumni.API/Alumni.API.csproj

# Mailtrap SMTP bilgileri
dotnet user-secrets set "MailSettings:Host" "sandbox.smtp.mailtrap.io" --project src/Alumni.API/Alumni.API.csproj
dotnet user-secrets set "MailSettings:Port" "2525" --project src/Alumni.API/Alumni.API.csproj
dotnet user-secrets set "MailSettings:Username" "<MAILTRAP_USERNAME>" --project src/Alumni.API/Alumni.API.csproj
dotnet user-secrets set "MailSettings:Password" "<MAILTRAP_PASSWORD>" --project src/Alumni.API/Alumni.API.csproj

# İlk açılışta oluşturulacak başlangıç Admin hesabı
dotnet user-secrets set "AdminSeed:Email" "<ADMIN_EMAIL>" --project src/Alumni.API/Alumni.API.csproj
dotnet user-secrets set "AdminSeed:Password" "<ADMIN_PASSWORD>" --project src/Alumni.API/Alumni.API.csproj
```

3. **Veritabanı migration'larını uygulayın** *(uygulama açılışında da otomatik uygulanır)*:
```bash
dotnet ef database update --project src/Alumni.DataAccess --startup-project src/Alumni.API
```

4. **Uygulamayı başlatın:**
```bash
dotnet run --project src/Alumni.API --launch-profile http
```

Uygulama yerelde **`http://localhost:5185`** adresinde çalışır:
* Ana Sayfa: `http://localhost:5185`
* Sağlık Kontrolü: `http://localhost:5185/api/health`
* Swagger UI: `http://localhost:5185/swagger`

---

## 🚦 Rotalar ve Uç Noktalar

### A. Kimlik Doğrulama, Profil ve Admin Rotaları
| Controller | Method | Rota | Erişim |
|---|---|---|---|
| **AccountController** | `GET/POST` | `/Account/Register` | Herkes (varsayılan rol: `Alumni`) |
| **AccountController** | `GET/POST` | `/Account/Login` | Herkes |
| **AccountController** | `POST` | `/Account/Logout` | Giriş yapmış kullanıcılar |
| **AccountController** | `GET/POST` | `/Account/ForgotPassword` | Herkes |
| **AccountController** | `GET/POST` | `/Account/ResetPassword` | Geçerli tek kullanımlık token ile |
| **AccountController** | `GET/POST` | `/Account/Profile` & `/Account/ChangePassword` | Giriş yapmış kullanıcılar |
| **AdminController** | `GET` | `/Admin` | Yalnızca `Admin` |
| **AdminController** | `GET/POST` | `/Admin/Users`, `/Admin/Users/{id}/role`, `/Admin/Users/{id}/toggle-active` | Yalnızca `Admin` |
| **AdminController** | `GET/POST` | `/Admin/MailTest` | Yalnızca `Admin` |
| **AdminController** | `GET` | `/Admin/AuditLogs` | Yalnızca `Admin` |

### B. Modül ve REST API Rotaları
| Kategori | Örnek Uç Noktalar |
|---|---|
| **İş İlanları & Başvurular** | `/job-postings`, `/job-postings/create`, `/job-postings/{id}/apply`, `/applications`, `/api/job-postings`, `/api/companies/{companyId}/job-postings`, `/api/job-postings/{id}/applications`, `/api/applications` |
| **Duyurular** | `/announcements`, `/announcements/create`, `/announcements/details/{id}`, `/announcements/edit/{id}`, `/api/announcements` |
| **Kullanıcılar & Profiller** | `/users`, `/api/users`, `/api/auth/register`, `/api/auth/login`, `/api/alumni`, `/api/academician`, `/api/department` |
| **Sağlık & Temel Rotalar** | `GET /api/health`, `GET /hello`, `GET /hello/{name}`, `GET /sum/{number1}/{number2}` |

---

## 🛡️ Middleware & Koruma Mimarisi

Sistem mimarisi, gelen HTTP isteklerini güvenlik, izlenebilirlik ve hata toleransı sağlamak adına sıralı özel middleware katmanlarıyla yönetir:

```text
HTTP Request
    │
    ▼
┌────────────────────────────────────┐
│ 0. ForwardedHeadersMiddleware      │ -> Reverse proxy (Render) HTTPS/Host başlıklarını işler
└─────────────────┬──────────────────┘
                  ▼
┌────────────────────────────────────┐
│ 1. ExceptionGuardianMiddleware     │ -> 5xx hataları yakalar, logs/error.logs'a yazar, JSON 500 döner
└─────────────────┬──────────────────┘
                  ▼
┌────────────────────────────────────┐
│ 2. LoggerMiddleware                │ -> Terminale "time | method | route | status | duration" yazar
└─────────────────┬──────────────────┘
                  ▼
┌────────────────────────────────────┐
│ 3. NotFoundGuardianMiddleware      │ -> 404 durumunda API için JSON 'reason', tarayıcı için 404.html sunar
└─────────────────┬──────────────────┘
                  ▼
┌────────────────────────────────────┐
│ 4. Authentication & Authorization  │ -> Policy Scheme (Bearer JWT veya Cookie) + Yetki kontrolü
└─────────────────┬──────────────────┘
                  ▼
┌────────────────────────────────────┐
│ 5. AuthGuardMiddleware             │ -> Korunan web yollarını Login / AccessDenied'a yönlendirir
└─────────────────┬──────────────────┘
                  ▼
┌────────────────────────────────────┐
│ 6. HealthChecks & Controllers      │ -> /api/health, MVC View'ları ve REST API uç noktaları
└────────────────────────────────────┘
```

### 1. 5xx Guardian (`ExceptionGuardianMiddleware`)
* Uygulama genelinde yakalanmamış istisnaları ele alır, istemciye tutarlı `500 Internal Server Error` JSON yanıtı döner ve detayları `logs/error.logs` dosyasına kaydeder (`logs/` klasörü `.gitignore` ile hariç tutulur).

### 2. Formatlı İstek Loglayıcı (`LoggerMiddleware`)
* Gelen her HTTP isteğini `time | method | route | res type (status code) | duration` formatında konsola yazar (ör. `10:20:30 POST /api/users 201 18ms`).

### 3. 404 Guardian (`NotFoundGuardianMiddleware`) & Generic 404 Sayfası
* API isteklerinde açıklayıcı `reason` içeren 404 JSON yanıtı, tarayıcı isteklerinde ise ortak tasarım sistemini kullanan `/404` (`wwwroot/404.html`) sayfasını sunar.

---

## 📘 Swagger Dokümantasyonu

* **Canlı Swagger UI:** [https://alumni-platform-pylv.onrender.com/swagger](https://alumni-platform-pylv.onrender.com/swagger)
* **Yerel Swagger UI:** `http://localhost:5185/swagger`
* Tüm REST API rotaları (`/api/auth`, `/api/users`, `/api/job-postings`, `/api/applications`, `/api/announcements`, `/api/alumni`, `/api/academician`, `/api/department`) JWT Bearer desteğiyle belgelenmiştir.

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

* **Canlı URL:** [https://alumni-platform-pylv.onrender.com](https://alumni-platform-pylv.onrender.com)
* **Sağlık Kontrolü (Health Check):** [https://alumni-platform-pylv.onrender.com/api/health](https://alumni-platform-pylv.onrender.com/api/health) — Giriş gerektirmez (`AllowAnonymous`), `AlumniDbContext` veritabanı bağlantısını doğrular ve sistem sağlıklıysa `200 OK` JSON yanıtı döner.
* **Swagger UI:** [https://alumni-platform-pylv.onrender.com/swagger](https://alumni-platform-pylv.onrender.com/swagger)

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

> **SQLite ve Ücretsiz Plan Notu:** Render'ın ücretsiz (`free`) web service planında sunucu boştayken uyur (ilk açılış ~1 dakika sürebilir) ve konteyner dosya sistemi kalıcı (persistent disk) değildir. Uygulama yeniden deploy edildiğinde veya yeniden başlatıldığında `/app/data/alumni.db` içindeki SQLite verileri sıfırlanabilir; ancak EF Core migration'ları ve `AdminSeed` / seed verileri her açılışta otomatik olarak yeniden uygulanır.
