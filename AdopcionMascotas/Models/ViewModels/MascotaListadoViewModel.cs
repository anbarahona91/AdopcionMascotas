namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// ViewModel para la pantalla de listado y búsqueda de mascotas.
	/// Contiene filtros, paginación y la colección de resultados a renderizar.
	/// </summary>
	public class MascotaListadoViewModel
	{
		/// <summary>
		/// Registros resultantes de la búsqueda/paginación. Estructura flexible (dinámica) para vistas ligeras.
		/// </summary>
		public IEnumerable<dynamic> Registros { get; set; } = Enumerable.Empty<dynamic>();

		/// <summary>
		/// Texto libre a buscar (por nombre, raza, color, etc. según implementación del repositorio).
		/// </summary>
		public string? Q { get; set; }

		/// <summary>
		/// Filtro por especie (p. ej. <c>PERRO</c>, <c>GATO</c>, <c>OTRO</c>).
		/// </summary>
		public string? Especie { get; set; }

		/// <summary>
		/// Filtro por estado de adopción (p. ej. <c>DISPONIBLE</c>, <c>RESERVADO</c>, <c>EN_PROCESO</c>, <c>ADOPTADO</c>, <c>NO_ADOPTABLE</c>).
		/// </summary>
		public string? EstadoAdopcion { get; set; }

		/// <summary>
		/// Filtro por tamaño (p. ej. <c>PEQUENO</c>, <c>MEDIANO</c>, <c>GRANDE</c>).
		/// </summary>
		public string? Tamano { get; set; }

		/// <summary>
		/// Número de página actual (1-based).
		/// </summary>
		public int Pagina { get; set; } = 1;

		/// <summary>
		/// Cantidad de elementos por página.
		/// </summary>
		public int TamanoPagina { get; set; } = 12;

		/// <summary>
		/// Total de registros que cumplen los filtros (sin paginar).
		/// </summary>
		public int Total { get; set; }

		/// <summary>
		/// Total de páginas, calculado a partir de <see cref="Total"/> y <see cref="TamanoPagina"/>.
		/// </summary>
		public int TotalPaginas => (int)Math.Ceiling((double)Math.Max(1, Total) / Math.Max(1, TamanoPagina));

		/// <summary>
		/// Catálogo de especies para poblar el selector en la UI.
		/// </summary>
		public List<string> Especies { get; set; } = new() { "PERRO", "GATO", "OTRO" };

		/// <summary>
		/// Catálogo de estados de adopción para el selector en la UI.
		/// </summary>
		public List<string> EstadosAdopcion { get; set; } = new() { "DISPONIBLE", "RESERVADO", "EN_PROCESO", "ADOPTADO", "NO_ADOPTABLE" };

		/// <summary>
		/// Catálogo de tamaños para el selector en la UI.
		/// </summary>
		public List<string> Tamanos { get; set; } = new() { "PEQUENO", "MEDIANO", "GRANDE" };
	}
}
