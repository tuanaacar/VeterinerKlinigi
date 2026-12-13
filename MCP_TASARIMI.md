# MCP (Model Context Protocol) Sunucu Tasarımı

Uygulama içerisinde `ModelContextProtocol.AspNetCore` paketi kullanılarak yapay zeka asistanlarının (Claude Desktop, VS Code, MCP Inspector) çağırabileceği yetkilendirilmiş araçlar sunulacaktır. Tüm araçlar MVC ve REST API ile ortak servis katmanını kullanacaktır.

## 1. Planlanan MCP Araçları (Tools)
- `uygun_saatler(hizmetId, tarih)` : Seçilen hizmetin süresini ve hekim çalışma programını dikkate alarak o gün boş olan veteriner hekimleri ve müsait saatleri listeler.
- `asi_takvimi(hayvanAdi)` : Giriş yapmış hayvan sahibine ait evcil hayvanın geçmiş aşı kayıtlarını ve yaklaşan doz tarihlerini getirir.
- `randevu_olustur(hayvanId, veterinerId, hizmetId, tarihSaat)` : Veritabanına veri yazan araçtır; çakışma yoksa "Bekliyor" durumunda randevu oluşturur, çakışma varsa nedenini açıklar.

## 2. Güvenlik ve Mimari Kurallar
- MCP uç noktası yetkilendirme ile korunacak ve kullanıcı yalnızca kendi evcil hayvanlarına ait verilere erişebilecektir.
- İş kuralları (çakışma kontrolü, hizmet süresi hesabı) tek bir servis katmanında toplanacaktır.
