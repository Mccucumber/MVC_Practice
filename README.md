# PatiliDostumVet - Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- Öğrenci No: B241210374
- Ad Soyad: Ufuk Berk Bayraktar
- Ders Grubu: 1. Öğretim A
- GitHub: https://github.com/Mccucumber/MVC_Practice

## Proje Tanıtımı
PatiliDostumVet, veteriner kliniklerinde randevu ve hasta takibi için geliştirilmiş bir web uygulamasıdır. Üyeler hayvanlarını kaydeder, aşı takvimini izler ve randevu alır. Veteriner randevuyu onaylar veya reddeder ve muayene notu girer. Admin klinikleri, hizmetleri, hekimleri ve müsaitlikleri yönetir.

ASP.NET Core MVC (.NET 10), EF Core, SQL Server LocalDB, Identity, Bootstrap 5 ve MCP C# SDK.

Roller: Admin (tanımlamalar), Veteriner (onay, red, muayene notu), Üye (hayvan ve randevu).

## Kurulum
Proje klasöründe `dotnet run --launch-profile http`. Veritabanı ilk açılışta oluşur. SQL Server LocalDB gerekir. Adres: http://localhost:5150

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | b241210374@sakarya.edu.tr | sau |
| Veteriner | veteriner1@patilidostum.com | sau |
| Veteriner | veteriner2@patilidostum.com | sau |
| Üye | uye@patilidostum.com | sau |

## Veritabanı Modeli
```mermaid
erDiagram
  Kullanici ||--o{ EvcilHayvan : sahip
  Kullanici ||--o| Veteriner : hesap
  Kullanici ||--o{ ApiAnahtari : uretir
  Klinik ||--o{ KlinikCalismaSaati : saat
  Klinik ||--o{ Hizmet : sunar
  Klinik ||--o{ Veteriner : calistirir
  Veteriner }o--o{ Uzmanlik : uzmanlik
  Veteriner }o--o{ Hizmet : verir
  Veteriner ||--o{ VeterinerMusaitlik : musait
  EvcilHayvan ||--o{ AsiKaydi : asi
  EvcilHayvan ||--o{ Randevu : alir
  Hizmet ||--o{ Randevu : icin
  Veteriner ||--o{ Randevu : bakar
  Randevu ||--o| MuayeneNotu : not
```

- Her klinik kendi çalışma saatlerine, hizmetlerine ve veterinerlerine sahiptir.
- Veteriner bir kullanıcı hesabına bağlıdır; uzmanlık ve hizmetlerle çoka çok ilişkisi vardır.
- Randevu; hayvan, hizmet ve veterineri bağlar, alındığı andaki süre ve ücreti saklar.
- Muayene notu randevuyla bire birdir.
- API anahtarının kendisi değil, SHA-256 özeti saklanır.

## REST API
Hepsi `Authorization: Bearer <anahtar>` ister. Anahtar "API Anahtarım" sayfasından üretilir. Rapor ucu, giriş yapmış Admin oturumunu da kabul eder (Admin Paneli bunu kullanır).

| Metot | Adres | Açıklama |
|---|---|---|
| GET | `/api/veterinerler` | Liste (klinikId, uzmanlikId, hizmetId filtresi) |
| GET | `/api/veterinerler/{id}` | Tek hekim |
| GET | `/api/veterinerler/uygun?hizmetId=1&tarih=2026-12-24` | Uygun hekim ve saatler |
| GET | `/api/hayvanlar` | Kendi hayvanların |
| GET | `/api/hayvanlar/{id}/asilar` | Aşı geçmişi |
| GET | `/api/hayvanlar/yaklasan-asilar?gun=60` | Yaklaşan aşılar |
| POST | `/api/hayvanlar/{id}/asilar` | Aşı ekle (Admin, Veteriner) |
| GET | `/api/raporlar/hizmetler` | Randevu sayısı ve ciro (Admin) |

Örnek:
```json
POST /api/hayvanlar/1/asilar
{ "asiAdi": "Karma Aşı", "yapildigiTarih": "2026-12-23", "sonrakiDozTarihi": "2027-12-23" }

201 Created
{ "hayvanAdi": "Pamuk", "asiAdi": "Karma Aşı", "yapildigiTarih": "2026-12-23T00:00:00", "sonrakiDozTarihi": "2027-12-23T00:00:00" }
```

## MCP
Adres: `/mcp` (Streamable HTTP, Bearer anahtar).

Araçlar: `hayvanlarim`, `asi_takvimi`, `hayvan_ekle` (yazar), `hizmetleri_listele`, `uygun_saatler`, `randevu_olustur` (yazar), `randevularim`.

![Araç listesi](ekran/mcp-liste.png)

![Araç çağrısı](ekran/mcp-cagri.png)

## Ekran Görüntüleri

### Ana sayfa ve giriş
![Ana sayfa](ekran/anasayfa.png)
![Giriş ve doğrulama](ekran/giris.png)

### Üye
![Hayvanlarım](ekran/hayvanlarim.png)
![Randevu alma](ekran/randevu.png)

### Veteriner ve Admin
![Randevu onayı](ekran/veteriner.png)
![Admin paneli](ekran/admin.png)

### REST API ve MCP
![API isteği ve cevabı](ekran/api.png)
![MCP ile randevu oluşturma](ekran/mcp-randevu.png)
![MCP çakışma uyarısı](ekran/mcp-cakisma.png)

