namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// Representa la información básica de una mascota mostrada
	/// en el sitio público (sección de inicio o adopciones).
	/// </summary>
	/// <remarks>
	/// Este DTO (Data Transfer Object) se utiliza para proyectar solo los datos
	/// necesarios para vistas públicas y evitar exponer información sensible
	/// del modelo principal de <c>Mascota</c>.
	/// </remarks>
	public class MascotaDestacadaDto
	{
		/// <summary>
		/// Identificador único de la mascota.
		/// </summary>
		/// <remarks>
		/// Corresponde al campo <c>ID</c> en la tabla <c>MASCOTA</c>.
		/// </remarks>
		public int Id { get; set; }

		/// <summary>
		/// Nombre de la mascota.
		/// </summary>
		/// <remarks>
		/// Se muestra en tarjetas o listados del portal.
		/// </remarks>
		public string Nombre { get; set; } = string.Empty;

		/// <summary>
		/// Especie de la mascota (por ejemplo: “Perro”, “Gato”).
		/// </summary>
		/// <remarks>
		/// Puede usarse para filtros o agrupaciones en la vista pública.
		/// </remarks>
		public string Especie { get; set; } = string.Empty;

		/// <summary>
		/// Descripción textual de la edad (por ejemplo: “6 meses”, “2 años”).
		/// </summary>
		/// <remarks>
		/// Calculada a partir de la fecha de nacimiento y presentada en formato legible.
		/// </remarks>
		public string EdadTexto { get; set; } = string.Empty;

		/// <summary>
		/// Descripción del temperamento de la mascota (por ejemplo: “Cariñosa”, “Tranquilo”).
		/// </summary>
		/// <remarks>
		/// Se utiliza para ayudar al adoptante a conocer la personalidad del animal.
		/// </remarks>
		public string Temperamento { get; set; } = string.Empty;

		/// <summary>
		/// URL o ruta de la fotografía principal de la mascota.
		/// </summary>
		/// <remarks>
		/// Puede ser una ruta absoluta (por ejemplo: “https://...”) o relativa (“~/img/...”).  
		/// Debe apuntar a una imagen accesible públicamente.
		/// </remarks>
		public string FotoUrl { get; set; } = string.Empty;
	}
}
