namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel que representa un permiso individual con su estado de asignación directa a un usuario.
	/// </summary>
	public class PermisoAsignadoUsuarioViewModel
	{
		/// <summary>
		/// Identificador único del permiso.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre del permiso, generalmente utilizado como identificador funcional.
		/// </summary>
		public string Nombre { get; set; }

		/// <summary>
		/// Descripción del permiso que explica su propósito o alcance funcional.
		/// </summary>
		public string Descripcion { get; set; }

		/// <summary>
		/// Indica si el permiso está actualmente asignado directamente al usuario.
		/// </summary>
		public bool Asignado { get; set; }
	}
}
