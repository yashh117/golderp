using GoldAppV2.Infrastructure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;  // ← ADD THIS

var builder = WebApplication.CreateBuilder(args);

// Hosts such as Render tell the app which port to listen on through $PORT.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddControllersWithViews();

// DemoMode = true → in-memory sample data, no SQL Server needed (resets on restart).
if (builder.Configuration.GetValue<bool>("DemoMode"))
{
    builder.Services.AddSingleton<GoldRepository>(new DemoGoldRepository());
    builder.Services.AddSingleton<MessageService>(new DemoMessageService(builder.Configuration));
}
else
{
    var connStr = builder.Configuration.GetConnectionString("GoldAppDb")
        ?? throw new InvalidOperationException("Connection string 'GoldAppDb' not found.");

    builder.Services.AddSingleton(new GoldRepository(connStr));
    builder.Services.AddSingleton(new MessageService(connStr, builder.Configuration));
}
builder.Services.AddSingleton<ImageService>();

// ── FIX: Persist Data Protection keys to disk ────
//    Without this, keys are lost on every app restart → everyone gets logged out
var keysFolder = Path.Combine(builder.Environment.ContentRootPath, "DataProtectionKeys");
Directory.CreateDirectory(keysFolder);

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder))
    .SetApplicationName("GoldAppV2");
// ─────────────────────────────────────────────────

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.LoginPath = "/Account/Login";
        opt.ExpireTimeSpan = TimeSpan.FromHours(8);
        opt.SlidingExpiration = true;
        opt.Cookie.HttpOnly = true;                              // ← ADD
        opt.Cookie.IsEssential = true;                           // ← ADD
        opt.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // ← ADD (works on both http/https)
    });

builder.Services.AddSession();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

var webRoot = app.Environment.WebRootPath
    ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot");
var uploadsPath = Path.Combine(webRoot, "uploads", "buyrecords");
Directory.CreateDirectory(uploadsPath);

app.Run();