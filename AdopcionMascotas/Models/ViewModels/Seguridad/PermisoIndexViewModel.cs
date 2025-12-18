namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para representar la vista de índice de permisos,
	/// incluyendo filtros, paginación y la lista de permisos encontrados.
	/// </summary>
	public class PermisoIndexViewModel
	{
		/// <summary>
		/// Lista de permisos encontrados que se mostrarán en la tabla.
		/// </summary>
		public List<PermisoListadoViewModel> Permisos { get; set; } = new();

		/// <summary>
		/// Número de página actual en la paginación.
		/// </summary>
		public int PaginaActual { get; set; }

		/// <summary>
		/// Número total de páginas disponibles para el conjunto de resultados.
		/// </summary>
		public int TotalPaginas { get; set; }

		/// <summary>
		/// Texto utilizado como filtro por nombre de permiso.
		/// </summary>
		public string? FiltroNombre { get; set; }
	}

	/// <summary>
	/// ViewModel que representa un permiso individual dentro del listado de la vista de índice.
	/// </summary>
	public class PermisoListadoViewModel
	{
		/// <summary>
		/// Identificador único del permiso.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre del permiso.
		/// </summary>
		public string? Nombre { get; set; }

		/// <summary>
		/// Descripción breve del permiso.
		/// </summary>
		public string? Descripcion { get; set; }

		/// <summary>
		/// Estado del Permiso (Ej: Activo, Inactivo).
		/// </summary>
		public int? Estado { get; set; }

		/// <summary>
		/// Fecha en la que el permiso fue creado.
		/// </summary>
		public DateTime? FechaCreacion { get; set; }
	}
}
