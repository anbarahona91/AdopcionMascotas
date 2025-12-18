using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel para la vista de índice de rutas protegidas, incluyendo filtros y resultados paginados.
	/// </summary>
	public class RutaPermisoIndexViewModel
	{
		/// <summary>
		/// Lista de rutas registradas con sus permisos asignados.
		/// </summary>
		public List<RutaPermisoViewModel> Rutas { get; set; } = new();

		/// <summary>
		/// Filtro aplicado por nombre de controlador.
		/// </summary>
		public string? FiltroControlador { get; set; }

		/// <summary>
		/// Filtro aplicado por nombre de acción.
		/// </summary>
		public string? FiltroAccion { get; set; }

		/// <summary>
		/// Filtro aplicado por nombre del permiso requerido.
		/// </summary>
		public string? FiltroPermiso { get; set; }

		/// <summary>
		/// Lista desplegable de permisos disponibles para utilizar en el filtro.
		/// </summary>
		public List<SelectListItem> PermisosDisponibles { get; set; } = new();
	}
}
