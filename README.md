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