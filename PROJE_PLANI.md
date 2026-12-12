# Proje Özellikleri ve Kullanıcı Rolleri

Sistemde iki temel kullanıcı rolü ve bu rollere ait yetkiler bulunacaktır:

## 1. Kullanıcı Rolleri (ASP.NET Core Identity)
- **Admin (Klinik Yöneticisi / Veteriner):**
  - Hasta sahibi ve evcil hayvan kayıtlarını ekleme, güncelleme ve silme.
  - Randevu taleplerini görüntüleme, onaylama ve muayene notu ekleme.
  - Hayvanların geçmiş aşı kayıtlarını düzenleme ve yeni aşı takvimi oluşturma.
- **Üye (Hasta Sahibi):**
  - Sisteme kayıt olma ve giriş yapma.
  - Kendi evcil hayvanlarının bilgilerini ve aşı geçmişini görüntüleme.
  - Uygun tarih ve saatler için yeni muayene randevusu oluşturma veya mevcut randevuyu iptal etme.

## 2. Geliştirme Aşamaları
1. Veritabanı modellerinin ve Entity Framework Core bağlantısının kurulması.
2. Rol tabanlı kimlik doğrulama (Identity) yetkilendirmelerinin ayarlanması.
3. Yönetim paneli ve randevu alma ekranlarının Bootstrap 5 ile tasarlanması.
