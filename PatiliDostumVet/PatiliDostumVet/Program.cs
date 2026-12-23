using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using PatiliDostumVet.Mcp;

// Ondalik sayilar her bilgisayarda nokta ile calissin
System.Globalization.CultureInfo.DefaultThreadCurrentCulture = new System.Globalization.CultureInfo("en-US");

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Veritabani baglantisi
builder.Services.AddDbContext<AppDbContext>(secenek =>
    secenek.UseSqlServer(builder.Configuration.GetConnectionString("VarsayilanBaglanti")));

// Ortak servisler
builder.Services.AddScoped<HayvanServisi>();
builder.Services.AddScoped<AsiServisi>();
builder.Services.AddScoped<RandevuServisi>();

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

// Giriş ve yetkisiz sayfalarının adresleri
builder.Services.ConfigureApplicationCookie(ayar =>
{
    ayar.LoginPath = "/Hesap/Giris";
    ayar.AccessDeniedPath = "/Hesap/Yetkisiz";
});

builder.Services.AddScoped<VeterinerServisi>();
builder.Services.AddScoped<ApiAnahtariServisi>();
builder.Services.AddScoped<RaporServisi>();
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, ApiAnahtariDogrulama>(ApiAnahtariDogrulama.Sema, null);
builder.Services.AddMcpServer()
    .WithHttpTransport(ayar => ayar.Stateless = true)
    .WithTools<HayvanAraclari>()
    .WithTools<RandevuAraclari>();
builder.Services.AddScoped<FotografServisi>();   // diger AddScoped satirlarinin yanina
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
app.UseStaticFiles();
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

app.MapMcp("/mcp").RequireAuthorization(
    new AuthorizeAttribute { AuthenticationSchemes = ApiAnahtariDogrulama.Sema });

app.Run();