namespace AdopcionMascotas.Models
{
	/// <summary>
	/// Representa un inconveniente reportado por un usuario del sistema .
	/// </summary>
	public class ReporteInconveniente
	{
		/// <summary>
		/// Identificador único del reporte.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre del usuario que envió el reporte.
		/// </summary>
		public string? Nombre { get; set; }

		/// <summary>
		/// Correo electrónico del usuario.
		/// </summary>
		public string? Correo { get; set; }

		/// <summary>
		/// Categoría del inconveniente (Error del sistema, Sugerencia, Problema visual, etc.).
		/// </summary>
		public string? Categoria { get; set; }

		/// <summary>
		/// Descripción detallada del problema o sugerencia ingresada por el usuario.
		/// </summary>
		public string? Descripcion { get; set; }

		/// <summary>
		/// URL de la vista del sistema donde ocurrió el inconveniente.
		/// </summary>
		public string? UrlVista { get; set; }

		/// <summary>
		/// Fecha y hora en que se envió el reporte.
		/// </summary>
		public DateTime FechaReporte { get; set; }

		/// <summary>
		/// Estado del reporte (Pendiente, En revisión, Resuelto).
		/// </summary>
		public string? Estado { get; set; }

		/// <summary>
		/// Comentario o respuesta del equipo de soporte asignado al caso.
		/// </summary>
		public string? Respuesta { get; set; }

		/// <summary>
		/// Indica si el reporte fue enviado de forma anónima (true = sí, false = no).
		/// </summary>
		public bool EsAnonimo { get; set; }
	}
}
