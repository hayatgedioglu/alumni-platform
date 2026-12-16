# Tasarım Sistemi (Design System) — Alumni

Bu doküman, `brand.md` marka kimliğini somutlaştıran CSS tasarım token'larını, yeniden kullanılabilir UI bileşenlerini, erişilebilirlik standartlarını, responsive kuralları ve sayfa düzenlerini belgeler. Tüm kurallar tek kaynak olarak [`src/Alumni.API/wwwroot/css/site.css`](src/Alumni.API/wwwroot/css/site.css) dosyasında uygulanır.

---

## 1. Tasarım Token'ları (`:root` CSS Değişkenleri)

### Renk Token'ları
| CSS Değişkeni | Değer | Açıklama |
|---|---|---|
| `--color-primary` | `#14284B` | Ana marka rengi (Akademik Lacivert) |
| `--color-primary-hover` | `#0D1C36` | Ana renk hover/active tonu |
| `--color-primary-soft` | `#EBF0F8` | Açık lacivert vurgu yüzeyi |
| `--color-secondary` | `#2B5B84` | İkincil marka rengi (Çelik Mavi) |
| `--color-secondary-hover` | `#214768` | İkincil renk hover tonu |
| `--color-accent` | `#B45309` | Açık zeminler için erişilebilir vurgu rengi |
| `--color-accent-bright` | `#F59E0B` | Koyu zeminler (navbar/hero) için altın vurgu |
| `--color-accent-soft` | `#FEF3C7` | Vurgu yumuşak arka planı |
| `--color-bg` | `#F8FAFC` | Genel sayfa arka planı |
| `--color-surface` | `#FFFFFF` | Kart, tablo ve form yüzeyi |
| `--color-surface-subtle` | `#F1F5F9` | İkincil yüzey, tablo başlığı, içerik kutusu |
| `--color-border` | `#E2E8F0` | Standart kenarlık |
| `--color-border-strong` | `#CBD5E1` | Vurgulu/hover kenarlık |
| `--color-text` | `#0F172A` | Birincil metin |
| `--color-text-muted` | `#475569` | İkincil metin |
| `--color-text-subtle` | `#64748B` | Yardımcı metin ve tarihler |
| `--color-success` / `--color-success-bg` / `--color-success-border` | `#15803D` / `#DCFCE7` / `#86EFAC` | Başarı durumları |
| `--color-warning` / `--color-warning-bg` / `--color-warning-border` | `#92400E` / `#FEF3C7` / `#FCD34D` | Uyarı / bekleme durumları |
| `--color-danger` / `--color-danger-bg` / `--color-danger-border` | `#B91C1C` / `#FEE2E2` / `#FCA5A5` | Hata / silme durumları |
| `--color-info` / `--color-info-bg` / `--color-info-border` | `#0369A1` / `#E0F2FE` / `#7DD3FC` | Bilgi / kategori rozetleri |

### Tipografi Token'ları
| CSS Değişkeni | Değer |
|---|---|
| `--font-heading` | `'Plus Jakarta Sans', system-ui, -apple-system, sans-serif` |
| `--font-body` | `'Inter', system-ui, -apple-system, sans-serif` |
| `--font-mono` | `'JetBrains Mono', ui-monospace, SFMono-Regular, Menlo, monospace` |
| `--text-xs` .. `--text-display` | `0.75rem`, `0.8125rem`, `0.9375rem`, `1.125rem`, `1.375rem`, `1.75rem`, `2.25rem` |

### Boşluk Ölçeği (4px / 8px Tabanlı)
| CSS Değişkeni | Değer | Kullanım |
|---|---|---|
| `--space-1` | `0.25rem` (4px) | İkon-metin dar aralığı, ince boşluklar |
| `--space-2` | `0.5rem` (8px) | Buton grupları, etiket-input aralığı |
| `--space-3` | `0.75rem` (12px) | Liste içi öğe aralığı |
| `--space-4` | `1rem` (16px) | Standart form grup ve sütun aralığı |
| `--space-5` | `1.25rem` (20px) | Kart içi orta dolgu |
| `--space-6` | `1.5rem` (24px) | Kart gövdesi iç dolgusu, bölüm arası boşluk |
| `--space-8` | `2rem` (32px) | Sayfa üst/alt boşlukları, büyük bloklar |
| `--space-12` | `3rem` (48px) | Hero iç dolgusu ve boş durum dikey boşluğu |

### Köşe Yuvarlaklıkları (Border Radius)
| CSS Değişkeni | Değer | Kullanım |
|---|---|---|
| `--radius-sm` | `0.375rem` (6px) | Küçük rozetler, kod etiketleri |
| `--radius-md` | `0.5rem` (8px) | Butonlar, input/select alanları |
| `--radius-lg` | `0.75rem` (12px) | Kartlar, uyarılar, tablolar |
| `--radius-xl` | `1rem` (16px) | Hero banner, öne çıkan paneller |
| `--radius-pill` | `9999px` | Kapsül rozetler ve etiketler |

### Gölgeler (Elevation)
| CSS Değişkeni | Değer | Kullanım |
|---|---|---|
| `--shadow-xs` | `0 1px 2px rgba(15, 23, 42, 0.05)` | Form alanları, hafif kartlar |
| `--shadow-sm` | `0 2px 6px rgba(15, 23, 42, 0.06)` | Standart `.al-card` bileşeni |
| `--shadow-md` | `0 8px 20px rgba(15, 23, 42, 0.08)` | Hover durumundaki etkileşimli kartlar |
| `--shadow-lg` | `0 16px 36px rgba(20, 40, 75, 0.14)` | Hero banner ve 404 odak kartı |
| `--focus-ring` | `0 0 0 3px rgba(43, 91, 132, 0.35)` | Klavye odak halkası |

### Kırılma Noktaları (Breakpoints — Bootstrap 5 Uyumlu)
| Token / Seviye | Genişlik | Kullanım |
|---|---|---|
| `--bp-sm` | `576px` | Yatay telefon, yan yana butonlar |
| `--bp-md` | `768px` | Tablet, 2 sütunlu istatistik ve kart ızgaraları |
| `--bp-lg` | `992px` | Masaüstü navbar açılımı, 2 kolonlu form+liste düzeni |
| `--bp-xl` | `1200px` | Geniş ekran maksimum konteyner (1140–1320px) |

---

## 2. Bileşenler ve Kullanım Kuralları

1. **Navbar (`.site-navbar`):** Sabit üst çubuk (`sticky-top`), `#14284B` zeminli, solda metin tabanlı marka logosu (`.brand-mark`), ortada/solda 5 ana modül bağlantısı, sağda Swagger API kısayolu. Aktif sayfa `.active` sınıfıyla belirginleştirilir.
2. **Footer (`.site-footer`):** Beyaz yüzey, üstte `1px solid var(--color-border)` ayrıcı; solda marka ve telif bilgisi, sağda hızlı bağlantılar ve platform etiketi.
3. **Sayfa Başlığı (`.page-header`):** İç sayfalarda başlık, tek satırlık açıklama ve sağda birincil/geri dönüş aksiyon butonlarını tutarlı hizalar.
4. **Butonlar:**
   - **Primary (`.btn-al-primary`):** Sayfadaki tek birincil eylem (Kaydet, Yayınla, Başvur).
   - **Secondary (`.btn-al-secondary`):** Geri dön, İptal, İncele gibi destekleyici eylemler.
   - **Danger (`.btn-al-danger`):** Kalıcı silme işlemleri (her zaman onay iletişim kutusu ile birlikte).
   - **Ghost (`.btn-al-ghost`):** Tablo içi hafif ikon aksiyonları ve düşük vurgulu bağlantılar.
   - **Accent (`.btn-al-accent`):** Koyu lacivert hero yüzeyinde öne çıkan CTA butonu.
5. **Kartlar (`.al-card`):** Beyaz zemin, `1px solid var(--color-border)`, `--radius-lg` köşe yuvarlaklığı, `.al-card-header` ve `.al-card-body` alt yapıları. Etkileşimli ilan/duyuru kartları `.al-card-hover` ile hafif yükselme efektine sahiptir.
6. **Formlar (`.al-form-label`, `.form-control`, `.form-select`, `.al-field-hint`, `.al-field-error`):** Her girdi alanı üstünde açık bir `<label for="...">` taşır; zorunlu alanlar `<span class="required-mark">*</span>` ile işaretlenir. Hata ve kısıt bilgileri alan altında net metinle gösterilir.
7. **Tablolar (`.al-table-wrap` + `.al-table`):** Yatay kaydırma destekli sarmalayıcı, yumuşak gri başlık satırı, dikeyde ortalanmış hücreler, hover satır vurgusu ve sağa yaslı aksiyon sütunu.
8. **Rozetler (`.al-badge`):** `.al-badge-primary`, `.al-badge-neutral`, `.al-badge-success`, `.al-badge-warning`, `.al-badge-danger`, `.al-badge-info` varyantlarıyla yüksek kontrastlı durum ve kategori gösterimi.
9. **Uyarılar (`.al-alert`):** `.al-alert-success`, `.al-alert-danger`, `.al-alert-info`, `.al-alert-warning` — sol kenar vurgulu, ikonlu ve kapatılabilir (`btn-close`) bildirim kutuları.
10. **Boş Durum (`.empty-state`):** Liste boş olduğunda ortalanmış ikon rozeti, açıklayıcı başlık, kısa açıklama ve yönlendirici aksiyon butonu gösterir.

---

## 3. Erişilebilirlik Standartları (WCAG AA)

- **Kontrast Oranı:** Tüm normal metinlerde en az **4.5:1**, büyük başlık ve ikonlarda en az **3:1** kontrast garanti edilir (`#0F172A` / `#475569` / `#64748B` açık zeminde; `#FFFFFF` koyu lacivert zeminde).
- **Görünür Odak (Focus):** Tüm bağlantı, buton, input ve select elemanlarında `:focus-visible` için yüksek görünürlüklü `2px` çerçeve ve `--focus-ring` gölgesi tanımlıdır; `outline: none` tek başına kullanılmaz.
- **Klavye ile Gezinme:** `_Layout.cshtml` ve statik sayfalarda sayfa başına **"İçeriğe atla" (`.skip-link`)** bağlantısı eklenir; tüm menüler ve formlar `Tab` sırasıyla gezilebilir.
- **Form Etiketleri:** Her `<input>`, `<select>` ve `<textarea>` öğesi `id` üzerinden ilgili `<label for="...">` öğesine bağlıdır.
- **İkon ve İkon Butonlar:** Süsleme amaçlı Bootstrap Icons öğelerine `aria-hidden="true"`, yalnızca ikondan oluşan tablo aksiyon butonlarına anlamlı `aria-label` (ör. `aria-label="Kullanıcı detayını görüntüle"`) verilir.

---

## 4. Responsive Kurallar

- **Mobil Navigasyon (`< 992px`):** Üst menü Bootstrap Collapse (`.navbar-toggler` + `data-bs-toggle="collapse"`) ile açılır menüye dönüşür; dokunma hedefleri en az `40–44px` yüksekliğindedir.
- **Tablolar:** Tüm veri tabloları `.al-table-wrap` (`overflow-x: auto; -webkit-overflow-scrolling: touch;`) içine alınarak dar ekranlarda sayfa taşması önlenir.
- **Grid ve Sayfa Başlıkları:** `.page-header` ve buton grupları `flex-wrap` ile mobilde alt alta düzenli sıralanır; istatistik kartları mobilde 2 sütun, masaüstünde 4 sütun olarak konumlanır.

---

## 5. Sayfa Sayfa Tasarım Notları

### Razor MVC Sayfaları
- **`Views/Shared/_Layout.cshtml`:** Tüm Razor sayfalarının ortak iskeleti; `site.css`, Google Fonts ve Bootstrap Icons bağlantılarını, erişilebilir skip-link'i, tek tip lacivert navbar'ı, merkezi `TempData` uyarılarını ve kurumsal footer'ı barındırır.
- **`Views/Home/Index.cshtml`:** Üstte lacivert-çelik mavi geçişli hero alanı ve aksiyon butonları, ortada 4 sütunlu canlı istatistik kartları, altta son iş ilanları (7 kolon) ve güncel duyurular (5 kolon) vitrini yer alır.
- **`Views/Users/Index.cshtml`:** Masaüstünde solda 4 kolonluk "Hızlı Kullanıcı Ekle" kartı, sağda 8 kolonluk yatay kaydırılabilir kullanıcı tablosu ve her satırda ikonlu detay/düzenle/sil aksiyonları bulunur.
- **`Views/Users/Create.cshtml`:** Üstte geri dönüş bağlantılı sayfa başlığı ve ortalanmış 6 kolonluk tek sütun kullanıcı kayıt form kartından oluşur.
- **`Views/Users/Details.cshtml`:** Ortalanmış profil kartı içinde kullanıcı rol ve durum rozetleri, 2 sütunlu bilgi ızgarası ve alt kısımda listeye dönüş, düzenle, sil aksiyon çubuğu yer alır.
- **`Views/Users/Edit.cshtml`:** Mevcut kullanıcı bilgilerini önceden doldurulmuş şekilde sunan ortalanmış düzenleme kartı, aktif/pasif onay kutusu ve kaydet/iptal butonlarını içerir.
- **`Views/Announcements/Index.cshtml`:** Solda hızlı duyuru oluşturma formu (4 kolon), sağda kategori rozetli ve eylem butonlu aktif duyurular tablosu (8 kolon) düzenini kullanır.
- **`Views/Announcements/Create.cshtml`:** Ortalanmış geniş form kartı içinde başlık, yan yana yayınlayan/kategori seçimi ve çok satırlı duyuru içeriği alanlarını sunar.
- **`Views/Announcements/Details.cshtml`:** Üstte kategori rozeti ve tarih meta bilgisini, ortada rahat okunur yumuşak zeminli içerik kutusunu, altta düzenleme ve silme aksiyonlarını sergiler.
- **`Views/Announcements/Edit.cshtml`:** Ortalanmış form kartında duyuru bilgilerini ve "Duyuru Yayında" durum onay kutusunu tek ekranda güncellemeyi sağlar.
- **`Views/JobPostings/Index.cshtml`:** Üstte ilan sayısı ve "Yeni İlan Ekle" aksiyonunu içeren sayfa başlığı, altında masaüstünde 3 sütunlu, tablette 2 sütunlu, mobilde tek sütunlu ilan kartı ızgarası yer alır.
- **`Views/JobPostings/Create.cshtml`:** Şirket ve çalışma türü yan yana, 120 karakter sınırlı zorunlu başlık, opsiyonel şehir/maaş ve açıklama alanlarıyla net doğrulama ipuçları sunan ortalanmış form kartıdır.
- **`Views/JobPostings/Details.cshtml`:** Pozisyon başlığı, şirket ve konum meta bilgileri, belirgin maaş bilgi kutusu, iş tanımı ile nitelikler bölümleri ve alt kısımda öne çıkan başvuru çağrısı bulunur.
- **`Views/JobPostings/Apply.cshtml`:** Başvurulan pozisyon ve şirket özetini sayfa başlığında gösteren, ortalanmış aday bilgi, CV bağlantısı ve ön yazı form kartından oluşur.
- **`Views/Applications/Index.cshtml`:** Alınan başvuruları durum rozetleri (Kabul, Mülakat, İncelendi, Red, Beklemede) ve aday bilgileriyle yatay kaydırılabilir tablo içinde listeler; kayıt yoksa boş durum kartı gösterir.

### Statik HTML Sayfaları (`wwwroot/`)
- **`wwwroot/index.html`:** Razor ana sayfasıyla aynı navbar, hero ve footer görünümünü paylaşır; API'den çekilen kullanıcı, ilan ve duyuru sayılarını 3 sütunlu etkileşimli istatistik kartlarında gösterir.
- **`wwwroot/users.html`:** Ortak navbar/footer içinde solda Fetch API tabanlı kullanıcı ekleme formu, sağda canlı güncellenen kullanıcı tablosu ve bildirim alanı sunar.
- **`wwwroot/job-postings.html`:** API'den dinamik olarak yüklenen açık iş ve staj ilanlarını ortak ilan kartı tasarımıyla 3 sütunlu responsive ızgarada listeler.
- **`wwwroot/announcements.html`:** API'den çekilen güncel duyuruları kategori rozetleri, yazar ve tarih bilgileriyle 2 sütunlu okunaklı kartlar halinde gösterir.
- **`wwwroot/404.html`:** Ortak navbar ve footer bütünlüğünü koruyarak sayfa ortasında yüksek kontrastlı 404 hata kartı ve ana bölümlere hızlı geçiş bağlantıları sunar.
