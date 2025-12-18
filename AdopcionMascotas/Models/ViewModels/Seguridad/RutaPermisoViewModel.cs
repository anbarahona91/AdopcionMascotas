using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para representar y administrar una ruta protegida del sistema,
	/// incluyendo su controlador, acción y permiso requerido.
	/// </summary>
	public class RutaPermisoViewModel
	{
		/// <summary>
		/// Identificador único de la ruta en la base de datos (opcional para creación).
		/// </summary>
		public int? Id { get; set; }

		/// <summary>
		/// Nombre del controlador asociado a la ruta.
		/// </summary>
		public string Controlador { get; set; } = string.Empty;

		/// <summary>
		/// Nombre de la acción asociada a la ruta.
		/// </summary>
		public string Accion { get; set; } = string.Empty;

		/// <summary>
		/// Permiso requerido para acceder a esta ruta.
		/// </summary>
		public string PermisoRequerido { get; set; }

		/// <summary>
		/// Usuario que registró la ruta en el sistema.
		/// </summary>
		public string CreadoPor { get; set; }

		/// <summary>
		/// Fecha en la que se registró la ruta protegida.
		/// </summary>
		public DateTime? FechaRegistro { get; set; }

		/// <summary>
		/// Lista desplegable de permisos disponibles para asignación.
		/// </summary>
		public List<SelectListItem> PermisosDisponibles { get; set; } = new();
	}
}
