using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models
{
	/// <summary>
	/// Entidad de dominio para el catálogo de refugios/asociaciones que publican mascotas en adopción.
	/// Pensada para backoffice y vistas públicas (vía mapeos/DTO). Incluye metadatos de contacto,
	/// ubicación, presencia digital y control de estado/auditoría.
	/// </summary>
	/// <remarks>
	/// Reglas y consideraciones:
	/// <list type="bullet">
	///   <item><description><see cref="Estado"/> debe ser “ACTIVO” o “INACTIVO” (se sugiere CHECK/enum).</description></item>
	///   <item><description><see cref="Eliminado"/> implementa borrado lógico; no borres físicamente salvo necesidad.</description></item>
	///   <item><description>Para <see cref="FacebookUrl"/>, <see cref="InstagramUrl"/> y <see cref="SitioWeb"/> se valida formato URL.</description></item>
	///   <item><description><see cref="Departamento"/> y <see cref="Municipio"/> suelen ser FK a catálogos administrativos.</description></item>
	/// </list>
	/// </remarks>
	public class Refugio
	{
		/// <summary>
		/// Identificador único del refugio (PK).
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre oficial del refugio (razón social o nombre visible).
		/// </summary>
		[Required, StringLength(150)]
		public string Nombre { get; set; } = "";

		/// <summary>
		/// Alias o nombre corto para mostrar en UI pública.
		/// </summary>
		[StringLength(80)]
		public string? AliasPublico { get; set; }

		/// <summary>
		/// Descripción pública (misión, servicios, historia).
		/// </summary>
		public string? Descripcion { get; set; }

		/// <summary>
		/// Teléfono principal de contacto (formato libre).
		/// </summary>
		[StringLength(30)]
		public string? Telefono { get; set; }

		/// <summary>
		/// Correo electrónico oficial del refugio.
		/// </summary>
		[EmailAddress, StringLength(150)]
		public string? Email { get; set; }

		/// <summary>
		/// URL del sitio web oficial (si aplica).
		/// </summary>
		[Url, StringLength(200)]
		public string? SitioWeb { get; set; }

		/// <summary>
		/// Dirección física o de correspondencia.
		/// </summary>
		[StringLength(300)]
		public string? Direccion { get; set; }

		/// <summary>
		/// Nombre del departamento
		/// </summary>
		public string? Departamento { get; set; }

		/// <summary>
		/// Nombre del municipio
		/// </summary>
		public string? Municipio { get; set; }

		/// <summary>
		/// Capacidad estimada de albergue (número de animales). Opcional.
		/// </summary>
		public int? CapacidadAnimal { get; set; }

		/// <summary>
		/// Estado del registro (p. ej. ACTIVO/INACTIVO). Usado para habilitar/deshabilitar visibilidad/operaciones.
		/// </summary>
		[Required, StringLength(12)]
		public string Estado { get; set; } = "ACTIVO"; // ACTIVO / INACTIVO

		/// <summary>
		/// Ruta/URL del logotipo público (ubicado en archivos estáticos).
		/// </summary>
		[StringLength(250)]
		public string? LogoRuta { get; set; }

		/// <summary>
		/// URL a la página oficial en Facebook.
		/// </summary>
		[Url, StringLength(250)]
		public string? FacebookUrl { get; set; }

		/// <summary>
		/// URL al perfil oficial en Instagram.
		/// </summary>
		[Url, StringLength(250)]
		public string? InstagramUrl { get; set; }

		/// <summary>
		/// Número de WhatsApp para contacto (se sugiere formato internacional, ej. 502XXXXXXXX).
		/// </summary>
		[StringLength(30)]
		public string? Whatsapp { get; set; }

		// ─────────────────────────────
		// Auditoría / Soft delete
		// ─────────────────────────────

		/// <summary>
		/// Usuario del sistema que creó el registro.
		/// </summary>
		public string UsuarioCrea { get; set; } = "";

		/// <summary>
		/// Fecha/hora de creación del registro.
		/// </summary>
		public DateTime FechaCrea { get; set; }

		/// <summary>
		/// Usuario del sistema que realizó la última modificación (si aplica).
		/// </summary>
		public string? UsuarioModifica { get; set; }

		/// <summary>
		/// Fecha/hora de la última modificación (si aplica).
		/// </summary>
		public DateTime? FechaModifica { get; set; }

		/// <summary>
		/// Indicador de borrado lógico: <c>false</c>=vigente, <c>true</c>=eliminado (no visible por defecto).
		/// </summary>
		public bool Eliminado { get; set; }
	}
}
