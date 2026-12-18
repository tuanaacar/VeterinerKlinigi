# Veteriner Kliniği Randevu ve Hasta Takip Sistemi  
- **Öğrenci 1:** B261210374 Fatıma Tuana ACAR                              
- **Öğrenci 2:** B261210801 Eslem Zeynep Aral 
- **Ders Grubu:** 1. Öğretim A Grubu
- **Github Bağlantısı:** 
https://github.com/tuanaacar/VeterinerKlinigi

## Proje Hakkında
Bu projede bir veteriner kliniğinin tüm ihtiyaçlarını karşılayabilecek olan bir hasta ve randevu takip sistemi oluşturmayı amaçladık. Evcil hayvan sahipleri arayıp ulaşamadıkları veterinerlere değil de tek tıkla randevu alabilecekleri ve veterinerlerin de kağıt kalem yerine cep telefonlarından bile küçük dostlarımızın sağlık, aşı, randevu gibi durumlarını takip etmelerini sağlamayı hedefledik.

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET 10), C#
- **Veritabanı & ORM:** SQLite, Entity Framework Core
- **Kimlik Doğrulama:** ASP.NET Core Identity
- **Frontend:** Bootstrap 5, HTML/CSS

## Projeyi Çalıştırma
1. Depoyu bilgisayarınıza klonlayın: `git clone https://github.com/tuanaacar/VeterinerKlinigi.git`
2. Uygulamayı çalıştırın: `dotnet run --project VeterinerKlinigi`

## Roller ve Test Hesapları
| Rol | Yetkiler |
|---|---|
| **Admin** | Hizmet, veteriner, müsaitlik ve aşı kayıtlarını yönetir; tüm randevuları görür, onaylar/reddeder; kullanıcı hesabını veterinere bağlar |
| **Veteriner** | Sadece kendi randevularını görür, onaylar/reddeder, muayene notu yazar, aşı kaydı girer |
| **Üye (Hasta Sahibi)** | Profilini ve evcil hayvanlarını yönetir, randevu alır/iptal eder, MCP anahtarı oluşturur |

**Admin hesapları** (uygulama ilk açılışta otomatik oluşturur):
- `B261210374@sakarya.edu.tr` / `sau`
- `B261210801@sakarya.edu.tr` / `sau`

Yeni üyeler **Kayıt Ol** sayfasından hesap açar (şifre en az 6 karakter).
Veteriner hesabı için kullanıcı önce kayıt olur; Admin **Veterinerler → Düzenle** sayfasında bu e-postayı veterinere bağlar.

## Öne Çıkan İş Kuralları
- **Çakışma kontrolü:** Bir veterinerin aynı saatte iki randevusu olamaz. Kontrolde hizmetin **süresi** de hesaba katılır (120 dakikalık bir işlem sonraki 2 saati kapatır).
- **Çalışma saatleri:** Randevu sadece veterinerin müsaitlik saatleri ve kliniğin açık olduğu saatler içinde alınabilir; geçmiş tarihe randevu alınamaz.
- **Hizmet–veteriner eşleşmesi:** Her veteriner sadece verebildiği hizmetler için seçilebilir.
- **Randevu akışı:** Bekliyor → Onaylandı / Reddedildi → Tamamlandı (muayene notu ile). Onay/red yetkisi Admin ve randevunun kendi veterinerindedir. Hasta sahibi, saati gelmemiş randevusunu iptal edebilir.
- **Veri güvenliği:** Kullanıcılar adres çubuğunda id değiştirerek başkasının hayvanını veya randevusunu göremez.
- **Aşı takibi:** Aşı tarihi gelecekte olamaz; sonraki doz tarihi, yapıldığı tarihten önce olamaz.
- **Doğrulama:** Tüm formlarda hem istemci (jQuery Validation) hem sunucu tarafı doğrulama vardır.

## Veritabanı (ER Diyagramı)
Code First yaklaşımıyla Entity Framework Core + SQLite kullanılmıştır. Kullanıcı hesapları ASP.NET Core Identity tablolarında (AspNetUsers) tutulur.

```mermaid
erDiagram
    AspNetUsers ||--o| HastaSahibi : "hesabı"
    AspNetUsers ||--o| Veteriner : "hesabı"
    HastaSahibi ||--o{ Hayvan : "sahibi"
    Hayvan ||--o{ Randevu : "için"
    Hayvan ||--o{ AsiKaydi : "aşıları"
    Veteriner ||--o{ Randevu : "yapar"
    Veteriner ||--o{ VeterinerMusaitlik : "çalışma saatleri"
    Veteriner }o--o{ Hizmet : "verebildiği"
    Hizmet ||--o{ Randevu : "türü"

    HastaSahibi {
        int Id PK
        string AdSoyad
        string Telefon
        string Email
        string Adres
        string IdentityUserId FK
    }
    Hayvan {
        int Id PK
        string Ad
        string Tur
        string Irk
        datetime DogumTarihi
        double Kilo
        int HastaSahibiId FK
    }
    Veteriner {
        int Id PK
        string AdSoyad
        string UzmanlikAlani
        string Telefon
        string IdentityUserId FK
    }
    Hizmet {
        int Id PK
        string Ad
        string Aciklama
        int SureDakika
        decimal Ucret
    }
    VeterinerMusaitlik {
        int Id PK
        int VeterinerId FK
        int Gun
        time BaslangicSaati
        time BitisSaati
    }
    Randevu {
        int Id PK
        datetime RandevuTarihi
        string Durum
        string MuayeneNotu
        int HayvanId FK
        int VeterinerId FK
        int HizmetId FK
    }
    AsiKaydi {
        int Id PK
        string AsiAdi
        datetime YapildigiTarih
        datetime SonrakiDozTarihi
        int HayvanId FK
    }
```

## Ekran Görüntüleri
### Ana Sayfa ve Kayıt
![Ana sayfa](docs/ekran-goruntuleri/01-ana-sayfa.png)
![Kayıt](docs/ekran-goruntuleri/02-kayit-ol.png)

### Yönetim (Admin)
![Hizmetler](docs/ekran-goruntuleri/03-hizmetler.png)
![Veterinerler](docs/ekran-goruntuleri/04-veterinerler.png)
![Müsaitlik](docs/ekran-goruntuleri/05-musaitlikler.png)
![Aşı kayıtları](docs/ekran-goruntuleri/12-asi-kayitlari.png)

### Hasta Sahibi
![Hayvanlarım](docs/ekran-goruntuleri/06-hayvanlarim.png)
![Randevu al](docs/ekran-goruntuleri/07-randevu-al.png)
![Dolu saat hatası](docs/ekran-goruntuleri/08-dolu-saat.png)
![Randevularım](docs/ekran-goruntuleri/09-randevularim.png)

### Veteriner
![Onay / red](docs/ekran-goruntuleri/10-veteriner-randevular.png)
![Muayene notu](docs/ekran-goruntuleri/11-muayene-notu.png)

### Doğrulama
![Doğrulama](docs/ekran-goruntuleri/13-dogrulama.png)




## REST API
Uygulama, web sitesiyle **aynı servis katmanını** kullanan bir REST API içerir. Veriler **DTO** nesneleriyle döndürülür (veritabanı modelleri doğrudan dışarı verilmez), sorgular **LINQ** ile yapılır.

**Yetkilendirme:** `/api/hizmetler` herkese açıktır. Diğer uç noktalar, kullanıcının **MCP Anahtarım** sayfasından aldığı anahtarla çağrılır: `Authorization: Bearer <anahtar>`. Anahtarsız istek **401** alır. Her kullanıcı sadece kendi verisini görür; başkasına ait bir kayıt istendiğinde **404** döner.

| Metot | Adres | Açıklama | Dönüş kodları |
|---|---|---|---|
| GET | `/api/hizmetler` | Hizmetler ve veren veterinerler | 200 |
| GET | `/api/hizmetler/{id}` | Tek hizmet | 200, 404 |
| GET | `/api/hayvanlar` | Kullanıcının evcil hayvanları | 200, 401 |
| GET | `/api/hayvanlar/{id}` | Tek hayvan | 200, 401, 404 |
| GET | `/api/randevular?durum=Bekliyor` | Kullanıcının randevuları (filtre isteğe bağlı) | 200, 401 |
| GET | `/api/randevular/{id}` | Tek randevu | 200, 401, 404 |
| GET | `/api/randevular/uygun-saatler?veterinerId=&hizmetId=&tarih=` | Boş saatler | 200, 400, 404 |
| POST | `/api/randevular` | Yeni randevu | 201, 400, 404 |
| POST | `/api/randevular/{id}/iptal` | Randevu iptali | 200, 400, 404 |

### Örnekler
**Uygun saatler (200 OK):**
```
curl.exe -k -H "Authorization: Bearer <anahtar>" "https://localhost:7047/api/randevular/uygun-saatler?veterinerId=2&hizmetId=3&tarih=2026-12-21"
```
09:15–11:00 arası listede yok, çünkü o saatte 120 dakikalık bir randevu var. Çakışma kontrolü hizmet süresini de hesaba katıyor.

![200](docs/ekran-goruntuleri/api-200-uygun-saatler.png)

**Randevu oluşturma (201 Created):**
```
curl.exe -k -i -X POST https://localhost:7047/api/randevular -H "Authorization: Bearer <anahtar>" -H "Content-Type: application/json" -d '{\"hayvanId\":1,\"veterinerId\":2,\"hizmetId\":3,\"randevuTarihi\":\"2026-12-21T15:00:00\"}'
```
Cevapta yeni randevunun adresi `Location` başlığında döner.

![201](docs/ekran-goruntuleri/api-201-randevu.png)

**Aynı saate ikinci randevu (400 Bad Request):**

![400](docs/ekran-goruntuleri/api-400-dolu-saat.png)

**Olmayan hizmet (404 Not Found):**

![404](docs/ekran-goruntuleri/api-404-hizmet.png)

## Yapay Zekâ Entegrasyonu (MCP)
Uygulama, Claude gibi yapay zekâ istemcilerinin bağlanabileceği bir **MCP sunucusu** içerir. Kullanıcı yapay zekâya doğal dille, örneğin *"Tekir'in sıradaki aşısı ne zaman?"* ya da *"Pazartesi için boş saatleri listeler misin?"* diye sorar; yapay zekâ uygun aracı kendisi seçip çağırır.

- **Adres:** `/mcp` (Streamable HTTP)
- **Yetkilendirme:** Kullanıcı siteye giriş yapıp **MCP Anahtarım** sayfasından kişisel bir anahtar oluşturur; istemci bu anahtarı `Authorization: Bearer <anahtar>` başlığıyla gönderir. Anahtarsız istek **401** alır.
- **Veri güvenliği:** Araçlar sadece anahtar sahibinin verilerini döndürür; başkasının hayvanı veya randevusu sorgulanamaz/iptal edilemez.
- **Ortak servis katmanı:** MCP araçları, MVC sayfaları ve REST API aynı servisleri (`RandevuServisi`, `KullaniciVeriServisi`) kullanır. Yapay zekâ da aynı iş kurallarına (çakışma, çalışma saatleri) tabidir.

### Araçlar
| Araç | Tür | Parametreler | Açıklama |
|---|---|---|---|
| `hizmetleri_listele` | Okuma | – | Hizmetleri; süre, ücret ve veren veterinerlerle listeler |
| `hayvanlarimi_listele` | Okuma | – | Kullanıcının evcil hayvanları |
| `randevularimi_listele` | Okuma | – | Kullanıcının randevuları ve durumları |
| `asi_takvimi` | Okuma | `hayvanAdi` | Bir hayvanın yapılan ve yaklaşan aşıları |
| `uygun_saatleri_getir` | Okuma | `veterinerId`, `hizmetId`, `tarih` (yyyy-MM-dd) | Seçilen gün için boş saatler |
| `randevu_al` | **Yazma** | `hayvanId`, `veterinerId`, `hizmetId`, `tarihSaat` (yyyy-MM-dd HH:mm) | Yeni randevu oluşturur (durum: Bekliyor; çakışma kuralları geçerli) |
| `randevu_iptal_et` | **Yazma** | `randevuId` | Kullanıcının kendi randevusunu iptal eder |

### Örnek istemci çağrıları
Kullanıcı yapay zekâya doğal dille yazar, istemci aşağıdaki araç çağrılarını kendisi yapar:

| Kullanıcının sorusu | İstemcinin yaptığı çağrı | Sonuç |
|---|---|---|
| "Tekir'in sıradaki aşısı ne zaman?" | `asi_takvimi(hayvanAdi: "tekir")` | Yapılan aşılar ve yaklaşan doz: parazit aşısı, 21.12.2026 |
| "Önümüzdeki pazartesi boş saatleri listeler misin?" | `hizmetleri_listele()` → `uygun_saatleri_getir(veterinerId: 2, hizmetId: 3, tarih: "2026-12-21")` | Dolu saatler (hizmet süresi dahil) çıkarılmış boş saat listesi |
| "15:30'a randevu oluştur" | `randevu_al(hayvanId: 1, veterinerId: 2, hizmetId: 3, tarihSaat: "2026-12-21 15:30")` | "Randevu oluşturuldu. Durum: Bekliyor." Randevu sitede de görünür |
| Aynı saate tekrar randevu | `randevu_al(...)` | "Seçilen saat uygun değil." (sitedeki kural aynen geçerli) |
| Başkasının randevusunu iptal | `randevu_iptal_et(randevuId: ...)` | "Bu randevu için yetkiniz yok." |

Ham MCP isteği örneği (JSON-RPC, istemcinin arka planda gönderdiği):
```
POST /mcp
Authorization: Bearer <anahtar>
Content-Type: application/json

{"jsonrpc":"2.0","id":2,"method":"tools/call",
 "params":{"name":"asi_takvimi","arguments":{"hayvanAdi":"tekir"}}}
```

### İstemci bağlantısı
Örnek istemci ayarı (Claude Code, `.mcp.json`):
```json
{
  "mcpServers": {
    "veteriner-klinigi": {
      "type": "http",
      "url": "http://localhost:5189/mcp",
      "headers": { "Authorization": "Bearer <anahtar>" }
    }
  }
}
```

![MCP anahtarı](docs/ekran-goruntuleri/14-mcp-anahtari.png)

### Yapay zekâ istemcisiyle kullanım (Claude)
![Claude ile aşı ve boş saat sorgusu](docs/ekran-goruntuleri/17-claude-istemci-1.png)
![Claude ile randevu oluşturma](docs/ekran-goruntuleri/18-claude-istemci-2.png)