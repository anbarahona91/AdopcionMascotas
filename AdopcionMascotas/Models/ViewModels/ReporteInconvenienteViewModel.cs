using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// Modelo de vista para capturar y enviar reportes de inconvenientes o sugerencias dentro del sistema.
	/// Permite a los usuarios describir el problema, adjuntar archivos y optar por el envío anónimo.
	/// </summary>
	public class ReporteInconvenienteViewModel
	{
		/// <summary>
		/// Nombre del usuario que reporta el inconveniente.
		/// Este campo puede ser ignorado si se envía como anónimo.
		/// </summary>
		[Display(Name = "Nombre")]
		public string? Nombre { get; set; }

		/// <summary>
		/// Correo electrónico del usuario que reporta.
		/// Puede usarse para contacto posterior o seguimiento, si no es anónimo.
		/// </summary>
		[EmailAddress]
		[Display(Name = "Correo electrónico")]
		public string? Correo { get; set; }

		/// <summary>
		/// Categoría del inconveniente (por ejemplo: Error técnico, Sugerencia, Consulta).
		/// Es un campo requerido para clasificar el tipo de reporte.
		/// </summary>
		[Required(ErrorMessage = "Debe seleccionar una categoría.")]
		[Display(Name = "Categoría del inconveniente")]
		public string? Categoria { get; set; }

		/// <summary>
		/// Descripción detallada del problema o sugerencia reportada.
		/// Campo requerido que permite contextualizar el inconveniente.
		/// </summary>
		[Required(ErrorMessage = "Debe ingresar una descripción.")]
		[Display(Name = "Descripción del problema")]
		public string? Descripcion { get; set; }

		/// <summary>
		/// Archivo opcional que el usuario puede adjuntar (captura de pantalla, documento, etc.).
		/// </summary>
		[Display(Name = "Archivo adjunto")]
		public IFormFile? ArchivoAdjunto { get; set; }

		/// <summary>
		/// Indica si el reporte se envía de forma anónima (sin nombre ni correo).
		/// </summary>
		[Display(Name = "Enviar de forma anónima")]
		public bool EsAnonimo { get; set; }

		/// <summary>
		/// URL de la vista o página desde la cual se generó el reporte, útil para depuración.
		/// </summary>
		public string? UrlVista { get; set; }

		/// <summary>
		/// Validación condicional para Nombre y Correo si el reporte no es anónimo.
		/// </summary>
		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
		{
			if (!EsAnonimo)
			{
				if (string.IsNullOrWhiteSpace(Nombre))
					yield return new ValidationResult("Debe ingresar su nombre.", new[] { nameof(Nombre) });

				if (string.IsNullOrWhiteSpace(Correo))
					yield return new ValidationResult("Debe ingresar su correo electrónico.", new[] { nameof(Correo) });
			}

			// Corrige validación incorrecta de adjunto si algún framework lo interpreta como requerido
			if (ArchivoAdjunto != null && ArchivoAdjunto.Length == 0)
			{
				yield return new ValidationResult("El archivo adjunto no puede estar vacío.", new[] { nameof(ArchivoAdjunto) });
			}
		}
	}
}
