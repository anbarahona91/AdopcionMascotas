using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers
{
	/// <summary>
	/// Controlador responsable de gestionar errores del sistema, como páginas no encontradas (404) o acceso denegado (403).
	/// Utiliza las configuraciones generales y los permisos del usuario para mantener coherencia visual.
	/// </summary>
	public class ErrorController : BaseController
	{
		/// <summary>
		/// Constructor del <see cref="ErrorController"/>. Inicializa las dependencias necesarias para mostrar vistas de error personalizadas.
		/// </summary>
		/// <param name="repositorioConfiguracion">Repositorio que proporciona configuraciones generales del sistema.</param>
		/// <param name="repositorioUsuario">Repositorio para consultar información del usuario autenticado, usado por el <see cref="BaseController"/>.</param>
		public ErrorController(
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioUsuario repositorioUsuario) : base(repositorioConfiguracion, repositorioUsuario)
		{
		}

		/// <summary>
		/// Maneja errores con códigos como 404, 403, etc.
		/// </summary>
		/// <param name="code">Código de estado HTTP</param>
		/// <returns>Vista personalizada según el código</returns>
		[Route("Error/{code}")]
		public IActionResult Codigo(int code)
		{
			if (code == 404)
			{
				return View("NoEncontrado"); // Usa la vista mejorada
			}

			// Para otros códigos, puedes tener más vistas o mostrar una genérica
			return View("Error");
		}
	}
}
