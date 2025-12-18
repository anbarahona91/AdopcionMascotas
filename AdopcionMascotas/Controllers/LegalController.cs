using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Repositorios;
using AdopcionMascotas.Repositorios.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers
{
	[AllowAnonymous]
	public class LegalController : BaseController
	{
		public LegalController(
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioUsuario repositorioUsuario,
			ILogger<LegalController> logger) : base(repositorioConfiguracion, repositorioUsuario)
		{
			
		}
		[HttpGet] public IActionResult Terminos() => View();
		[HttpGet] public IActionResult Privacidad() => View();

		// Si aplicas re-aceptación post-login
		[Authorize]
		[HttpGet] public IActionResult Aceptar() => View();

		[Authorize]
		[HttpPost, ValidateAntiForgeryToken]
		public async Task<IActionResult> Aceptar(string version, [FromServices] IRepositorioUsuario repo)
		{
			var username = User.Identity?.Name!;
			var usuario = await repo.ObtenerPorUsuario(username);
			if (usuario == null) return RedirectToAction("Index", "Login");

			usuario.TerminosAceptados = true;
			usuario.FechaAceptacion = DateTime.UtcNow;
			usuario.VersionTerminos = string.IsNullOrWhiteSpace(version) ? "v1.0" : version;

			await repo.Actualizar(usuario);
			TempData["Success"] = "Gracias por aceptar los términos.";
			return RedirectToAction("Index", "Home");
		}
	}
}
