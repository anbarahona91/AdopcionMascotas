namespace AdopcionMascotas.Models.Seguridad
{
	/// <summary>
	/// Representa la asignación directa de un permiso a un usuario específico del sistema.
	/// </summary>
	public class UsuarioPermiso
	{
		#region Propiedades

		/// <summary>
		/// Identificador único del vínculo entre usuario y permiso.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Identificador del usuario que recibe el permiso.
		/// </summary>
		public int IdUsuario { get; set; }

		/// <summary>
		/// Identificador del permiso asignado directamente al usuario.
		/// </summary>
		public int IdPermiso { get; set; }

		/// <summary>
		/// Fecha en que se asignó el permiso al usuario.
		/// </summary>
		public DateTime? FechaAsignacion { get; set; }

		#endregion
	}
}
