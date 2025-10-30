using BibliotecaWeb.Data;
using BibliotecaWeb.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

//  Configuración de conexión
var connectionString = builder.Configuration.GetConnectionString("BibliotecaWebContextConnection")
    ?? throw new InvalidOperationException("Connection string 'BibliotecaWebContextConnection' not found.");

builder.Services.AddDbContext<BibliotecaWebContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

//  Configuración de Identity con roles
builder.Services.AddDefaultIdentity<BibliotecaWebUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<BibliotecaWebContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

//  Configuración del pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

//  Configuración de idioma en español
var supportedCultures = new[] { new CultureInfo("es-MX") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("es-MX"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

//  Inicialización de roles y usuario administrador
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Administrador", "Bibliotecario", "Usuario" };

    foreach (var r in roles)
    {
        if (!await roleMgr.RoleExistsAsync(r))
        {
            await roleMgr.CreateAsync(new IdentityRole(r));
        }
    }

    var userMgr = services.GetRequiredService<UserManager<BibliotecaWebUser>>();
    var adminEmail = "admin@biblioteca.local";
    var admin = await userMgr.FindByEmailAsync(adminEmail);

    if (admin == null)
    {
        admin = new BibliotecaWebUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userMgr.CreateAsync(admin, "Admin#12345");
        if (result.Succeeded)
        {
            await userMgr.AddToRoleAsync(admin, "Administrador");
        }
        else
        {
            // Opcional: loguear errores si lo deseas
        }
    }
}

app.Run();