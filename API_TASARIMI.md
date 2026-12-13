# REST API Tasarımı ve Uç Noktalar (Endpoints)

Veteriner Kliniği sisteminde veritabanı iletişimi, LINQ sorguları ile filtreleme ve DTO (Data Transfer Object) dönüşleri için planlanan REST API uç noktaları aşağıdadır:

## 1. Hizmetler, Veterinerler ve Müsaitlik
- GET /api/hizmetler : Kliniğin sunduğu hizmetleri (muayene, aşı, kısırlaştırma vb.), süre ve ücret bilgilerini DTO olarak listeler.
- GET /api/veterinerler : Klinikte görev yapan veteriner hekimleri ve uzmanlık alanlarını getirir.
- GET /api/veterinerler/uygun : LINQ sorgusu ile belirtilen tarihte ve seçilen hizmet süresine göre uygun hekim ve müsait saat aralıklarını döner (200 OK).

## 2. Evcil Hayvanlar, Aşılar ve Randevular
- GET /api/hayvanlar/{id}/asilar : Belirli bir evcil hayvanın geçmiş aşılarını ve yaklaşan doz tarihlerini listeler (404 Not Found kontrollü).
- GET /api/randevular/rapor : Hizmet türüne göre toplam randevu sayısını ve ciro raporunu LINQ gruplaması ile döner.
- POST /api/randevular : Hizmet süresi ve hekim müsaitliği çakışma kontrolü yaparak "Bekliyor" durumunda yeni randevu oluşturur (201 Created veya çakışma varsa 409 Conflict).