namespace AdopcionMascotas.Models
{
	/// <summary>
	/// Entidad de persistencia para Historias de Éxito (antes/después) de adopciones.
	/// </summary>
	/// <remarks>
	/// Mapeada a la tabla <c>HISTORIA_EXITO</c>. Incluye datos editoriales, multimedia y auditoría.
	/// </remarks>
	public class HistoriaExito
	{
		/// <summary>
		/// Identificador único de la historia (PK).
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// FK opcional a la mascota vinculada (<c>MASCOTA.ID_MASCOTA</c>).
		/// </summary>
		public int? MascotaId { get; set; }

		/// <summary>
		/// Nombre visible de la mascota en la historia pública.
		/// </summary>
		public string NombreMascota { get; set; } = "";

		/// <summary>
		/// Especie de la mascota (p. ej., Perro, Gato, Otro). Útil para filtros.
		/// </summary>
		public string Especie { get; set; } = "Perro";

		/// <summary>
		/// Nombre del adoptante (opcional). Considerar consentimiento para su publicación.
		/// </summary>
		public string? AdoptanteNombre { get; set; }

		/// <summary>
		/// Resumen corto (teaser) para listados y tarjetas.
		/// </summary>
		public string? Resumen { get; set; }

		/// <summary>
		/// Relato largo en HTML (contenido enriquecido para la página de detalle).
		/// </summary>
		public string? RelatoHtml { get; set; }

		/// <summary>
		/// Fecha en que ocurrió la adopción (si se conoce).
		/// </summary>
		public DateTime? FechaAdopcion { get; set; }

		/// <summary>
		/// Año de adopción (puede materializarse o calcularse desde <see cref="FechaAdopcion"/>).
		/// </summary>
		public int? Anio { get; set; }

		/// <summary>
		/// Ruta/URL de la foto “antes” (generalmente bajo /uploads/…).
		/// </summary>
		public string? FotoAntesRuta { get; set; }

		/// <summary>
		/// Ruta/URL de la foto “después”.
		/// </summary>
		public string? FotoDespuesRuta { get; set; }

		/// <summary>
		/// Estado editorial de la historia: BORRADOR | PENDIENTE | PUBLICADA | RECHAZADA.
		/// </summary>
		public string Estado { get; set; } = "PENDIENTE";

		/// <summary>
		/// Slug legible para URL pública (único si se usa), p. ej. <c>/historias/mi-perrito-feliz</c>.
		/// </summary>
		public string? Slug { get; set; }

		/// <summary>
		/// Fecha/hora en que la historia se publica.
		/// </summary>
		public DateTime? FechaPublicacion { get; set; }

		/// <summary>
		/// Usuario que creó el registro (auditoría).
		/// </summary>
		public string? CreadoPor { get; set; }

		/// <summary>
		/// Fecha de creación (auditoría).
		/// </summary>
		public DateTime CreadoEn { get; set; }

		/// <summary>
		/// Último usuario que modificó el registro (auditoría).
		/// </summary>
		public string? ModificadoPor { get; set; }

		/// <summary>
		/// Fecha de última modificación (auditoría).
		/// </summary>
		public DateTime? ModificadoEn { get; set; }

		/// <summary>
		/// Indicador de soft delete: 'S' = Eliminado, 'N' = Vigente.
		/// </summary>
		public string Eliminado { get; set; } = "N";
	}
}
