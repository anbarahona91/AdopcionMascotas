using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para editar los datos de un permiso en el sistema.
	/// </summary>
	public class PermisoEditarViewModel
	{
		/// <summary>
		/// Identificador único del permiso a editar.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre del permiso. Debe ser único y tener una longitud máxima de 100 caracteres.
		/// </summary>
		[Required]
		[StringLength(100)]
		public string? Nombre { get; set; }

		/// <summary>
		/// Descripción opcional del permiso, hasta 255 caracteres.
		/// </summary>
		[StringLength(255)]
		public string? Descripcion { get; set; }

		/// <summary>
		/// Estado del Permiso (Ej: Activo, Inactivo).
		/// </summary>
		public int? Estado { get; set; }
	}
}
