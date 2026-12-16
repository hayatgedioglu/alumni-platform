# Marka Kimliği Rehberi (Brand Guidelines) — Alumni

Bu doküman, **Alumni** üniversite iletişim, mezun takip ve kariyer platformunun görsel ve sözel marka standartlarını tanımlar. Platformdaki tüm arayüzler, dokümantasyonlar ve iletişim içerikleri bu rehbere göre tasarlanır.

---

## 1. Marka Özü

- **Marka Adı:** **Alumni** *(Alt başlık: Üniversite Mezun ve Kariyer Ağı)*
- **Kısa Misyon Cümlesi:** Mezunları, öğrencileri, akademisyenleri ve işverenleri güvenilir bir akademik topluluk çatısı altında buluşturarak yaşam boyu iletişim ve kariyer fırsatları üretmek.
- **Marka Değerleri:** Güvenilirlik, Erişilebilirlik, Akademik Miras, Somut Kariyer Desteği.

### Hedef Kitle
| Kitle | Platformdan Beklentisi |
|---|---|
| **Mezunlar** | Üniversite ve dönem arkadaşlarıyla bağı sürdürmek, kariyer fırsatlarını takip etmek, öğrencilere mentorluk sunmak. |
| **Öğrenciler** | Staj ve ilk iş ilanlarına başvurmak, akademik ve kariyer duyurularını tek yerden izlemek. |
| **Akademisyenler** | Bölüm duyurularını paylaşmak, mezun istihdam ağını takip etmek ve sektörle köprü kurmak. |
| **İşverenler** | Doğrulanmış şirket profilleriyle nitelikli öğrenci ve mezunlara hızlıca iş/staj ilanı ulaştırmak. |

---

## 2. Ses Tonu ve Yazım Dili

**Ton:** **Kurumsal ama samimi** — akademik ciddiyeti ve güveni korurken mesafeli, bürokratik ya da soğuk bir dil kullanmaz. Kısa, eylem odaklı ve yol göstericidir.

- Kullanıcıya **"siz"** veya eyleme dönük net emir/infinitif ("İlanı yayınla", "Başvurunuzu gönderin") ile hitap edilir.
- Gereksiz teknik jargon (ör. "POST /users", "DTO", "View Layer") son kullanıcı arayüzünde kullanılmaz.
- Hata mesajları suçlayıcı değil, çözüm odaklıdır.

### Doğru ve Yanlış Kullanım Örnekleri

| Durum | Doğru Kullanım | Yanlış Kullanım |
|---|---|---|
| **Karşılama** | "Mezunlar, akademisyenler ve işverenler tek çatı altında buluşuyor." | "Alumni CRUD Yönetim Paneli (View Layer) sistemine hoş geldiniz!" |
| **Boş Liste** | "Henüz aktif bir başvuru bulunmuyor. Açık ilanlara göz atarak ilk başvurunuzu yapabilirsiniz." | "Veri yok / 0 kayıt bulundu." |
| **Doğrulama Hatası** | "İlan başlığı zorunludur ve en fazla 120 karakter olabilir." | "Bad Request 400: Title null veya max length hatası!" |
| **Silme Onayı** | "Bu duyuruyu kalıcı olarak silmek istediğinize emin misiniz?" | "Duyuru uçurulacak, onaylıyor musun?" |
| **Başarı Bildirimi** | "Başvurunuz alındı. Sürecinizi Başvurular sayfasından takip edebilirsiniz." | "OK! İşlem başarılı." |

---

## 3. Logo Kullanımı

Alumni, yüksek okunabilirlik ve modern yalınlık için **metin tabanlı (wordmark) logo** ve yanında tek renkli akademik kep simgesi (`bi-mortarboard-fill`) kullanır.

```text
[ 🎓 (bi-mortarboard-fill) ]  Alumni · Platform
                              └─ "Alumni" (800, Primary/Beyaz) + vurgu noktası (Accent)
```

- **Bileşen:** İkon rozeti (32×32 px yuvarlatılmış kare, vurgu rengi veya beyaz tonlu) + `Plus Jakarta Sans` 800 ağırlıkta **"Alumni"** metni.
- **Minimum Boyut:** Web arayüzünde logo yüksekliği en az **28 px**, metin boyutu en az **18 px (`1.125rem`)** olmalıdır.
- **Boşluk Kuralları (Clear Space):** Logonun dört yanında en az ikon yüksekliğinin yarısı kadar (**min. 12–16 px**) serbest alan bırakılır; başka metin, çizgi veya buton bu alana giremez.
- **Zemin Kuralı:** Koyu lacivert (`#14284B`) üst menüde beyaz metin + altın vurgu (`#F59E0B`); açık beyaz (`#FFFFFF`) yüzeylerde derin lacivert (`#14284B`) metin + kehribar vurgu (`#B45309`) kullanılır.

---

## 4. Renk Paleti

Tüm metin ve etkileşim renkleri **WCAG AA (en az 4.5:1 kontrast)** standardını karşılayacak şekilde seçilmiştir.

### Marka Renkleri
| Rol | Adı | HEX | Kullanım Alanı |
|---|---|---|---|
| **Ana Renk (Primary)** | Akademik Lacivert | `#14284B` | Navbar, ana butonlar, aktif vurgular, başlık vurguları |
| **Ana Renk (Hover)** | Gece Laciverti | `#0D1C36` | Primary buton ve bağlantıların hover/active durumu |
| **Ana Renk (Açık Yüzey)** | Buz Laciverti | `#EBF0F8` | Seçili satırlar, yumuşak etiket zeminleri |
| **İkincil Renk (Secondary)** | Çelik Mavi | `#2B5B84` | İkincil butonlar, hero geçişleri, bağlantı ve alt vurgular |
| **Vurgu Rengi (Accent — Açık Zemin)** | Akademik Kehribar | `#B45309` | Açık zemin üzerinde vurgu metni, kenarlık ve CTA (beyaz üstünde 5.02:1 kontrast) |
| **Vurgu Rengi (Accent — Koyu Zemin)** | Altın Sarısı | `#F59E0B` | Lacivert navbar/hero üzerindeki logo noktası ve birincil aksiyon butonları (koyu metinle) |

### Nötr Griler
| Rol | HEX | Kullanım Alanı |
|---|---|---|
| **Sayfa Zemini** | `#F8FAFC` | Uygulama genel arka planı |
| **Kart / Yüzey** | `#FFFFFF` | Kartlar, tablolar, form kutuları, footer |
| **Yumuşak Yüzey** | `#F1F5F9` | Tablo başlıkları, içerik kutuları, ikincil buton zemini |
| **Kenarlık (Border)** | `#E2E8F0` | Kart, tablo ve input varsayılan kenarlıkları |
| **Güçlü Kenarlık** | `#CBD5E1` | Hover durumundaki input ve ikincil buton kenarlıkları |
| **Ana Metin** | `#0F172A` | Başlıklar ve temel gövde metni (kontrast 17.7:1) |
| **İkincil Metin** | `#475569` | Açıklamalar, alt başlıklar, tablo meta verileri (kontrast 7.5:1) |
| **Yardımcı Metin** | `#64748B` | Tarih, placeholder ve küçük yardımcı notlar (kontrast 4.76:1) |

### Durum Renkleri (Semantic Status)
| Durum | Metin / İkon HEX | Zemin HEX | Kenarlık HEX | Kullanım Alanı |
|---|---|---|---|---|
| **Başarı (Success)** | `#15803D` | `#DCFCE7` | `#86EFAC` | Aktif kullanıcı, kabul edilen başvuru, başarı uyarıları |
| **Uyarı (Warning)** | `#92400E` | `#FEF3C7` | `#FCD34D` | Beklemede olan başvurular, dikkat uyarıları |
| **Hata (Danger)** | `#B91C1C` | `#FEE2E2` | `#FCA5A5` | Silme butonları, reddedilen başvurular, doğrulama hataları |
| **Bilgi (Info)** | `#0369A1` | `#E0F2FE` | `#7DD3FC` | Duyuru kategorileri, mülakat/incelendi durumları, bilgi kutuları |

---

## 5. Tipografi

Platform **Google Fonts** üzerinden yüklenen iki tamamlayıcı sans-serif font ailesini kullanır:

- **Başlık Fontu:** `Plus Jakarta Sans` (Ağırlıklar: `600`, `700`, `800`) — geometrik, modern ve akademik ağırlığa sahip.
- **Gövde Fontu:** `Inter` (Ağırlıklar: `400`, `500`, `600`) — uzun okumalarda, formlarda ve veri tablolarında yüksek netlik.
- **Kod / E-posta / ID Fontu:** `JetBrains Mono` veya sistem monospace — e-posta adresleri ve kayıt numaraları için.

### Font Boyut Ölçeği
| Seviye | Boyut (`rem` / `px`) | Satır Yüksekliği | Ağırlık | Kullanım |
|---|---|---|---|---|
| **Display (Hero)** | `2.25rem` / 36px | `1.15` | 800 | Ana sayfa hero başlığı (mobilde `1.75rem`) |
| **H1 (Sayfa Başlığı)** | `1.75rem` / 28px | `1.25` | 700 | İç sayfa başlıkları |
| **H2 (Bölüm Başlığı)** | `1.375rem` / 22px | `1.3` | 700 | Bölüm başlıkları, detay kart başlıkları |
| **H3 (Kart Başlığı)** | `1.125rem` / 18px | `1.35` | 600 | Kart üst başlıkları, ilan ve duyuru başlıkları |
| **Body (Gövde)** | `0.9375rem` / 15px | `1.6` | 400 | Paragraflar, tablo hücreleri, form alanları |
| **Small (Meta)** | `0.8125rem` / 13px | `1.45` | 500 | Tarihler, etiketler, form yardımcı metinleri |
| **Caption / Badge** | `0.75rem` / 12px | `1.2` | 600 | Rozetler, üst etiketler (uppercase) |

---

## 6. İkonografi

- Platform genelinde **emoji kesinlikle kullanılmaz** (işletim sistemleri arasında tutarsız görünüm ve ekran okuyucu sorunları yaratır).
- Tüm görsel simgeler **Bootstrap Icons (`v1.11.3`)** kütüphanesinden seçilir.
- Dekoratif ikonlara `aria-hidden="true"` eklenir; yalnızca ikondan oluşan aksiyon butonlarına açıklayıcı `aria-label` verilir.
- Standart eşleştirmeler:
  - Marka: `bi-mortarboard-fill`
  - Ana Sayfa: `bi-house-door`
  - Kullanıcılar / Mezunlar: `bi-people`
  - İş İlanları: `bi-briefcase`
  - Başvurular: `bi-inbox`
  - Duyurular: `bi-megaphone`
  - Ekleme: `bi-plus-lg`, Düzenleme: `bi-pencil`, Detay: `bi-eye`, Silme: `bi-trash3`, Konum: `bi-geo-alt`, Şirket: `bi-building`.

---

## 7. Yapılacaklar / Yapılmayacaklar

### Yapılacaklar
- Tüm sayfalarda ortak `wwwroot/css/site.css` tasarım token'larını kullanın.
- Her ekranda net bir görsel hiyerarşi (sayfa başlığı -> ana aksiyon -> içerik) kurun.
- Etkileşimli her bileşen için görünür klavye odak halkası (`:focus-visible`) bırakın.
- Boş veri listelerinde kullanıcıyı bir sonraki adıma yönlendiren boş durum (empty state) bileşeni gösterin.
- Mobilde tabloları yatay kaydırılabilir sarmalayıcı (`.al-table-wrap`) içine alın.

### Yapılmayacaklar
- Sayfaların içine ayrı `<style>` blokları veya tasarım sistemine aykırı rastgele renk kodları eklemeyin.
- Başlık, buton veya menü öğelerinde emoji kullanmayın.
- Açık gri arka plan üzerinde kontrastı 4.5:1'in altına düşen soluk yazılar kullanmayın.
- Etiketsiz (`<label>`) form alanı veya `aria-label` olmadan sadece ikon içeren buton bırakmayın.
- Her modül için farklı navbar veya başlık rengi kullanıp marka bütünlüğünü bozmayın.
