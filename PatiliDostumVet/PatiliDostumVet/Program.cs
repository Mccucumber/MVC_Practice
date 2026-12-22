using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Veritabani baglantisi
builder.Services.AddDbContext<AppDbContext>(secenek =>
    secenek.UseSqlServer(builder.Configuration.GetConnectionString("VarsayilanBaglanti")));

// Identity (uyelik, giris, roller)
builder.Services.AddIdentity<Kullanici, IdentityRole>(secenek =>
{
    // Admin sifresi "sau" oldugu icin sifre kurallarini gevsettik
    secenek.Password.RequiredLength = 3;
    secenek.Password.RequireDigit = false;
    secenek.Password.RequireLowercase = false;
    secenek.Password.RequireUppercase = false;
    secenek.Password.RequireNonAlphanumeric = false;

    // Ayni e-posta ile iki kisi uye olamasin
    secenek.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Giris yapmamis kisi nereye yonlensin
builder.Services.ConfigureApplicationCookie(secenek =>
{
    secenek.LoginPath = "/Account/Login";
    secenek.AccessDeniedPath = "/Account/AccessDenied";
});

// Giriş ve yetkisiz sayfalarının adresleri
builder.Services.ConfigureApplicationCookie(ayar =>
{
    ayar.LoginPath = "/Hesap/Giris";
    ayar.AccessDeniedPath = "/Hesap/Yetkisiz";
});

var app = builder.Build();

// Uygulama acilirken roller, admin ve ornek veriler hazirlansin
using (var kapsam = app.Services.CreateScope())
{
    await VeriEkleyici.Calistir(kapsam.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Once kimlik dogrulama, sonra yetkilendirme
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Admin ve Vet alanlari icin (Areas)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();