using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para editar los datos de un rol existente en el sistema.
	/// </summary>
	public class RolEditarViewModel
	{
		/// <summary>
		/// Identificador único del rol.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre del rol. Debe tener un máximo de 50 caracteres.
		/// </summary>
		[Required]
		[StringLength(50)]
		public string? Nombre { get; set; }

		/// <summary>
		/// Descripción del rol (opcional), con un máximo de 255 caracteres.
		/// </summary>
		[StringLength(255)]
		public string? Descripcion { get; set; }

		/// <summary>
		/// Estado del rol. Puede ser "Activo" o "Inactivo".
		/// </summary>
		[Required]
		public int? Estado { get; set; }
	}
}
