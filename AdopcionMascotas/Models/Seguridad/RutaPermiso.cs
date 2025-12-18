namespace AdopcionMascotas.Models.Seguridad
{
	/// <summary>
	/// Representa una configuración de seguridad que vincula un controlador y acción con un permiso requerido para acceder.
	/// </summary>
	public class RutaPermiso
	{
		#region Propiedades

		/// <summary>
		/// Identificador único de la configuración de ruta-permiso.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre del controlador asociado a la ruta protegida.
		/// </summary>
		public string Controlador { get; set; } = string.Empty;

		/// <summary>
		/// Nombre de la acción (método) dentro del controlador.
		/// </summary>
		public string Accion { get; set; } = string.Empty;

		/// <summary>
		/// Nombre del permiso requerido para acceder a esta ruta.
		/// </summary>
		public string? PermisoRequerido { get; set; }

		/// <summary>
		/// Fecha en que se registró esta configuración de ruta.
		/// </summary>
		public DateTime? FechaRegistro { get; set; }

		/// <summary>
		/// Usuario del sistema que creó el registro.
		/// </summary>
		public string? CreadoPor { get; set; }

		#endregion
	}
}
