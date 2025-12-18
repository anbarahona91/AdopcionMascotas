using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para capturar los datos requeridos al crear un nuevo rol en el sistema.
	/// </summary>
	public class RolCrearViewModel
	{
		/// <summary>
		/// Nombre del rol. Este campo es obligatorio y tiene una longitud máxima de 50 caracteres.
		/// </summary>
		[Required]
		[StringLength(50)]
		public string Nombre { get; set; }

		/// <summary>
		/// Descripción opcional del rol, con una longitud máxima de 255 caracteres.
		/// </summary>
		[StringLength(255)]
		public string Descripcion { get; set; }
	}
}
