namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// ViewModel de formulario para crear/editar/compartir una historia de éxito.
	/// </summary>
	/// <remarks>
	/// Incluye campos de carga de archivos y estado editorial para backoffice.
	/// </remarks>
	public class HistoriaFormularioViewModel
	{
		/// <summary>
		/// Identificador de la historia (solo en edición).
		/// </summary>
		public int? Id { get; set; }

		/// <summary>
		/// Nombre visible de la mascota. Máx. 80 caracteres.
		/// </summary>
		[System.ComponentModel.DataAnnotations.Required]
		[System.ComponentModel.DataAnnotations.StringLength(80)]
		public string NombreMascota { get; set; } = "";

		/// <summary>
		/// Especie de la mascota (Perro/Gato/Otro). Requerido.
		/// </summary>
		[System.ComponentModel.DataAnnotations.Required]
		public string Especie { get; set; } = "Perro";

		/// <summary>
		/// Nombre del adoptante (opcional). Máx. 120 caracteres.
		/// </summary>
		[System.ComponentModel.DataAnnotations.StringLength(120)]
		public string? AdoptanteNombre { get; set; }

		/// <summary>
		/// Resumen corto (teaser). Máx. 400 caracteres.
		/// </summary>
		[System.ComponentModel.DataAnnotations.StringLength(400)]
		public string? Resumen { get; set; }

		/// <summary>
		/// Relato largo en HTML (editor enriquecido).
		/// </summary>
		public string? RelatoHtml { get; set; }

		/// <summary>
		/// Fecha en que ocurrió la adopción (opcional).
		/// </summary>
		[System.ComponentModel.DataAnnotations.Display(Name = "Fecha de adopción")]
		public DateTime? FechaAdopcion { get; set; }

		/// <summary>
		/// Ruta/URL de la foto “antes” (persistida tras subir).
		/// </summary>
		public string? FotoAntesRuta { get; set; }

		/// <summary>
		/// Ruta/URL de la foto “después” (persistida tras subir).
		/// </summary>
		public string? FotoDespuesRuta { get; set; }

		/// <summary>
		/// Archivo a subir para la foto “antes”.
		/// </summary>
		public Microsoft.AspNetCore.Http.IFormFile? FotoAntes { get; set; }

		/// <summary>
		/// Archivo a subir para la foto “después”.
		/// </summary>
		public Microsoft.AspNetCore.Http.IFormFile? FotoDespues { get; set; }

		/// <summary>
		/// Estado editorial (solo backoffice): BORRADOR | PENDIENTE | PUBLICADA | RECHAZADA.
		/// </summary>
		public string Estado { get; set; } = "PENDIENTE";

		/// <summary>
		/// Slug legible opcional para URL pública.
		/// </summary>
		public string? Slug { get; set; }
	}
}
