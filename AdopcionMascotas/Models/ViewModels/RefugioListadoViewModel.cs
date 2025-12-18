namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// ViewModel para búsqueda filtrada y paginación del índice de refugios en backoffice.
	/// Contiene criterios de consulta, parámetros de paginación y el resultado (items + total).
	/// </summary>
	public class RefugioBuscarViewModel
	{
		/// <summary>
		/// Texto libre de búsqueda (aplicado típicamente a Nombre/Alias/Email).
		/// </summary>
		public string? Q { get; set; }

		/// <summary>
		/// Filtro por estado del refugio: ACTIVO / INACTIVO / TODOS.
		/// </summary>
		public string? Estado { get; set; }  // ACTIVO/INACTIVO/TODOS

		/// <summary>
		/// Número de página (1-based). Valor por defecto: 1.
		/// </summary>
		public int Pagina { get; set; } = 1;

		/// <summary>
		/// Tamaño de página (registros por página). Valor por defecto: 12.
		/// </summary>
		public int TamanoPagina { get; set; } = 12;

		/// <summary>
		/// Colección de elementos resumidos a mostrar en el listado.
		/// </summary>
		public IEnumerable<RefugioListadoViewModel> Items { get; set; } = Enumerable.Empty<RefugioListadoViewModel>();

		/// <summary>
		/// Total de registros que cumplen los criterios (sin paginar).
		/// </summary>
		public int Total { get; set; }
	}

	/// <summary>
	/// Item de listado (resumen) para mostrar un refugio en resultados de búsqueda.
	/// Diseñado para tablas/cards: datos clave y metadatos mínimos.
	/// </summary>
	public class RefugioListadoViewModel
	{
		/// <summary>Identificador del refugio.</summary>
		public int Id { get; set; }

		/// <summary>Nombre oficial del refugio.</summary>
		public string Nombre { get; set; } = "";

		/// <summary>Alias público o nombre corto (si existe).</summary>
		public string? AliasPublico { get; set; }

		/// <summary>Estado del registro (ACTIVO/INACTIVO).</summary>
		public string Estado { get; set; } = "ACTIVO";

		/// <summary>Teléfono de contacto (opcional).</summary>
		public string? Telefono { get; set; }

		/// <summary>Correo electrónico de contacto (opcional).</summary>
		public string? Email { get; set; }

		/// <summary>Ruta/URL del logotipo para mostrar en miniatura (opcional).</summary>
		public string? LogoRuta { get; set; }

		/// <summary>Capacidad estimada de animales que puede albergar (opcional).</summary>
		public int? CapacidadAnimal { get; set; }

		/// <summary>Fecha/hora de creación del registro (para orden/etiquetas).</summary>
		public DateTime FechaCrea { get; set; }
	}
}
