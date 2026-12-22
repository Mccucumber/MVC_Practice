using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Data;

// Veritabani ile konusan ana sinif
public class AppDbContext : IdentityDbContext<Kullanici>
{
    public AppDbContext(DbContextOptions<AppDbContext> secenekler) : base(secenekler)
    {
    }

    public DbSet<Klinik> Klinikler { get; set; }
    public DbSet<KlinikCalismaSaati> KlinikCalismaSaatleri { get; set; }
    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Uzmanlik> Uzmanliklar { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }
    public DbSet<VeterinerMusaitlik> VeterinerMusaitlikleri { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    public DbSet<Randevu> Randevular { get; set; }
    public DbSet<MuayeneNotu> MuayeneNotlari { get; set; }
    public DbSet<ApiAnahtari> ApiAnahtarlari { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // SQL Server "birden fazla cascade yolu" hatasi vermesin diye
        // bizim tablolarda silme davranisini once hepsinde Restrict yapiyoruz
        foreach (var fk in builder.Model.GetEntityTypes()
                     .Where(t => t.ClrType.Namespace == "PatiliDostumVet.Models")
                     .SelectMany(t => t.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }

        // Ana kayit silinince bagli kayitlarin da silinmesini istedigimiz yerler
        builder.Entity<KlinikCalismaSaati>()
            .HasOne(c => c.Klinik)
            .WithMany(k => k.CalismaSaatleri)
            .HasForeignKey(c => c.KlinikId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<VeterinerMusaitlik>()
            .HasOne(m => m.Veteriner)
            .WithMany(v => v.Musaitlikler)
            .HasForeignKey(m => m.VeterinerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<AsiKaydi>()
            .HasOne(a => a.EvcilHayvan)
            .WithMany(h => h.AsiKayitlari)
            .HasForeignKey(a => a.EvcilHayvanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ApiAnahtari>()
            .HasOne(a => a.Kullanici)
            .WithMany()
            .HasForeignKey(a => a.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        // Randevu ile muayene notu bire bir
        builder.Entity<Randevu>()
            .HasOne(r => r.MuayeneNotu)
            .WithOne(m => m.Randevu)
            .HasForeignKey<MuayeneNotu>(m => m.RandevuId)
            .OnDelete(DeleteBehavior.Cascade);

        // Bir kullanici sadece tek veteriner kaydina bagli olabilir
        builder.Entity<Veteriner>()
            .HasIndex(v => v.KullaniciId)
            .IsUnique();

        // API anahtarini hizli bulmak icin indeks
        builder.Entity<ApiAnahtari>()
            .Property(a => a.AnahtarHash)
            .HasMaxLength(100);

        builder.Entity<ApiAnahtari>()
            .HasIndex(a => a.AnahtarHash);
    }
}