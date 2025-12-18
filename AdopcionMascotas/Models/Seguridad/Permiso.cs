namespace AdopcionMascotas.Models.Seguridad
{
	namespace AdopcionMascotas.Models
	{
		/// <summary>
		/// Representa un permiso dentro del sistema, utilizado para controlar el acceso a funcionalidades específicas.
		/// </summary>
		public class Permiso
		{
			#region Propiedades

			/// <summary>
			/// Identificador único del permiso.
			/// </summary>
			public int Id { get; set; }

			/// <summary>
			/// Nombre del permiso. Debe ser único.
			/// </summary>
			public string Nombre { get; set; } = string.Empty;

			/// <summary>
			/// Descripción detallada del permiso.
			/// </summary>
			public string? Descripcion { get; set; }

			/// <summary>
			/// Fecha en que fue creado el permiso.
			/// </summary>
			public DateTime? FechaCreacion { get; set; }

			/// <summary>
			/// Usuario que registró el permiso en el sistema.
			/// </summary>
			public string? CreadoPor { get; set; }

			/// <summary>
			/// Estado del permiso (1: Activo, 0: Inactivo).
			/// </summary>
			public int? Estado { get; set; }

			#endregion
		}
	}

}
