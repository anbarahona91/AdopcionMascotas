using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// ViewModel para exponer el detalle público de una mascota en el sitio (sección “Adopta”).
	/// Diseñado para UI pública: omite campos internos y provee derivados amigables (sexo/edad/estado).
	/// </summary>
	/// <remarks>
	/// Consideraciones:
	/// <list type="bullet">
	///   <item><description><see cref="EdadTexto"/> debe calcularse a partir de <see cref="EdadMeses"/> (p. ej., “2 años, 3 meses”).</description></item>
	///   <item><description><see cref="SexoTexto"/> traduce el código de <see cref="Sexo"/> (“M”/“F”) a “Macho”/“Hembra”.</description></item>
	///   <item><description><see cref="EstadoCss"/> ofrece una clase Bootstrap para badges según <see cref="EstadoAdopcion"/>.</description></item>
	///   <item><description><see cref="FotoUrl"/> debería apuntar a una imagen pública en <c>wwwroot</c>; utilice una de respaldo si está vacía.</description></item>
	///   <item><description><see cref="Slug"/> puede generarse desde el nombre para URLs legibles.</description></item>
	/// </list>
	/// </remarks>
	public class MascotaDetalleViewModel
	{
		/// <summary>Identificador interno de la mascota.</summary>
		public int Id { get; set; }

		/// <summary>Nombre visible de la mascota (para encabezados y SEO).</summary>
		public string Nombre { get; set; } = "";

		/// <summary>Especie (por ejemplo: “PERRO”, “GATO”, “OTRO”).</summary>
		public string Especie { get; set; } = "";

		/// <summary>Raza declarada (puede ser nula si es mestizo/desconocida).</summary>
		public string? Raza { get; set; }

		/// <summary>Código de sexo: “M” (Macho) o “F” (Hembra). Se mapea a <see cref="SexoTexto"/>.</summary>
		public string Sexo { get; set; } = "M";

		/// <summary>Sexo en texto natural derivado de <see cref="Sexo"/> (“Macho”/“Hembra”).</summary>
		public string SexoTexto => Sexo == "M" ? "Macho" : (Sexo == "F" ? "Hembra" : Sexo);

		/// <summary>Tamaño categórico (PEQUENO, MEDIANO, GRANDE). Útil para filtros y badges.</summary>
		public string Tamano { get; set; } = "MEDIANO";

		/// <summary>Color principal o combinaciones (libre).</summary>
		public string? Color { get; set; }

		/// <summary>Peso estimado en kilogramos (si está disponible).</summary>
		public decimal? PesoKg { get; set; }

		/// <summary>Edad en meses (base para cálculos y agrupaciones).</summary>
		public int EdadMeses { get; set; }

		/// <summary>Edad legible para UI, derivada de <see cref="EdadMeses"/> (ej.: “1 año, 8 meses”).</summary>
		public string EdadTexto { get; set; } = "";

		/// <summary>Fecha de ingreso al refugio (también base para ordenamiento/etiquetas).</summary>
		public DateTime FechaIngreso { get; set; }

		/// <summary>Indica si está esterilizado/castrado.</summary>
		public bool Esterilizado { get; set; }

		/// <summary>Indica si cuenta con esquema de vacunación al día (según política del refugio).</summary>
		public bool Vacunado { get; set; }

		/// <summary>Indica si ha sido desparasitado recientemente.</summary>
		public bool Desparasitado { get; set; }

		/// <summary>Código de microchip, si existe (oculto en algunos listados, visible en detalle).</summary>
		public string? Microchip { get; set; }

		/// <summary>
		/// Estado del proceso de adopción (DISPONIBLE, RESERVADO, EN_PROCESO, ADOPTADO).
		/// </summary>
		public string EstadoAdopcion { get; set; } = "DISPONIBLE";

		/// <summary>
		/// Clase CSS (Bootstrap) sugerida para representar visualmente <see cref="EstadoAdopcion"/>
		/// en badges o etiquetas.
		/// </summary>
		public string EstadoCss =>
			EstadoAdopcion.ToUpperInvariant() switch
			{
				"ADOPTADO" => "bg-secondary",
				"RESERVADO" => "bg-warning",
				"EN_PROCESO" => "bg-info",
				_ => "bg-success"
			};

		/// <summary>Resumen breve del temperamento (ej.: “Juguetón y sociable”).</summary>
		public string? Temperamento { get; set; }

		/// <summary>Descripción extendida / historia (texto largo).</summary>
		public string? Descripcion { get; set; }

		/// <summary>
		/// URL de la foto principal expuesta públicamente. Se recomienda ruta relativa a <c>wwwroot</c>.
		/// Debe asignarse una imagen por defecto cuando no exista una subida por el refugio.
		/// </summary>
		public string FotoUrl { get; set; } = "/img/mascotas/default.jpg";

		/// <summary>Ubicación geográfica o sede (texto libre: ciudad, colonia, refugio, etc.).</summary>
		public string? Ubicacion { get; set; }

		/// <summary>Fecha utilizada para UI pública (por defecto, <see cref="FechaIngreso"/>).</summary>
		public DateTime FechaPublicacion => FechaIngreso;

		/// <summary>Identificador legible para SEO/URLs amigables (derivado del nombre).</summary>
		public string Slug { get; set; } = "";

		/// <summary>
		/// Identificador del refugio dueño de la mascota.
		/// </summary>
		/// <remarks>
		/// <para>Fuente:</para>
		/// <list type="bullet">
		/// <item><description>Backoffice: FK a <c>REFUGIO.ID</c> desde <c>MASCOTA.REFUGIO_ID</c>.</description></item>
		/// <item><description>Público: preferentemente proviene de <c>VW_MASCOTA</c> para lecturas.</description></item>
		/// </list>
		/// <para>Null cuando la mascota aún no tiene dueño/refugio asignado.</para>
		/// </remarks>
		[Display(Name = "Refugio")]
		public int? IdRefugio { get; set; }             // << NUEVO

		/// <summary>
		/// Alias público del refugio (slug o nombre corto amigable para URL/SEO).
		/// </summary>
		/// <remarks>
		/// <para>Uso recomendado:</para>
		/// <list type="bullet">
		/// <item><description>Mostrar en páginas públicas en lugar del nombre legal si existe.</description></item>
		/// <item><description>Construcción de rutas: <c>/refugio/{RefugioAlias}</c>.</description></item>
		/// </list>
		/// <para>Puede ser null si el refugio no define un alias.</para>
		/// </remarks>
		[Display(Name = "Refugio (alias)")]
		public string? RefugioAlias { get; set; }        // opcional si lo traes de la VW

		/// <summary>
		/// Nombre del refugio propietario de la mascota (razón social o nombre visible).
		/// </summary>
		/// <remarks>
		/// <para>Público:</para>
		/// <list type="bullet">
		/// <item><description>Úsalo como fallback si <see cref="RefugioAlias"/> es null o vacío.</description></item>
		/// </list>
		/// <para>Puede no venir en lecturas antiguas de la vista; idealmente materializarlo en <c>VW_MASCOTA</c>.</para>
		/// </remarks>
		[Display(Name = "Refugio (nombre)")]
		public string? RefugioNombre { get; set; }       // opcional

		/// <summary>
		/// Ruta pública (URL) del logotipo del refugio para mostrar en tarjetas o detalle.
		/// </summary>
		/// <remarks>
		/// <para>Formato esperado:</para> URL relativa bajo <c>/uploads/refugios/...</c> o absoluta con CDN.
		/// <para>Fallback:</para> si es null o vacío, muestra una imagen por defecto (por ejemplo, <c>/img/refugio-default.png</c>).
		/// </remarks>
		[Display(Name = "Logo del refugio")]
		public string? RefugioLogo { get; set; }         // opcional
	}
}
