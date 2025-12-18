using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// ViewModel para crear/editar refugios desde el backoffice.
	/// Contiene campos validados para formularios (incluye subida opcional de logo) y
	/// colecciones para combos dependientes (Departamento/Municipio).
	/// </summary>
	/// <remarks>
	/// Notas de uso:
	/// <list type="bullet">
	///   <item><description>Use <see cref="LogoArchivo"/> para subir un logotipo nuevo y <see cref="LogoRuta"/> para conservar/mostrar el existente.</description></item>
	///   <item><description>Los combos <see cref="Departamentos"/> y <see cref="Municipios"/> son opcionales y se pueden poblar desde el controlador.</description></item>
	///   <item><description><see cref="Estado"/> se sugiere “ACTIVO”/“INACTIVO”. Valídelo server-side y/o con CHECK en BD.</description></item>
	/// </list>
	/// </remarks>
	public class RefugioFormularioViewModel
	{
		/// <summary>
		/// Identificador del refugio (0 en creación; mayor a 0 en edición).
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre oficial del refugio (razón social o nombre visible).
		/// </summary>
		[Required, StringLength(150)]
		public string Nombre { get; set; } = "";

		/// <summary>
		/// Alias público o nombre corto para mostrar en UI.
		/// </summary>
		[StringLength(80)]
		public string? AliasPublico { get; set; }

		/// <summary>
		/// Descripción pública del refugio (misión, historia, servicios).
		/// </summary>
		[Display(Name = "Descripción")]
		public string? Descripcion { get; set; }

		/// <summary>
		/// Teléfono de contacto (formato libre).
		/// </summary>
		[StringLength(30)]
		public string? Telefono { get; set; }

		/// <summary>
		/// Correo electrónico de contacto.
		/// </summary>
		[EmailAddress, StringLength(150)]
		public string? Email { get; set; }

		/// <summary>
		/// URL del sitio web oficial.
		/// </summary>
		[Url, StringLength(200)]
		[Display(Name = "Sitio Web")]
		public string? SitioWeb { get; set; }

		/// <summary>
		/// Dirección física o de correspondencia.
		/// </summary>
		[StringLength(300)]
		public string? Direccion { get; set; }

		/// <summary>
		/// Nombre del departamento
		/// </summary>
		[Display(Name = "Departamento")]
		public string? Departamento { get; set; }

		/// <summary>
		/// Nombre del municipio 
		/// </summary>
		[Display(Name = "Municipio")]
		public string? Municipio { get; set; }

		/// <summary>
		/// Capacidad estimada de animales que puede albergar el refugio.
		/// </summary>
		[Display(Name = "Capacidad (animales)")]
		[Range(0, 100000)]
		public int? CapacidadAnimal { get; set; }

		/// <summary>
		/// Estado del registro (p. ej. ACTIVO/INACTIVO).
		/// </summary>
		[Required]
		public string Estado { get; set; } = "ACTIVO";

		/// <summary>
		/// Ruta/URL del logotipo actual (se usa para mostrar la imagen existente).
		/// </summary>
		public string? LogoRuta { get; set; }

		/// <summary>
		/// Archivo de logotipo a subir (opcional). Combine con <see cref="LogoRuta"/> para conservar la imagen previa.
		/// </summary>
		public IFormFile? LogoArchivo { get; set; } // Subida opcional de logo

		/// <summary>
		/// URL a la página oficial en Facebook.
		/// </summary>
		[Url] public string? FacebookUrl { get; set; }

		/// <summary>
		/// URL al perfil oficial en Instagram.
		/// </summary>
		[Url] public string? InstagramUrl { get; set; }

		/// <summary>
		/// Número de WhatsApp de contacto (se sugiere formato internacional, ej. 502XXXXXXXX).
		/// </summary>
		public string? Whatsapp { get; set; }

		// ─────────────────────────────
		// Combos para selección en UI
		// ─────────────────────────────

		/// <summary>
		/// Catálogo de departamentos para el combo (Id, Nombre).
		/// </summary>
		public IEnumerable<(int Id, string Nombre)>? Departamentos { get; set; }

		/// <summary>
		/// Catálogo de municipios para el combo (Id, Nombre).
		/// </summary>
		public IEnumerable<(int Id, string Nombre)>? Municipios { get; set; }
	}
}
