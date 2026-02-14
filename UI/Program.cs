using DataAccess.Concrete;
using Entity.Concrete;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// 1. MVC Controller ve View desteðini ekle
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

// 2. Veritabaný ve Identity (Kimlik) Servislerini Entegre Et
// Bu blok, hocanýn istediði o "Kimlik Yönetimi" motorunun kalbidir.
builder.Services.AddDbContext<Context>();

builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    // Þifre politikalarýný isteðe göre buradan gevþetebilirsin (Sunumda kolaylýk saðlar)
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<Context>()
.AddDefaultTokenProviders();

// 3. Cookie (Oturum) Ayarlarýný Yapýlandýr
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login/";
    options.LogoutPath = "/Auth/LogOut/";
    options.AccessDeniedPath = "/Auth/Login/";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // Oturum 60 dk açýk kalýr
});

// 4. HttpClient servisini ekle
builder.Services.AddHttpClient();

var app = builder.Build();

// 5. HTTP Ýstek Hattýný Yapýlandýr
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ÖNEMLÝ: Authentication (Kimlik Doðrulama) her zaman Authorization'dan önce gelmelidir!
app.UseAuthentication();
app.UseAuthorization();

// 6. Varsayýlan Sayfa Yönlendirmesi
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();