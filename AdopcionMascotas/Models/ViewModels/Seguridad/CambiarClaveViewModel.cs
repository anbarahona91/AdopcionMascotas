using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// Modelo de vista para el cambio de contraseña a través de un token de recuperación.
	/// </summary>
	public class CambiarClaveViewModel
	{
		/// <summary>
		/// Token único generado para validar la solicitud de cambio de contraseña.
		/// </summary>
		public string Token { get; set; }

		/// <summary>
		/// Nueva contraseña que el usuario desea establecer.
		/// </summary>
		[Required(ErrorMessage = "Debe ingresar una nueva contraseña.")]
		[DataType(DataType.Password)]
		[StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
		public string NuevaClave { get; set; }

		/// <summary>
		/// Confirmación de la nueva contraseña. Debe coincidir con <see cref="NuevaClave"/>.
		/// </summary>
		[Required(ErrorMessage = "Debe confirmar la contraseña.")]
		[DataType(DataType.Password)]
		[Compare("NuevaClave", ErrorMessage = "Las contraseñas no coinciden.")]
		public string ConfirmarClave { get; set; }
	}
}
