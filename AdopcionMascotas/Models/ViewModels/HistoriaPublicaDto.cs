namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// DTO público para listado/detalle, basado en la vista <c>VW_HISTORIA_PUBLICA</c>.
	/// </summary>
	/// <remarks>
	/// No incluye campos de backoffice/edición ni banderas de eliminación.
	/// </remarks>
	public class HistoriaPublicaDto
	{
		/// <summary>
		/// Identificador de la historia.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre visible de la mascota.
		/// </summary>
		public string NombreMascota { get; set; } = "";

		/// <summary>
		/// Especie visible (Perro/Gato/Otro).
		/// </summary>
		public string Especie { get; set; } = "";

		/// <summary>
		/// Nombre del adoptante (si se consintió su publicación).
		/// </summary>
		public string? AdoptanteNombre { get; set; }

		/// <summary>
		/// Resumen/teaser para listados.
		/// </summary>
		public string? Resumen { get; set; }

		/// <summary>
		/// Relato completo en HTML (contenido público).
		/// </summary>
		public string? RelatoHtml { get; set; }

		/// <summary>
		/// Fecha de adopción formateada (MM/yyyy). Nula si no hay fecha.
		/// </summary>
		public string? FechaAdopcionTexto => FechaAdopcion?.ToString("MM/yyyy");

		/// <summary>
		/// Fecha de adopción (valor crudo).
		/// </summary>
		public DateTime? FechaAdopcion { get; set; }

		/// <summary>
		/// Año de adopción (si está disponible).
		/// </summary>
		public int? Anio { get; set; }

		/// <summary>
		/// URL de la foto “antes” (pública/CDN o relativa).
		/// </summary>
		public string? FotoAntesUrl { get; set; }

		/// <summary>
		/// URL de la foto “después”.
		/// </summary>
		public string? FotoDespuesUrl { get; set; }

		/// <summary>
		/// Slug público para enrutar la historia.
		/// </summary>
		public string? Slug { get; set; }

		/// <summary>
		/// Estado editorial de la historia: BORRADOR | PENDIENTE | PUBLICADA | RECHAZADA.
		/// </summary>
		public string Estado { get; set; } = "PENDIENTE";
	}
}
