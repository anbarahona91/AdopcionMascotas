using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers;

[Authorize]
public class NotificacionController : BaseController
{
	private readonly IRepositorioNotificacion _repoNoti;
	private readonly IRepositorioUsuario _repoUsuario;
	private readonly ILogger<NotificacionController> _logger;

	public NotificacionController(
		IRepositorioConfiguracion repoConfig,
		IRepositorioUsuario repoUsuario,
		IRepositorioNotificacion repoNoti,
		ILogger<NotificacionController> logger
	) : base(repoConfig, repoUsuario)
	{
		_repoNoti = repoNoti;
		_repoUsuario = repoUsuario;
		_logger = logger;
	}

	// GET: /Notificaciones/MisNotificaciones
	[HttpGet]
	[FiltroPermisoRutaAtribute]
	public async Task<IActionResult> MisNotificaciones()
	{
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		if (user is null) return Unauthorized();

		var lista = await _repoNoti.ListarPendientesPorUsuario(user.Id, top: 20);
		return View(lista);
	}

	// POST: /Notificaciones/Leer/5
	[HttpPost]
	[ProtegidoConPermiso]
	public async Task<IActionResult> Leer(int id)
	{
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		if (user is null) return Unauthorized();

		try
		{
			await _repoNoti.MarcarComoLeida(id);
			return RedirectToAction("MisNotificaciones");
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error al marcar notificación {Id} como leída", id);
			TempData["Error"] = "No se pudo actualizar la notificación.";
			return RedirectToAction("MisNotificaciones");
		}
	}

	// POST: /Notificaciones/CronVencer (opcional: sólo Admin)
	[HttpPost]
	[ProtegidoConPermiso]
	public async Task<IActionResult> CronVencer()
	{
		await _repoNoti.VencerExpiradas();
		TempData["Success"] = "Notificaciones expiradas actualizadas.";
		return RedirectToAction("MisNotificaciones");
	}
}
