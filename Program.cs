using Control_Almuerzos.Data;
using Control_Almuerzos.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IExcelService, ExcelService>();
builder.Services.AddDistributedMemoryCache();

// El servidor publicado actualmente se consume por HTTP.
// Por eso las cookies NO pueden marcarse siempre como Secure: el navegador no las
// devolvería y el POST del Login fallaría antes de llegar al controlador por el
// token antifalsificación. Cuando se publique con un certificado HTTPS, basta con
// cambiar Security:ForceHttps a true en appsettings.json.
var forceHttps = builder.Configuration.GetValue<bool>("Security:ForceHttps");
var cookieSecurePolicy = forceHttps
    ? CookieSecurePolicy.Always
    : CookieSecurePolicy.SameAsRequest;

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(4);
    options.Cookie.Name = "ControlAlmuerzos.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = cookieSecurePolicy;
});

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "ControlAlmuerzos.AntiForgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = cookieSecurePolicy;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(4);
        options.SlidingExpiration = true;

        options.Cookie.Name = "ControlAlmuerzos.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = cookieSecurePolicy;
    });

var app = builder.Build();

// Actualización automática e idempotente del esquema. No elimina datos.
try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DatabaseSchemaUpdater.ActualizarAsync(db);
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "No fue posible aplicar automáticamente la actualización del esquema de ControlAlmuerzos.");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    // HSTS solo tiene sentido si el sitio realmente está publicado por HTTPS.
    if (forceHttps)
    {
        app.UseHsts();
    }
}

// IMPORTANTE: no forzar una redirección HTTPS mientras el sitio se publique con
// una URL http://... Si luego se instala certificado, activar ForceHttps.
if (forceHttps)
{
    app.UseHttpsRedirection();
}

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    await next();
});

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
