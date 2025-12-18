namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para representar la asignación de roles a un usuario específico.
	/// Incluye el identificador del usuario, su nombre y una lista de roles disponibles con estado de selección.
	/// </summary>
	public class AsignarRolesViewModel
	{
		/// <summary>
		/// Identificador único del usuario al que se asignarán los roles.
		/// </summary>
		public int IdUsuario { get; set; }

		/// <summary>
		/// Nombre completo o nombre de usuario del usuario destino.
		/// </summary>
		public string NombreUsuario { get; set; }

		/// <summary>
		/// Lista de roles disponibles con opción para marcar como asignados.
		/// </summary>
		public List<RolCheckboxViewModel> RolesDisponibles { get; set; }
	}

	/// <summary>
	/// Representa un rol individual mostrado como checkbox en el formulario de asignación de roles.
	/// Incluye el identificador del rol, su nombre y si está actualmente seleccionado para el usuario.
	/// </summary>
	public class RolCheckboxViewModel
	{
		/// <summary>
		/// Identificador único del rol.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre descriptivo del rol (por ejemplo: "ADMINISTRADOR", "Auditor").
		/// </summary>
		public string Nombre { get; set; }

		/// <summary>
		/// Indica si el rol está actualmente asignado al usuario (seleccionado).
		/// </summary>
		public bool Seleccionado { get; set; }
	}
}
