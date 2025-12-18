namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para representar la vista índice de roles, incluyendo filtros y paginación.
	/// </summary>
	public class RolIndexViewModel
	{
		/// <summary>
		/// Lista de roles encontrados según los filtros aplicados.
		/// </summary>
		public List<RolListadoViewModel> Roles { get; set; } = new();

		/// <summary>
		/// Página actual que se está visualizando.
		/// </summary>
		public int PaginaActual { get; set; }

		/// <summary>
		/// Cantidad total de páginas disponibles para los filtros actuales.
		/// </summary>
		public int TotalPaginas { get; set; }

		/// <summary>
		/// Nombre usado como criterio de búsqueda o filtrado.
		/// </summary>
		public string? FiltroNombre { get; set; }

		/// <summary>
		/// Estado del rol usado como criterio de filtrado (por ejemplo: Activo/Inactivo).
		/// </summary>
		public string? FiltroEstado { get; set; }
	}

	/// <summary>
	/// ViewModel que representa los datos resumidos de un rol para listarlo en la vista de índice.
	/// </summary>
	public class RolListadoViewModel
	{
		/// <summary>
		/// Identificador único del rol.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre del rol.
		/// </summary>
		public string? Nombre { get; set; }

		/// <summary>
		/// Descripción general del propósito o alcance del rol.
		/// </summary>
		public string? Descripcion { get; set; }

		/// <summary>
		/// Estado actual del rol (por ejemplo: Activo, Inactivo).
		/// </summary>
		public int? Estado { get; set; }
	}
}
