using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// ViewModel para alta/edición de una mascota en el sistema de adopciones.
	/// Incluye validaciones de datos y catálogos para poblar selects en la UI.
	/// </summary>
	public class MascotaFormularioViewModel
	{
		/// <summary>
		/// Identificador interno de la mascota (nulo en creación).
		/// </summary>
		public int? IdMascota { get; set; }

		/// <summary>
		/// Nombre de la mascota. Longitud máxima: 80 caracteres.
		/// </summary>
		[Required, StringLength(80)]
		public string Nombre { get; set; } = "";

		/// <summary>
		/// Especie: <c>PERRO</c>, <c>GATO</c> u <c>OTRO</c>. Longitud máxima: 20.
		/// </summary>
		[Required, StringLength(20)]
		public string Especie { get; set; } = "PERRO"; // PERRO, GATO, OTRO

		/// <summary>
		/// Raza/breed (opcional). Longitud máxima: 80.
		/// </summary>
		[StringLength(80)]
		public string? Raza { get; set; }

		/// <summary>
		/// Sexo biológico: <c>M</c> (macho) o <c>F</c> (hembra).
		/// </summary>
		[Required, RegularExpression("^[MF]$")]
		public string Sexo { get; set; } = "M"; // M/F

		/// <summary>
		/// Tamaño: <c>PEQUENO</c>, <c>MEDIANO</c> o <c>GRANDE</c>. Longitud máx.: 10.
		/// </summary>
		[Required, StringLength(10)]
		public string Tamano { get; set; } = "MEDIANO"; // PEQUENO, MEDIANO, GRANDE

		/// <summary>
		/// Color (opcional). Longitud máxima: 40.
		/// </summary>
		[StringLength(40)]
		public string? Color { get; set; }

		/// <summary>
		/// Peso en kilogramos. Rango permitido: 0–999.99.
		/// </summary>
		[Range(0, 999.99)]
		public decimal? PesoKg { get; set; }

		/// <summary>
		/// Edad en meses. Rango permitido: 0–600.
		/// </summary>
		[Range(0, 600)]
		public int EdadMeses { get; set; } = 0;

		/// <summary>
		/// Fecha de ingreso al refugio/centro. Formato de fecha.
		/// </summary>
		[DataType(DataType.Date)]
		public DateTime FechaIngreso { get; set; } = DateTime.Today;

		/// <summary>
		/// Indica si está esterilizado: <c>S</c> (sí) / <c>N</c> (no).
		/// </summary>
		[Required, RegularExpression("^[SN]$")]
		public string Esterilizado { get; set; } = "N";

		/// <summary>
		/// Indica si está vacunado: <c>S</c> / <c>N</c>.
		/// </summary>
		[Required, RegularExpression("^[SN]$")]
		public string Vacunado { get; set; } = "N";

		/// <summary>
		/// Indica si está desparasitado: <c>S</c> / <c>N</c>.
		/// </summary>
		[Required, RegularExpression("^[SN]$")]
		public string Desparasitado { get; set; } = "N";

		/// <summary>
		/// Número de microchip (opcional). Longitud máxima: 30.
		/// </summary>
		[StringLength(30)]
		public string? Microchip { get; set; }

		/// <summary>
		/// Estado del proceso de adopción:
		/// <c>DISPONIBLE</c>, <c>RESERVADO</c>, <c>EN_PROCESO</c>, <c>ADOPTADO</c>, <c>NO_ADOPTABLE</c>.
		/// </summary>
		[Required, StringLength(20)]
		public string EstadoAdopcion { get; set; } = "DISPONIBLE";

		/// <summary>
		/// Descriptores de temperamento (opcional), p. ej.: sociable, tranquilo. Máx. 100.
		/// </summary>
		[StringLength(100)]
		public string? Temperamento { get; set; }

		/// <summary>
		/// Descripción libre de la mascota (historia, cuidados, observaciones).
		/// </summary>
		public string? Descripcion { get; set; }

		/// <summary>
		/// URL de la foto principal (opcional). Longitud máxima: 300.
		/// </summary>
		[StringLength(300)]
		public string? FotoUrl { get; set; }

		/// <summary>
		/// Permite agregar un archivo de imagen
		/// </summary>
		[Display(Name = "Archivo de imagen")]
		//[MaxFileSize(3 * 1024 * 1024)]                    // 3 MB
		//[AllowedExtensions(new[] { ".jpg", ".jpeg", ".png", ".webp" })]
		public IFormFile? FotoArchivo { get; set; }

		/// <summary>
		/// Marcador de destacado en listados: <c>S</c> / <c>N</c>.
		/// </summary>
		[Required, RegularExpression("^[SN]$")]
		public string Destacado { get; set; } = "N";

		/// <summary>
		/// Ubicación física o sede donde se encuentra la mascota (opcional). Máx. 100.
		/// </summary>
		[StringLength(100)]
		public string? Ubicacion { get; set; }

		/// <summary>
		/// Número de versión de fila para control de concurrencia optimista.
		/// </summary>
		public long VersionFila { get; set; } = 0;

		/// <summary>
		/// Catálogo para el selector de especies en la UI.
		/// </summary>
		public List<string> Especies { get; set; } = new() { "PERRO", "GATO", "OTRO" };

		/// <summary>
		/// Catálogo para el selector de tamaños en la UI.
		/// </summary>
		public List<string> Tamanos { get; set; } = new() { "PEQUENO", "MEDIANO", "GRANDE" };

		/// <summary>
		/// Catálogo para el selector de estado de adopción en la UI.
		/// </summary>
		public List<string> EstadosAdopcionCat { get; set; } = new() { "DISPONIBLE", "RESERVADO", "EN_PROCESO", "ADOPTADO", "NO_ADOPTABLE" };

		// Validaciones adicionales (coherencia)
		public IEnumerable<ValidationResult> Validate(ValidationContext context)
		{
			if (FechaIngreso.Date > DateTime.Today)
				yield return new ValidationResult("La fecha de ingreso no puede ser futura.", new[] { nameof(FechaIngreso) });

			if (PesoKg is < 0 or > 200)
				yield return new ValidationResult("Peso fuera de rango razonable (0–200 kg).", new[] { nameof(PesoKg) });
		}
	}
}
