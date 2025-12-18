using AdopcionMascotas.Atributos;
using AdopcionMascotas.Helpers;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models;
using AdopcionMascotas.Repositorios;
using AdopcionMascotas.Repositorios.Seguridad;
using AdopcionMascotas.Servicios;
using AdopcionMascotas.Servicios.Seguridad;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Localization;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// ======================
// 1) Servicios (DI)
// ======================
builder.Services.AddTransient<IDbConnection>(sp =>
	new OracleConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

// Límites formularios
builder.Services.Configure<FormOptions>(options => { options.ValueCountLimit = 10000; });

// MVC / Razor / Localización
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews()
	.AddViewLocalization()
	.AddDataAnnotationsLocalization();

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<CifradoService>();
builder.Services.AddScoped<AutenticacionService>();
builder.Services.AddTransient<ICorreoService, ServicioCorreo>();
builder.Services.AddTransient<IAutorizacionService, AutorizacionService>();
builder.Services.AddScoped<FiltroPermisoRutaInterno>();
builder.Services.AddTransient<DescubridorRutasService>();
builder.Services.AddTransient<GeneradorPermisosService>();
builder.Services.AddScoped<RutaPermisoService>();
builder.Services.AddTransient<IRepositorioRol, RepositorioRol>();
builder.Services.AddTransient<IRepositorioPermiso, RepositorioPermiso>();
builder.Services.AddTransient<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddTransient<IRepositorioRutaPermiso, RepositorioRutaPermiso>();
builder.Services.AddTransient<IRepositorioConfiguracion, RepositorioConfiguracion>();
builder.Services.AddTransient<IRepositorioReporteInconveniente, RepositorioReporteInconveniente>();
builder.Services.AddTransient<IRepositorioTokenRecuperacion, RepositorioTokenRecuperacion>();
builder.Services.AddTransient<IRepositorioRecuperacion, RepositorioRecuperacion>();
builder.Services.AddTransient<IRepositorioRateRecuperacion, RepositorioRateRecuperacion>();
builder.Services.AddTransient<IRepositorioMascota, RepositorioMascota>();
builder.Services.AddTransient<IRepositorioAdopcion, RepositorioAdopcion>();
builder.Services.AddScoped<IRepositorioRefugio, RepositorioRefugio>();
builder.Services.AddTransient<IRepositorioHistoriaExito, RepositorioHistoriaExito>();
builder.Services.AddTransient<IRepositorioNotificacion, RepositorioNotificacion>();
builder.Services.AddTransient<IRepositorioVoluntario, RepositorioVoluntario>();
builder.Services.Configure<SeguridadCorreoOptions>(builder.Configuration.GetSection("SeguridadCorreo"));
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Rate limit helper
builder.Services.AddScoped<RateRecuperacionHelper>(sp =>
{
	var repo = sp.GetRequiredService<IRepositorioRateRecuperacion>();
	var logger = sp.GetRequiredService<ILogger<RateRecuperacionHelper>>();
	return new RateRecuperacionHelper(repo, logger, maxPorCorreo24h: 3, maxPorIp24h: 5);
});

// Culturas
var supportedCultures = new[] { new CultureInfo("es-GT"), new CultureInfo("en-US") };
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
	options.DefaultRequestCulture = new RequestCulture("es-GT");
	options.SupportedCultures = supportedCultures;
	options.SupportedUICultures = supportedCultures;
	options.RequestCultureProviders = new IRequestCultureProvider[]
	{
		new CookieRequestCultureProvider(),
		new QueryStringRequestCultureProvider(),
		new AcceptLanguageHeaderRequestCultureProvider()
	};
});

// 🔐 AUTENTICACIÓN (va ANTES de Build)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(opciones =>
	{
		opciones.LoginPath = "/Login/Index";
		opciones.AccessDeniedPath = "/Login/AccesoDenegado";
		opciones.ReturnUrlParameter = "returnUrl";
		// (Opcional) anti-loop si ya estás en /Login
		opciones.Events.OnRedirectToLogin = context =>
		{
			if (context.Request.Path.StartsWithSegments("/Login"))
			{
				context.Response.StatusCode = StatusCodes.Status401Unauthorized;
				return Task.CompletedTask;
			}
			context.Response.Redirect(context.RedirectUri);
			return Task.CompletedTask;
		};
	});

// Fija cultura por defecto del hilo (servidor)
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-GT");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("es-GT");

// ======================
// 2) Build
// ======================
var app = builder.Build();

// ======================
// 3) Middleware (pipeline)
// ======================
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Localización (aplica las culturas configuradas)
app.UseRequestLocalization();

// Páginas de estado (404, etc.)
app.UseStatusCodePagesWithReExecute("/Error/{0}");

// 🔐 Orden correcto:
app.UseAuthentication();  // SIEMPRE antes de UseAuthorization
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

// Ruta por defecto al sitio público (como pusiste)
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Public}/{action=Index}/{id?}");

app.Run();
