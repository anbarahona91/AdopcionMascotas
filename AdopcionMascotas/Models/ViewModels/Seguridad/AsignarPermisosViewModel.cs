namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para asignar permisos a un rol específico dentro del sistema.
	/// </summary>
	public class AsignarPermisosViewModel
	{
		/// <summary>
		/// Identificador del rol al que se le asignarán permisos.
		/// </summary>
		public int IdRol { get; set; }

		/// <summary>
		/// Nombre del rol para mostrar en la interfaz.
		/// </summary>
		public string? NombreRol { get; set; }

		/// <summary>
		/// Lista de permisos disponibles, junto con su estado de selección.
		/// </summary>
		public List<PermisoCheckboxViewModel>? PermisosDisponibles { get; set; }
	}

	/// <summary>
	/// Representa un permiso que puede ser asignado a un rol, incluyendo su estado de selección.
	/// </summary>
	public class PermisoCheckboxViewModel
	{
		/// <summary>
		/// Identificador único del permiso.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Código o nombre corto del permiso.
		/// </summary>
		public string? Nombre { get; set; }

		/// <summary>
		/// Descripción detallada del permiso.
		/// </summary>
		public string? Descripcion { get; set; }

		/// <summary>
		/// Indica si el permiso está actualmente asignado (seleccionado) al rol.
		/// </summary>
		public bool Seleccionado { get; set; }
	}
}
