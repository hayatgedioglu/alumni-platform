# Domain-Driven Design (DDD) Documentation - Alumni Platform

Bu doküman, sistemin **Kariyer ve İlan Yönetimi (Career & Job Management)** alt alanına ait veritabanı tablolarını, varlık ilişkilerini (Relations), doğrudan ve iç içe (Direct & Nested) rotalarını detaylandırmaktadır.

---

## 1. Bounded Context: Kariyer ve İş İlanı Yönetimi

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│                       CAREER & OPPORTUNITY CONTEXT                          │
│                                                                             │
│   ┌─────────────┐       1 : N       ┌─────────────────┐                     │
│   │   Company   │──────────────────>│   JobPosting    │                     │
│   └─────────────┘                   └────────┬────────┘                     │
│                                              │ 1 : N                        │
│                                              ▼                              │
│   ┌─────────────┐       1 : N       ┌─────────────────┐                     │
│   │    User     │──────────────────>│ JobApplication  │                     │
│   └─────────────┘                   └─────────────────┘                     │
└─────────────────────────────────────────────────────────────────────────────┘
```

---

## 2. Tablo Şemaları ve Varlıklar (Entities & Schemas)

### A. `JobPostings` Tablosu (İş İlanları)
Şirketlerin mezunlar ve öğrenciler için yayımladığı açık pozisyonları temsil eder.

| Kolon Adı | Veri Tipi | Kısıtlar (Constraints) | Açıklama |
|---|---|---|---|
| `Id` | `int` | Primary Key, Auto-Increment | Benzersiz ilan ID'si |
| `CompanyId` | `int` | Foreign Key (`Companies.Id`), Required | İlanı yayımlayan şirket (**Zorunlu / Required**) |
| `Title` | `nvarchar(120)` | Required, Max: 120 | Pozisyon / İlan başlığı (**Zorunlu / Required, Maks 120 Karakter**) |
| `Description`| `nvarchar(max)` | Nullable, Optional | İş ve rol tanımı (**Opsiyonel / Optional**) |
| `Requirements`| `nvarchar(max)` | Nullable | Aranan teknik nitelikler |
| `Location` | `nvarchar(150)` | Nullable, Optional | Şehir / Lokasyon / City (**Opsiyonel / Optional**) |
| `EmploymentType` | `nvarchar(50)` | Default: `'Tam Zamanlı'` | Tam Zamanlı, Yarı Zamanlı, Staj, Uzaktan |
| `SalaryRange`| `nvarchar(100)` | Nullable | Maaş aralığı |
| `IsActive` | `bit` | Default: `1` (True) | İlanın aktiflik durumu |
| `CreatedAt` | `datetime2` | Not Null, Default: UTC Now | İlanın yayımlanma tarihi |
| `ClosingDate`| `datetime2` | Nullable | Son başvuru tarihi |

### B. `JobApplications` Tablosu (Başvurular)
Kullanıcıların/mezunların bir iş ilanına yaptığı başvuruları temsil eder.

| Kolon Adı | Veri Tipi | Kısıtlar (Constraints) | Açıklama |
|---|---|---|---|
| `Id` | `int` | Primary Key, Auto-Increment | Benzersiz başvuru ID'si |
| `JobPostingId`| `int` | Foreign Key (`JobPostings.Id`), Cascade | Başvurulan iş ilanı |
| `UserId` | `int` | Foreign Key (`Users.Id`), Cascade | Başvuran kullanıcı |
| `ApplicantName`| `nvarchar(150)`| Nullable | Adayın ad soyad bilgisi |
| `ApplicantEmail`| `nvarchar(256)`| Nullable | Aday iletişim e-postası |
| `CoverLetter`| `nvarchar(max)` | Nullable | Aday ön yazısı / motivasyon mektubu |
| `ResumeUrl` | `nvarchar(500)` | Nullable | Özgeçmiş / CV / LinkedIn linki |
| `Status` | `nvarchar(50)` | Default: `'Beklemede'` | Beklemede, İncelendi, Mülakat, Kabul, Red |
| `AppliedAt` | `datetime2` | Not Null, Default: UTC Now | Başvuru zamanı |

---

## 3. Doğrulama ve Alan Kuralları (Validation & Domain Rules)

`JobPosting` ilan oluşturma (`POST /api/job-postings`) ve güncelleme (`PUT /api/job-postings/{id}`) işlemleri DataAnnotations ve Controller düzeyinde aşağıdaki kurallara göre doğrulanır; kural ihlallerinde **`400 Bad Request`** dönülür:

* **`title`**:
  * **Zorunlu (Required)**: Boş veya yalnızca boşluklardan oluşamaz (`[Required]`, `!string.IsNullOrWhiteSpace`).
  * **Maksimum Uzunluk**: En fazla **120 karakter** olabilir (`[StringLength(120)]`).
* **`company` (`CompanyId`)**:
  * **Zorunlu (Required)**: İlan bir şirkete bağlanmalıdır (`[Required]`, `[Range(1, int.MaxValue)]`). Veritabanında mevcut geçerli bir şirket olmalıdır; aksi takdirde `400 Bad Request` döner.
* **`city` / `Location`**:
  * **Opsiyonel (Optional)**: Belirtilmesi zorunlu değildir, boş bırakılabilir.
* **`description`**:
  * **Opsiyonel (Optional)**: Belirtilmesi zorunlu değildir, boş bırakılabilir.

---

## 4. Varlık İlişkileri (Relations & Integrity)

1. **Company ──< JobPosting (1:N):**
   * Bir şirketin birden fazla iş ilanı olabilir.
   * `OnDelete(DeleteBehavior.Restrict)`: İlanı olan bir şirket yanlışlıkla silinemez.
2. **JobPosting ──< JobApplication (1:N):**
   * Bir ilana birden fazla aday başvurabilir.
   * `OnDelete(DeleteBehavior.Cascade)`: Bir ilan silindiğinde ilişkili başvurular da temizlenir.
3. **User ──< JobApplication (1:N):**
   * Bir kullanıcı birden fazla farklı ilana başvuru yapabilir.

---

## 4. Doğrudan ve İç İçe Rota Mimarisi (Direct & Nested Routes)

### 🔹 Doğrudan Rotalar (Direct Routes)
Kaynaklara doğrudan erişim ve temel CRUD işlemleri sağlar:

* `GET /api/job-postings` → Tüm iş ilanlarını filtreleyerek getirir
* `GET /api/job-postings/{id}` → İlan detayını getirir
* `POST /api/job-postings` → Yeni ilan oluşturur
* `PUT /api/job-postings/{id}` → İlanı günceller
* `DELETE /api/job-postings/{id}` → İlanı siler
* `GET /api/applications` → Tüm başvuruları listeler
* `GET /api/applications/{id}` → Başvuru detayını döner
* `PATCH /api/applications/{id}/status` → Başvuru durumunu günceller (`Beklemede` -> `Kabul`)
* `DELETE /api/applications/{id}` → Başvuruyu geri çeker

### 🔹 İç İçe Rotalar (Nested Routes)
Üst-alt kaynak hiyerarşisini REST standartlarına uygun olarak modeller:

* **Şirkete göre ilanlar:**
  `GET /api/companies/{companyId}/job-postings`
* **İlana yapılan başvurular:**
  `GET /api/job-postings/{jobPostingId}/applications`
* **İlana yeni başvuru yapma:**
  `POST /api/job-postings/{jobPostingId}/applications`

---

## 5. Seed Data (Başlangıç Verileri)

* **Şirketler:** Aselsan, Baykar Teknoloji, Trendyol
* **İş İlanları:**
  1. *Kıdemli .NET Backend Mühendisi* (Aselsan)
  2. *Full Stack Web Geliştirici* (Trendyol)
  3. *Yazılım Stajyeri (2026 Yaz Dönemi)* (Baykar Teknoloji)

---

## 6. Arayüzler (UI Layer)

* **`/job-postings`** → İlan kartları, arama, filtreleme ve doğrudan başvuru arayüzü
* **`/job-postings/create`** → Şirket seçimiyle yeni iş ilanı oluşturma formu (120 karakter başlık, zorunlu şirket, opsiyonel açıklama ve şehir doğrulama kurallarıyla)
* **`/job-postings/{id}/apply`** → Aday başvuru formu
* **`/applications`** → Alınan tüm başvuruların durum kartlarıyla listelendiği panel
* **`/404`** → Tanımsız/geçersiz sayfa istekleri için sunulan generic hata arayüzü

---

## 7. Sistem Altyapısı ve Middleware Katmanları (Infrastructure & Guardians)

Platformun güvenilirliği, izlenebilirliği ve hata izolasyonu için üç aşamalı guardian mimarisi devrededir:

1. **5xx Exception Guardian (`ExceptionGuardianMiddleware`):**
   * Bounded context içinde fırlatılan beklenmedik sunucu hatalarını izole eder.
   * `logs/error.logs` dosyasına method, rota, exception tipi ve stack trace formatında yazar.
   * İstemciye `500 Internal Server Error` standart JSON nesnesi iletir.

2. **Terminal Request Logger (`LoggerMiddleware`):**
   * Rota performansı ve hata analizleri için `time | method | route | res type | duration` formatında terminal akışı sağlar.

3. **404 Route Guardian (`NotFoundGuardianMiddleware`):**
   * API istekleri için açıklayıcı `reason` içeren 404 JSON gövdesi döner.
   * Tarayıcı isteklerini otomatik olarak `/404` (`404.html`) hata sayfasına yönlendirir.

4. **Auth Guard (`AuthGuardMiddleware`):**
   * Web rotaları için oturum ve rol kontrolü yapar; korunan sayfalara giriş yapmadan gelenleri `/Account/Login?returnUrl=...` adresine, yetkisiz rolleri `/Account/AccessDenied` adresine yönlendirir.
   * `/api` ile başlayan isteklere müdahale etmez (API tarafı JWT Bearer ile `401`/`403` döner).

---

## 8. Roller ve Yetkiler (Roles & Authorization)

Platformda kimlik doğrulama ve yetkilendirme süreçleri **Role-Based Access Control (RBAC)** modeli üzerine kuruludur. Web arayüzü **Cookie Authentication**, REST API ise **JWT Bearer** ile korunur; `Authorization: Bearer` başlığı varsa JWT, yoksa Cookie şeması devreye girer (Policy Scheme).

### A. Rol Tanımları

| Rol | Enum Değeri | Tanım |
|---|---|---|
| **Ziyaretçi (Guest)** | *(Giriş yapmamış)* | Platforma henüz giriş yapmamış kullanıcıdır. Ana sayfa, açık iş/staj ilanları ve duyuruları salt-okunur görüntüleyebilir; kayıt olabilir veya giriş yapabilir. |
| **Alumni (Mezun)** | `UserRole.Alumni (1)` | Sisteme kayıt olan kullanıcıların varsayılan rolüdür. İş/staj ilanlarına başvurabilir, kendi başvurularını (`Başvurularım`) takip edebilir ve kendi profil/şifre bilgilerini yönetebilir. |
| **Academician (Akademisyen)** | `UserRole.Academician (2)` | Üniversite öğretim elemanlarını temsil eder. Duyuru oluşturabilir/düzenleyebilir/silebilir, yeni iş/staj ilanı ekleyebilir, mezun/kullanıcı listesini ve başvuruları görüntüleyebilir, kendi profilini yönetebilir. |
| **Admin (Yönetici)** | `UserRole.Admin (0)` | Platformun en üst yetkili rolüdür. Tüm modüller üzerinde tam CRUD yetkisine ve `/Admin` yönetim paneline erişime sahiptir; kullanıcı rollerini değiştirebilir ve hesapları aktif/pasif yapabilir. |

### B. Yetki Matrisi (Permission Matrix)

| Modül | Ziyaretçi | Alumni (Mezun) | Academician (Akademisyen) | Admin (Yönetici) |
|---|---|---|---|---|
| **Duyurular** | Görüntüleme | Görüntüleme | Görüntüleme, Oluşturma, Düzenleme, Silme | Görüntüleme, Oluşturma, Düzenleme, Silme |
| **İş İlanları** | Görüntüleme | Görüntüleme *(+ Başvuru)* | Görüntüleme, Oluşturma | Görüntüleme, Oluşturma, Düzenleme, Silme |
| **Başvurular** | Erişim Yok | Kendi Başvurularını Görüntüleme, Oluşturma | Tümünü Görüntüleme, Oluşturma | Tümünü Görüntüleme, Oluşturma, Düzenleme, Silme |
| **Kullanıcılar** | Erişim Yok | Sadece Kendi Profili (`/Account/Profile`) | Liste & Detay Görüntüleme + Kendi Profili | Tümünü Görüntüleme, Oluşturma, Düzenleme, Rol/Durum Yönetimi, Silme |
| **Admin Paneli (`/Admin`)** | Erişim Yok *(Login'e yönlenir)* | Erişim Yok *(AccessDenied)* | Erişim Yok *(AccessDenied)* | Tam Erişim (Özet Paneli, Rol Değiştirme, Aktif/Pasif) |

### C. İş ve Güvenlik Kuralları

1. **Varsayılan Kayıt Rolü (`Alumni`):** Hem web (`/Account/Register`) hem API (`POST /api/auth/register`) üzerinden kayıt olan tüm kullanıcılar sistem tarafından otomatik olarak **`Alumni`** rolü ile oluşturulur. İstemci tarafından `Role = Admin` veya başka bir rol gönderilse dahi yoksayılır.
2. **Admin Atama Yetkisi:** `Admin` rolü yalnızca ilk geliştirme seed mekanizması veya mevcut bir `Admin` tarafından `/Admin/Users` paneli üzerinden verilebilir.
3. **Pasif Kullanıcı Kısıtı (`IsActive = false`):** Pasif durumdaki kullanıcılar ne web arayüzünden ne de API üzerinden giriş yapabilir. Aktif bir oturumu varken pasife alınan kullanıcının oturumu bir sonraki istekte otomatik olarak sonlandırılır.
4. **Kendi Hesabını Koruma Kuralı:** Bir `Admin` kendi yönetici rolünü düşüremez ve kendi hesabını pasif duruma alamaz.
5. **Claim Tabanlı İşlem Sahipliği:** İş başvurusu ve profil işlemleri her zaman giriş yapmış kullanıcının kimlik bilgilerinden (`ClaimTypes.NameIdentifier`) alınır; form veya istemci gövdesinden kullanıcı ID'si kabul edilmez.
6. **CSRF ve Şifre Güvenliği:** Tüm web POST formları `[ValidateAntiForgeryToken]` ile korunur; şifreler en az 8 karakter, en az 1 harf ve 1 rakam kuralına tabidir ve veritabanında **BCrypt** ile hash'lenerek saklanır.

---

## 9. Güvenlik ve Denetim Varlıkları (Service Layer Entities)

### A. `PasswordResetTokens` Tablosu (Şifre Sıfırlama Tokenları)
Şifremi unuttum akışında üretilen tek kullanımlık, 1 saat geçerli sıfırlama taleplerini saklar.

| Kolon Adı | Veri Tipi | Kısıtlar (Constraints) | Açıklama |
|---|---|---|---|
| `Id` | `int` | Primary Key, Auto-Increment | Benzersiz token kayıt ID'si |
| `UserId` | `int` | Foreign Key (`Users.Id`), Cascade, Required | Sıfırlama talep eden kullanıcı |
| `TokenHash` | `nvarchar(128)` | Unique Index, Required | Rastgele token'ın SHA-256 hash değeri (ham token saklanmaz) |
| `ExpiresAt` | `datetime2` | Required | Token son geçerlilik zamanı (oluşturulduktan 1 saat sonra) |
| `UsedAt` | `datetime2` | Nullable | Kullanıldığı veya yeni taleple geçersiz kılındığı zaman |
| `CreatedAt` | `datetime2` | Required | Oluşturulma zamanı (UTC) |

### B. `AuditLogs` Tablosu (Denetim Kayıtları)
Giriş, başarısız giriş, çıkış, kayıt, şifre sıfırlama/değiştirme, rol/durum değişikliği ve test maili olaylarını izler. Şifre, token veya gizli bilgi kesinlikle kaydedilmez.

| Kolon Adı | Veri Tipi | Kısıtlar (Constraints) | Açıklama |
|---|---|---|---|
| `Id` | `int` | Primary Key, Auto-Increment | Benzersiz denetim kaydı ID'si |
| `UserId` | `int` | Nullable | İşlemi yapan kullanıcı ID'si (başarısız girişlerde boş olabilir) |
| `UserEmail` | `nvarchar(256)` | Nullable | İşlemle ilişkili e-posta adresi |
| `Action` | `nvarchar(100)` | Indexed, Required | Olay türü (`LoginSuccess`, `LoginFailed`, `Logout`, `Register`, `PasswordResetRequested`, `PasswordResetCompleted`, `PasswordChanged`, `RoleChanged`, `UserStatusChanged`, `AdminTestEmailSent`) |
| `Details` | `nvarchar(500)` | Nullable | Gizli bilgi içermeyen özet açıklama |
| `IpAddress` | `nvarchar(64)` | Nullable | İstemci IP adresi |
| `CreatedAt` | `datetime2` | Indexed, Required | Olay zamanı (UTC) |
