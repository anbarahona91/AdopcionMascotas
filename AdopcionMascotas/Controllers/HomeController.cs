using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AdopcionMascotas.Controllers;

/// <summary>
/// Controlador principal que maneja la página de inicio y errores del sistema.
/// </summary>
public class HomeController : BaseController
{

	private readonly ILogger<HomeController> _logger;
	private readonly IRepositorioUsuario _repoUsuario;
	private readonly IRepositorioMascota? _repoMascota;
	private readonly IRepositorioAdopcion? _repoAdopcion;
	private readonly IRepositorioNotificacion? _repoNotificacion;

	/// <summary>
	/// Constructor del controlador HomeController.
	/// </summary>
	/// <param name="repositorioConfiguracion"></param>
	/// <param name="repositorioUsuario"></param>
	/// <param name="logger"></param>
	public HomeController(
		IRepositorioConfiguracion repositorioConfiguracion,
		IRepositorioUsuario repositorioUsuario,
		IRepositorioMascota? repoMascota,
		IRepositorioAdopcion? repoAdopcion,
		IRepositorioNotificacion? repoNotificacion,
		ILogger<HomeController> logger) : base(repositorioConfiguracion, repositorioUsuario)
	{

		_logger = logger;
		_repoUsuario = repositorioUsuario;
		_repoMascota = repoMascota;
		_repoAdopcion = repoAdopcion;
		_repoNotificacion = repoNotificacion;
	}

	/// <summary>
	/// Página principal del Dashboard que muestra estadísticas y alertas del sistema.
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[FiltroPermisoRutaAtribute]
	public async Task<IActionResult> Index()
	{
		// 1) Usuario y roles
		var username = User.Identity?.Name ?? string.Empty;
		var usuario = await _repoUsuario.ObtenerPorUsuario(username);
		var roles = usuario != null
			? (await _repoUsuario.ObtenerRoles(usuario.Id)).Select(r => r.Nombre).ToList()
			: new List<string>();

		var rolPrincipal = roles.Contains("ADMINISTRADOR") ? "ADMINISTRADOR"
						: roles.Contains("REFUGIO") ? "REFUGIO"
						: roles.Contains("ADOPTANTE") ? "ADOPTANTE"
						: "Usuario";

		ViewBag.NombreUsuario = usuario?.Nombre ?? username;
		ViewBag.RolUsuario = rolPrincipal;

		// 2) Métricas por rol (intenta cargar; si no hay repos, usa 0)
		try
		{
			switch (rolPrincipal)
			{
				case "ADMINISTRADOR":
					ViewBag.TotalUsuarios = await _repoUsuario.ContarUsuarios();
					ViewBag.MascotasActivas = _repoMascota != null ? await _repoMascota.ContarActivas() : 0;
					ViewBag.AdopcionesTotales = _repoAdopcion != null ? await _repoAdopcion.ContarFinalizadas() : 0;
					ViewBag.AlertasSistema = _repoNotificacion != null ? await _repoNotificacion.ContarPendientesGlobal() : 0;
					break;

				case "REFUGIO":
					ViewBag.MascotasDisponibles = _repoMascota != null ? await _repoMascota.ContarDisponiblesPorRefugio(usuario!.Id) : 0;
					ViewBag.SolicitudesPendientes = _repoAdopcion != null ? await _repoAdopcion.ContarPendientesPorRefugio(usuario!.Id) : 0;
					ViewBag.AdopcionesFinalizadas = _repoAdopcion != null ? await _repoAdopcion.ContarFinalizadasPorRefugio(usuario!.Id) : 0;
					ViewBag.AlertasRefugio = _repoNotificacion != null ? await _repoNotificacion.ContarPendientesPorUsuario(usuario!.Id) : 0;
					break;

				case "ADOPTANTE":
					ViewBag.Seguimientos = _repoNotificacion != null ? await _repoNotificacion.ContarSeguimientosPorUsuario(usuario!.Id) : 0;
					break;
			}
		}
		catch (Exception ex)
		{
			_logger.LogWarning(ex, "No se pudieron cargar métricas de dashboard.");
		}

		return View();
	}

	/// <summary>
	/// Página personalizada para mostrar errores 500 del servidor.
	/// </summary>
	public IActionResult NoEncontrado()
	{
		return View();
	}

	/// <summary>
	/// Página de error general que captura excepciones no manejadas.
	/// </summary>
	/// <returns></returns>
	[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
