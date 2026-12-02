using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NLog.Web;
using NLog;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Helpers;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.Seguridad;

// NLog se configura en nlog.config. Este logger captura también los errores que ocurran al arrancar.
var logger = LogManager.Setup()
    .LoadConfigurationFromFile(Path.Combine(AppContext.BaseDirectory, "nlog.config"))
    .GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ---------- Logs con NLog (reemplaza a los logs por defecto) ----------
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    builder.Services.AddControllersWithViews(options =>
    {
        // Todos los POST validan el token antiforgery.
        options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

        // Todas las páginas exigen haber iniciado sesión, salvo las marcadas con [AllowAnonymous] (login).
        options.Filters.Add(new AuthorizeFilter());

        // Mensajes de validación del model binding en español.
        var mensajes = options.ModelBindingMessageProvider;
        mensajes.SetValueMustNotBeNullAccessor(_ => "Este campo es obligatorio.");
        mensajes.SetMissingKeyOrValueAccessor(() => "Este campo es obligatorio.");
        mensajes.SetAttemptedValueIsInvalidAccessor((valor, _) => $"El valor '{valor}' no es válido.");
        mensajes.SetValueIsInvalidAccessor(valor => $"El valor '{valor}' no es válido.");
        mensajes.SetValueMustBeANumberAccessor(campo => $"El campo {campo} debe ser un número.");
    });

    // Las fechas del proyecto no llevan zona horaria (DateTime.Today), así que se guardan
    // como "timestamp without time zone" en PostgreSQL.
    AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

    builder.Services.AddDbContext<TallerContext>(options =>
        options.UseNpgsql(
            builder.Configuration.GetConnectionString("Taller"),
            pg => pg.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));

    // ---------- Usuarios e inicio de sesión (ASP.NET Core Identity) ----------
    builder.Services
        .AddIdentity<Usuario, IdentityRole>(o =>
        {
            o.Password.RequiredLength = 8;
            o.Password.RequireDigit = true;
            o.Password.RequireLowercase = true;
            o.Password.RequireUppercase = false;
            o.Password.RequireNonAlphanumeric = false;

            // 5 intentos fallidos seguidos bloquean la cuenta 5 minutos (protege contra adivinar contraseñas).
            o.Lockout.MaxFailedAccessAttempts = 5;
            o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            o.Lockout.AllowedForNewUsers = true;
        })
        .AddEntityFrameworkStores<TallerContext>()
        .AddDefaultTokenProviders()
        .AddErrorDescriber<ErroresIdentityEs>();

    builder.Services.ConfigureApplicationCookie(o =>
    {
        o.LoginPath = "/Cuenta/Login";
        o.LogoutPath = "/Cuenta/Salir";
        o.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);   // una jornada de trabajo
        o.SlidingExpiration = true;
        o.Cookie.Name = "Electrosoft.Sesion";
        o.Cookie.HttpOnly = true;                   // el JavaScript de la página no puede leer la cookie
        o.Cookie.SameSite = SameSiteMode.Strict;
    });

    // Si un usuario se desactiva o cambia de contraseña, sus sesiones abiertas caducan en 1 minuto.
    builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(1));

    builder.Services.AddScoped<Auditoria>();

    var app = builder.Build();

    // Crea o actualiza las tablas en PostgreSQL, los roles y los datos de ejemplo si la base está vacía.
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<TallerContext>();
        var pendientes = db.Database.GetPendingMigrations().ToList();
        db.Database.Migrate(); // aplica las migraciones pendientes (carpeta Migrations) sin borrar datos
        DatosIniciales.Sembrar(db);

        // Piezas de ejemplo: solo cuando se acaba de crear su tabla.
        if (pendientes.Any(m => m.EndsWith("_Piezas")))
            DatosIniciales.SembrarPiezas(db);

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var rol in Rol.Todos)
        {
            if (!await roles.RoleExistsAsync(rol))
                await roles.CreateAsync(new IdentityRole(rol));
        }
    }

    // Túnel de Cloudflare (Compartir por internet.bat): cloudflared entrega las visitas desde esta misma PC
    // e indica la IP real del visitante en X-Forwarded-For. Solo se acepta esa cabecera cuando la petición
    // llega desde localhost (el propio cloudflared), así nadie de fuera puede falsificarla.
    // Con esto la auditoría registra la IP real y la cuenta inicial no se puede crear a través del túnel.
    var cabecerasProxy = new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
        ForwardLimit = 1
    };
    cabecerasProxy.KnownProxies.Clear();
    cabecerasProxy.KnownProxies.Add(IPAddress.Loopback);
    cabecerasProxy.KnownProxies.Add(IPAddress.IPv6Loopback);
    app.UseForwardedHeaders(cabecerasProxy);

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
        app.UseHttpsRedirection(); // solo fuera de desarrollo: en este equipo la web funciona por http://localhost
    }

    // Cultura fija: formato de moneda ($) y fechas en español.
    var cultura = new CultureInfo("es-MX");
    app.UseRequestLocalization(new RequestLocalizationOptions
    {
        DefaultRequestCulture = new RequestCulture(cultura),
        SupportedCultures = [cultura],
        SupportedUICultures = [cultura]
    });

    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapStaticAssets();

    app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
        .WithStaticAssets();

    logger.Info("Electrosoft iniciado.");
    await app.RunAsync();
}
catch (Exception ex) when (ex.GetType().Name != "HostAbortedException") // esa la usa "dotnet ef" a propósito
{
    logger.Fatal(ex, "Electrosoft se detuvo por un error grave.");
    throw;
}
finally
{
    LogManager.Shutdown();
}
