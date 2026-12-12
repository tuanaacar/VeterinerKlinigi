# Proje Özellikleri ve Kullanıcı Rolleri

Sistemde üç temel kullanıcı rolü ve bu rollere ait yetkiler bulunacaktır:

## 1. Kullanıcı Rolleri (ASP.NET Core Identity)
- **Admin (Sistem Yöneticisi):**
  - Veteriner hekim hesaplarını oluşturma, düzenleme ve sistem yetkilerini yönetme.
  - Tüm hasta sahibi, evcil hayvan ve randevu kayıtlarını görüntüleme ve yönetme.
  - Klinik genel ayarlarını ve çalışma takvimini düzenleme.
- **Veteriner (Veteriner Hekim):**
  - Kendisine atanan muayene randevularını görüntüleme, onaylama ve tamamlama.
  - Muayene bulgularını, teşhisleri ve tedavi notlarını sisteme girme.
  - Evcil hayvanların aşı kayıtlarını ekleme, güncelleme ve sonraki aşı tarihini belirleme.
- **Üye (Hasta Sahibi):**
  - Sisteme kayıt olma ve giriş yapma.
  - Kendi evcil hayvanlarının profil bilgilerini ve geçmiş aşı/muayene kayıtlarını görüntüleme.
  - İstediği veteriner hekim ve uygun saat aralığı için randevu oluşturma veya mevcut randevuyu iptal etme.

## 2. Geliştirme Aşamaları
1. Veritabanı modellerinin ve Entity Framework Core bağlantısının kurulması.
2. Üçlü rol tabanlı kimlik doğrulama (Admin, Veteriner, Üye) yetkilendirmelerinin ayarlanması.
3. Yönetim, veteriner hekim ve hasta sahibi panellerinin Bootstrap 5 ile tasarlanması.
4. Dış sistemler ve istemcilerle veri alışverişi için REST API uç noktalarının geliştirilmesi.
5. Yapay zeka asistanlarının klinik verileriyle (randevu, hasta ve aşı kayıtları) etkileşime geçebilmesi için MCP (Model Context Protocol) sunucusunun entegre edilmesi.
