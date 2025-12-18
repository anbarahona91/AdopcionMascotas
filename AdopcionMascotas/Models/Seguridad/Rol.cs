namespace AdopcionMascotas.Models.Seguridad
{
	/// <summary>
	/// Representa un rol dentro del sistema. Los roles definen niveles de acceso o grupos de usuarios.
	/// </summary>
	public class Rol
	{
		#region Propiedades

		/// <summary>
		/// Identificador único del rol.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre del rol. Debe ser único.
		/// </summary>
		public string Nombre { get; set; } = string.Empty;

		/// <summary>
		/// Descripción del rol y sus funciones.
		/// </summary>
		public string? Descripcion { get; set; }

		/// <summary>
		/// Estado del rol (1: Activo, 0: Inactivo).
		/// </summary>
		public int? Estado { get; set; }

		/// <summary>
		/// Fecha en que fue creado el rol.
		/// </summary>
		public DateTime? FechaCreacion { get; set; }

		/// <summary>
		/// Usuario que creó el rol en el sistema.
		/// </summary>
		public string? CreadoPor { get; set; }

		#endregion
	}
}
