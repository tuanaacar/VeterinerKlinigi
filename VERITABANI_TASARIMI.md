# Veritabanı Tasarımı ve Varlık İlişkileri



Veteriner Kliniği Randevu ve Hasta Takip Sistemi için planlanan temel veritabanı tabloları ve ilişkileri aşağıdadır.



## 1. Tablolar (Modeller)

- **Kullanıcı (ASP.NET Core Identity):** Sisteme kayıt olan herkes. Admin, Veteriner ve Üye (hayvan sahibi) rollerinden birine sahiptir. Ad, soyad, e-posta ve telefon bilgilerini tutar.

- **HastaSahibi:** Hayvan sahiplerinin ad soyad, telefon, e-posta ve adres bilgilerini tutar. Üye rolündeki bir kullanıcıya (IdentityUserId) bağlanabilir.

- **Veteriner:** Klinikte görev yapan veteriner hekimlerin uzmanlık alanı bilgisini tutar. Her veteriner, Veteriner rolündeki bir kullanıcıya bağlıdır.

- **VeterinerMusaitlik:** Veterinerlerin haftanın hangi günü, hangi saatler arasında çalıştığını tutar.

- **Hayvan:** Kliniğe kayıtlı hayvanların adı, türü (kedi, köpek vb.), ırkı ve doğum tarihi bilgilerini tutar. Yaş, doğum tarihinden hesaplanır.

- **Hizmet:** Klinikte sunulan hizmetlerin (muayene, aşı, kısırlaştırma vb.) adını, açıklamasını, süresini ve ücretini tutar.

- **Randevu:** Randevu tarihi, saati, durumu (Bekliyor, Onaylandı, Reddedildi, Tamamlandı, İptal) ve hekim notlarını tutar.

- **AsiKaydi:** Hayvanlara yapılan aşıların adını, uygulama tarihini ve sonraki doz tarihini tutar.



## 2. Tablo İlişkileri

- Bir **Hasta Sahibi**, birden fazla **Hayvan** kaydına sahip olabilir. Her hayvanın bir sahibi vardır *(1-N)*.
- Bir **Veteriner**, birden fazla **Müsaitlik** kaydına sahip olabilir *(1-N)*.

- Bir **Hayvan** için birden fazla **Randevu** ve **Aşı Kaydı** oluşturulabilir *(1-N)*.

- Bir **Veteriner**, birden fazla **Randevu** ile ilişkilendirilebilir *(1-N)*.

- Bir **Hizmet**, birden fazla **Randevu**'da kullanılabilir. Her randevu tek bir hizmet içindir *(1-N)*.

