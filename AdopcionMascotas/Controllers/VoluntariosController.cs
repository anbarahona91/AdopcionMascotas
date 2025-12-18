using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers;

/// <summary>
/// Bandeja de solicitudes de voluntariado para Admin y Refugio.
/// </summary>
[Route("admin/voluntariado")]
public class VoluntariosController : BaseController
{
	private readonly IRepositorioVoluntario _repo;
	private readonly IRepositorioUsuario _repoUsuario;
	private readonly ILogger<VoluntariosController> _logger;

	public VoluntariosController(
		IRepositorioVoluntario repo,
		IRepositorioConfiguracion repoConfig,
		IRepositorioUsuario repoUsuario,
		ILogger<VoluntariosController> logger
	) : base(repoConfig, repoUsuario)
	{
		_repo = repo;
		_repoUsuario = repoUsuario;
		_logger = logger;
	}

	// GET admin/voluntariado
	[HttpGet("")]
	[FiltroPermisoRutaAtribute]
	public async Task<IActionResult> Index([FromQuery] VoluntarioFiltroViewModel filtro)
	{
		int? idRefugio = filtro.IdRefugio;

		if (User.IsInRole("Refugio"))
		{
			var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
			if (user?.IdRefugio != null) idRefugio = user.IdRefugio;
		}

		var (items, total) = await _repo.BuscarPaginadoAsync(
			filtro.Q, filtro.Estado, idRefugio, filtro.Pagina, filtro.TamPagina);

		var vm = new VoluntarioListadoViewModel { Items = items, Total = total, Filtro = filtro };
		return View("Index", vm);
	}

	// GET admin/voluntariado/detalle/5
	[HttpGet("detalle/{id:int}")]
	public async Task<IActionResult> Detalle(int id)
	{
		var e = await _repo.ObtenerPorIdAsync(id);
		if (e == null) return NotFound();
		return View("Detalle", e);
	}

	// POST admin/voluntariado/estado
	[HttpPost("estado")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> CambiarEstado(int id, EstadoVoluntario estado)
	{
		var ok = await _repo.ActualizarEstadoAsync(id, estado, User.Identity!.Name!);
		TempData["Msg"] = ok ? "Estado actualizado." : "No se pudo actualizar.";
		return RedirectToAction(nameof(Detalle), new { id });
	}

	// POST admin/voluntariado/asignar
	[HttpPost("asignar")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> AsignarRefugio(int id, int? idRefugio)
	{
		var ok = await _repo.AsignarRefugioAsync(id, idRefugio, User.Identity!.Name!);
		TempData["Msg"] = ok ? "Asignación actualizada." : "No se pudo asignar.";
		return RedirectToAction(nameof(Detalle), new { id });
	}

	// POST admin/voluntariado/archivar/5
	[HttpPost("archivar/{id:int}")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Archivar(int id)
	{
		var ok = await _repo.ArchivarAsync(id, User.Identity!.Name!);
		TempData["Msg"] = ok ? "Solicitud archivada." : "No se pudo archivar.";
		return RedirectToAction(nameof(Index));
	}
}
