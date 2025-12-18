using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para la creación de nuevos permisos dentro del sistema de seguridad.
	/// </summary>
	public class PermisoCrearViewModel
	{
		/// <summary>
		/// Nombre del permiso. Este valor es obligatorio y debe tener un máximo de 100 caracteres.
		/// </summary>
		[Required]
		[StringLength(100)]
		public string? Nombre { get; set; }

		/// <summary>
		/// Descripción opcional del permiso, con un máximo de 255 caracteres.
		/// </summary>
		[StringLength(255)]
		public string? Descripcion { get; set; }
	}
}
