\# PatiliDostumVet - Veteriner Kliniği Randevu ve Hasta Takip Sistemi



\- Öğrenci No: B241210374

\- Ad Soyad: Ufuk Berk Bayraktar

\- Ders Grubu: 1. Öğretim A

\- GitHub: https://github.com/Mccucumber/MVC\_Practice



\## Proje Tanıtımı

ASP.NET Core MVC (.NET 10), EF Core, SQL Server LocalDB, Identity, Bootstrap 5 ve MCP C# SDK.

Roller: Admin (tanımlamalar), Veteriner (onay, red, muayene notu), Üye (hayvan ve randevu).



\## Kurulum

Proje klasöründe `dotnet run --launch-profile http`. Veritabanı ilk açılışta oluşur.

Admin: b241210374@sakarya.edu.tr / sau



\## Veritabanı Modeli

```mermaid

erDiagram

\&#x20; Kullanici ||--o{ EvcilHayvan : sahip

\&#x20; Kullanici ||--o| Veteriner : hesap

\&#x20; Kullanici ||--o{ ApiAnahtari : uretir

\&#x20; Klinik ||--o{ KlinikCalismaSaati : saat

\&#x20; Klinik ||--o{ Hizmet : sunar

\&#x20; Klinik ||--o{ Veteriner : calistirir

\&#x20; Veteriner }o--o{ Uzmanlik : uzmanlik

\&#x20; Veteriner }o--o{ Hizmet : verir

\&#x20; Veteriner ||--o{ VeterinerMusaitlik : musait

\&#x20; EvcilHayvan ||--o{ AsiKaydi : asi

\&#x20; EvcilHayvan ||--o{ Randevu : alir

\&#x20; Hizmet ||--o{ Randevu : icin

\&#x20; Veteriner ||--o{ Randevu : bakar

\&#x20; Randevu ||--o| MuayeneNotu : not

```



\## REST API

Hepsi `Authorization: Bearer <anahtar>` ister. Anahtar "API Anahtarım" sayfasından üretilir.



| Metot | Adres | Açıklama |

|---|---|---|

| GET | /api/veterinerler | Liste (klinikId, uzmanlikId, hizmetId filtresi) |

| GET | /api/veterinerler/{id} | Tek hekim |

| GET | /api/veterinerler/uygun?hizmetId=1\&tarih=2026-12-24 | Uygun hekim ve saatler |

| GET | /api/hayvanlar | Kendi hayvanların |

| GET | /api/hayvanlar/{id}/asilar | Aşı geçmişi |

| GET | /api/hayvanlar/yaklasan-asilar?gun=60 | Yaklaşan aşılar |

| POST | /api/hayvanlar/{id}/asilar | Aşı ekle (Admin, Veteriner) |

| GET | /api/raporlar/hizmetler | Randevu sayısı ve ciro (Admin) |



Örnek:

```

POST /api/hayvanlar/1/asilar

{ "asiAdi": "Karma Aşı", "yapildigiTarih": "2026-12-23", "sonrakiDozTarihi": "2027-12-23" }



201 Created

{ "hayvanAdi": "Pamuk", "asiAdi": "Karma Aşı", "yapildigiTarih": "2026-12-23T00:00:00", "sonrakiDozTarihi": "2027-12-23T00:00:00" }

```



\## MCP

Adres: `/mcp` (Streamable HTTP, Bearer anahtar).

Araçlar: hayvanlarim, asi\_takvimi, hayvan\_ekle (yazar), hizmetleri\_listele, uygun\_saatler, randevu\_olustur (yazar), randevularim.



!\[Araç listesi](ekran/mcp-liste.png)

!\[Araç çağrısı](ekran/mcp-cagri.png)



\## Ekran Görüntüleri

!\[Ana sayfa](ekran/anasayfa.png)

!\[Randevu alma](ekran/randevu.png)

!\[Admin paneli](ekran/admin.png)

