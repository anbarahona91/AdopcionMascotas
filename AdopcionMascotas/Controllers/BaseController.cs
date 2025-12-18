using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AdopcionMascotas.Controllers
{
	/// <summary>
	/// Controlador base para todos los controladores del sistema.
	/// Carga configuraciones comunes (logo, nombres) y, si hay usuario autenticado, datos del usuario y permisos.
	/// </summary>
	public class BaseController : Controller
	{
		protected readonly IRepositorioConfiguracion _repositorioConfiguracion;
		private readonly IRepositorioUsuario _repositorioUsuario;

		public BaseController(
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioUsuario repositorioUsuario)
		{
			_repositorioConfiguracion = repositorioConfiguracion;
			_repositorioUsuario = repositorioUsuario;
		}

		/// <summary>
		/// Ejecuta antes de cada acción: prepara ViewBags con configuración y, si aplica, datos del usuario.
		/// Versión asíncrona para evitar deadlocks (no usar .Result ni .Wait()).
		/// </summary>
		public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
		{
			// Configuración general
			var config = await _repositorioConfiguracion.ObtenerConfiguracion();

			ViewBag.NombreSistema = string.IsNullOrWhiteSpace(config?.NombreSistema)
				? "Amigos de cuatro patas"
				: config!.NombreSistema;

			ViewBag.FondoLogin = string.IsNullOrWhiteSpace(config?.FondoLoginRuta)
				? "fondo.png"
				: config!.FondoLoginRuta;

			ViewBag.LogoNavbar = string.IsNullOrWhiteSpace(config?.LogoNavbar)
				? "LogoNavBar.png"
				: config!.LogoNavbar;

			// Datos del usuario autenticado (si aplica)
			if (User?.Identity?.IsAuthenticated == true)
			{
				var usuarioLogin = User.Identity?.Name;

				if (!string.IsNullOrWhiteSpace(usuarioLogin))
				{
					var usuarioSistema = await _repositorioUsuario.ObtenerPorUsuario(usuarioLogin);
					if (usuarioSistema != null)
						ViewBag.NombreUsuario = usuarioSistema.Nombre;

					var permisos = await _repositorioUsuario.ObtenerPermisosPorUsuario(usuarioLogin);
					ViewBag.PermisosUsuario = permisos?.ToList() ?? new List<string>();
				}
			}

			await next();
		}

		/// <summary>
		/// Obtiene el usuario autenticado actualmente en el sistema.
		/// </summary>
		protected async Task<Usuario?> ObtenerUsuarioActualAsync()
		{
			if (User?.Identity?.IsAuthenticated != true)
				return null;

			var nombreUsuario = User.Identity?.Name;
			if (string.IsNullOrWhiteSpace(nombreUsuario))
				return null;

			return await _repositorioUsuario.ObtenerPorUsuario(nombreUsuario);
		}
	}
}
