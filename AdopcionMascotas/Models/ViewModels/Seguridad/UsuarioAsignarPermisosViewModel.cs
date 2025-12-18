namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para mostrar y gestionar los permisos asignables directamente a un usuario.
	/// Incluye información del usuario, lista de permisos disponibles y soporte para paginación.
	/// </summary>
	public class UsuarioAsignarPermisosViewModel
	{
		/// <summary>
		/// Identificador único del usuario al que se le asignarán permisos.
		/// </summary>
		public int IdUsuario { get; set; }

		/// <summary>
		/// Nombre completo del usuario al que se le asignarán los permisos.
		/// </summary>
		public string NombreUsuario { get; set; }

		/// <summary>
		/// Lista de permisos disponibles, indicando si están actualmente asignados al usuario.
		/// </summary>
		public List<PermisoAsignadoUsuarioViewModel> PermisosDisponibles { get; set; } = new();

		/// <summary>
		/// Número de página actual en la vista de paginación de permisos (si aplica).
		/// </summary>
		public int PaginaActual { get; set; }

		/// <summary>
		/// Número total de páginas disponibles en la paginación.
		/// </summary>
		public int TotalPaginas { get; set; }
	}
}
