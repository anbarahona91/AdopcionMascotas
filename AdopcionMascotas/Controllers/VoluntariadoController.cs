using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers;

/// <summary>
/// Formulario público de Voluntariado.
/// </summary>
[Route("voluntariado")]
public class VoluntariadoController : Controller
{
	private readonly IRepositorioVoluntario _repo;
	private readonly ILogger<VoluntariadoController> _logger;

	public VoluntariadoController(IRepositorioVoluntario repo, ILogger<VoluntariadoController> logger)
	{
		_repo = repo;
		_logger = logger;
	}

	// GET /voluntariado
	[HttpGet("")]
	public IActionResult Index() => View("Formulario", new VoluntarioFormularioViewModel());

	// POST /voluntariado
	[HttpPost("")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Index(VoluntarioFormularioViewModel vm)
	{
		if (!ModelState.IsValid) return View("Formulario", vm);

		var entidad = new VoluntarioSolicitud
		{
			NombreCompleto = vm.NombreCompleto.Trim(),
			Correo = vm.Correo.Trim(),
			Telefono = vm.Telefono?.Trim(),
			Departamento = vm.Departamento?.Trim(),
			Municipio = vm.Municipio?.Trim(),
			Disponibilidad = vm.Disponibilidad,
			AreasInteres = vm.AreasInteres,
			Mensaje = vm.Mensaje,
			Estado = EstadoVoluntario.Pendiente,
			CreadoPor = "public"
		};

		var id = await _repo.CrearAsync(entidad);
		_logger.LogInformation("Nueva solicitud de voluntariado #{Id} creada.", id);

		return View("Gracias"); // Vista simple de confirmación
	}
}
