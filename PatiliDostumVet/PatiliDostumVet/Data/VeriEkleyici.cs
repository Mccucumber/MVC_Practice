using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Data;

// Uygulama ilk acildiginda veritabanini ve ornek verileri hazirlar
public static class VeriEkleyici
{
    public static async Task Calistir(IServiceProvider servisler)
    {
        var db = servisler.GetRequiredService<AppDbContext>();
        var kullaniciYoneticisi = servisler.GetRequiredService<UserManager<Kullanici>>();
        var rolYoneticisi = servisler.GetRequiredService<RoleManager<IdentityRole>>();

        // Bekleyen migration varsa uygular, veritabani yoksa olusturur
        await db.Database.MigrateAsync();

        // 1) Roller
        string[] roller = { "Admin", "Veteriner", "Uye" };
        foreach (var rol in roller)
        {
            if (!await rolYoneticisi.RoleExistsAsync(rol))
            {
                await rolYoneticisi.CreateAsync(new IdentityRole(rol));
            }
        }

        // 2) Admin hesabi
        await KullaniciOlustur(kullaniciYoneticisi, "ufuk.bayraktar@ogr.sakarya.edu.tr", "Ufuk Berk Bayraktar", "sau", "Admin");

        // 3) Ornek veriler (sadece veritabani bossa eklenir)
        if (await db.Klinikler.AnyAsync())
        {
            return;
        }

        // Klinik
        var klinik = new Klinik
        {
            Ad = "PatiliDostum Veteriner Kliniği",
            Adres = "Örnek Mah. Örnek Sok. No:1",
            Telefon = "0264 000 00 00"
        };
        db.Klinikler.Add(klinik);
        await db.SaveChangesAsync();

        // Calisma saatleri (hafta ici 09-18, cumartesi 09-14, pazar kapali)
        foreach (DayOfWeek gun in Enum.GetValues(typeof(DayOfWeek)))
        {
            var saat = new KlinikCalismaSaati
            {
                KlinikId = klinik.Id,
                Gun = gun,
                Acilis = new TimeSpan(9, 0, 0),
                Kapanis = new TimeSpan(18, 0, 0),
                Kapali = false
            };

            if (gun == DayOfWeek.Saturday)
            {
                saat.Kapanis = new TimeSpan(14, 0, 0);
            }
            if (gun == DayOfWeek.Sunday)
            {
                saat.Kapali = true;
            }

            db.KlinikCalismaSaatleri.Add(saat);
        }

        // Hizmetler
        var muayene = new Hizmet { KlinikId = klinik.Id, Ad = "Muayene", Aciklama = "Genel sağlık muayenesi", SureDakika = 30, Ucret = 500 };
        var asi = new Hizmet { KlinikId = klinik.Id, Ad = "Aşı", Aciklama = "Koruyucu aşı uygulaması", SureDakika = 20, Ucret = 350 };
        var kisirlastirma = new Hizmet { KlinikId = klinik.Id, Ad = "Kısırlaştırma", Aciklama = "Kısırlaştırma ameliyatı", SureDakika = 90, Ucret = 3500 };
        var disTemizligi = new Hizmet { KlinikId = klinik.Id, Ad = "Diş Temizliği", Aciklama = "Diş taşı temizliği", SureDakika = 60, Ucret = 1500 };
        var tirasBakim = new Hizmet { KlinikId = klinik.Id, Ad = "Tıraş ve Bakım", Aciklama = "Tüy tıraşı ve genel bakım", SureDakika = 45, Ucret = 600 };
        db.Hizmetler.AddRange(muayene, asi, kisirlastirma, disTemizligi, tirasBakim);

        // Uzmanlik alanlari
        var kucukHayvan = new Uzmanlik { Ad = "Küçük Hayvan" };
        var egzotik = new Uzmanlik { Ad = "Egzotik Hayvan" };
        var cerrahi = new Uzmanlik { Ad = "Cerrahi" };
        var dermatoloji = new Uzmanlik { Ad = "Dermatoloji" };
        db.Uzmanliklar.AddRange(kucukHayvan, egzotik, cerrahi, dermatoloji);
        await db.SaveChangesAsync();

        // Veteriner 1: Pazartesi-Cuma 09:00-17:00
        var hekimHesabi1 = await KullaniciOlustur(kullaniciYoneticisi, "veteriner1@patilidostum.com", "Dr. Ayşe Demir", "sau", "Veteriner");
        var veteriner1 = new Veteriner
        {
            KullaniciId = hekimHesabi1.Id,
            KlinikId = klinik.Id,
            AdSoyad = "Dr. Ayşe Demir",
            Biyografi = "Kedi ve köpek hastalıkları, deri hastalıkları üzerine çalışıyor."
        };
        veteriner1.Uzmanliklar.Add(kucukHayvan);
        veteriner1.Uzmanliklar.Add(dermatoloji);
        veteriner1.Hizmetler.Add(muayene);
        veteriner1.Hizmetler.Add(asi);
        veteriner1.Hizmetler.Add(tirasBakim);
        for (int i = 1; i <= 5; i++)
        {
            veteriner1.Musaitlikler.Add(new VeterinerMusaitlik
            {
                Gun = (DayOfWeek)i,
                Baslangic = new TimeSpan(9, 0, 0),
                Bitis = new TimeSpan(17, 0, 0)
            });
        }
        db.Veterinerler.Add(veteriner1);

        // Veteriner 2: Sali-Cumartesi 10:00-16:00
        var hekimHesabi2 = await KullaniciOlustur(kullaniciYoneticisi, "veteriner2@patilidostum.com", "Dr. Mehmet Yılmaz", "sau", "Veteriner");
        var veteriner2 = new Veteriner
        {
            KlinikId = klinik.Id,
            KullaniciId = hekimHesabi2.Id,
            AdSoyad = "Dr. Mehmet Yılmaz",
            Biyografi = "Cerrahi ve egzotik hayvanlar konusunda uzman."
        };
        veteriner2.Uzmanliklar.Add(cerrahi);
        veteriner2.Uzmanliklar.Add(egzotik);
        veteriner2.Hizmetler.Add(muayene);
        veteriner2.Hizmetler.Add(kisirlastirma);
        veteriner2.Hizmetler.Add(disTemizligi);
        for (int i = 2; i <= 6; i++)
        {
            veteriner2.Musaitlikler.Add(new VeterinerMusaitlik
            {
                Gun = (DayOfWeek)i,
                Baslangic = new TimeSpan(10, 0, 0),
                Bitis = new TimeSpan(16, 0, 0)
            });
        }
        db.Veterinerler.Add(veteriner2);

        // Ornek uye ve hayvani (sunumda "Pamuk'un asisi ne zaman?" diye sormak icin)
        var uye = await KullaniciOlustur(kullaniciYoneticisi, "uye@patilidostum.com", "Deneme Üye", "sau", "Uye");
        var pamuk = new EvcilHayvan
        {
            SahipId = uye.Id,
            Ad = "Pamuk",
            Tur = "Kedi",
            Irk = "Van Kedisi",
            DogumTarihi = new DateTime(2022, 3, 15),
            Kilo = 4.2m
        };
        pamuk.AsiKayitlari.Add(new AsiKaydi
        {
            AsiAdi = "Kuduz Aşısı",
            YapildigiTarih = new DateTime(2026, 1, 20),
            SonrakiDozTarihi = new DateTime(2027, 1, 20)
        });
        pamuk.AsiKayitlari.Add(new AsiKaydi
        {
            AsiAdi = "Karma Aşı",
            YapildigiTarih = new DateTime(2026, 6, 10),
            SonrakiDozTarihi = new DateTime(2027, 6, 10)
        });
        pamuk.AsiKayitlari.Add(new AsiKaydi
        {
            AsiAdi = "İç-Dış Parazit",
            YapildigiTarih = new DateTime(2026, 9, 5),
            SonrakiDozTarihi = null
        });
        db.EvcilHayvanlar.Add(pamuk);

        await db.SaveChangesAsync();
    }

    // Kullanici yoksa olusturur, varsa mevcut olani dondurur
    private static async Task<Kullanici> KullaniciOlustur(UserManager<Kullanici> yonetici, string eposta, string adSoyad, string sifre, string rol)
    {
        var kullanici = await yonetici.FindByEmailAsync(eposta);
        if (kullanici == null)
        {
            kullanici = new Kullanici
            {
                UserName = eposta,
                Email = eposta,
                AdSoyad = adSoyad,
                EmailConfirmed = true
            };

            var sonuc = await yonetici.CreateAsync(kullanici, sifre);
            if (!sonuc.Succeeded)
            {
                throw new Exception("Kullanıcı oluşturulamadı: " + string.Join(", ", sonuc.Errors.Select(e => e.Description)));
            }

            await yonetici.AddToRoleAsync(kullanici, rol);
        }
        return kullanici;
    }
}