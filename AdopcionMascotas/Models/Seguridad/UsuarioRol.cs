namespace AdopcionMascotas.Models.Seguridad
{
	/// <summary>
	/// Representa la asignación de un rol a un usuario dentro del sistema.
	/// </summary>
	public class UsuarioRol
	{
		#region Propiedades

		/// <summary>
		/// Identificador único del vínculo entre usuario y rol.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Identificador del usuario asignado al rol.
		/// </summary>
		public int IdUsuario { get; set; }

		/// <summary>
		/// Identificador del rol asignado al usuario.
		/// </summary>
		public int IdRol { get; set; }

		/// <summary>
		/// Fecha en que se realizó la asignación del rol al usuario.
		/// </summary>
		public DateTime? FechaAsignacion { get; set; }

		#endregion
	}
}
