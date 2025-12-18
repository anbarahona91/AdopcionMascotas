using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para registrar un nuevo usuario en el sistema
	/// </summary>
	public class UsuarioRegistroViewModel
	{
		/// <summary>
		/// Primer nombre del usuario.
		/// </summary>
		[Required(ErrorMessage = "El primer nombre es obligatorio.")]
		[StringLength(15, ErrorMessage = "El campo no debe superar los 10 caracteres.")]
		public string? PrimerNombre { get; set; }

		/// <summary>
		/// Segundo nombre del usuario (opcional).
		/// </summary>
		[StringLength(15, ErrorMessage = "El campo no debe superar los 10 caracteres.")]
		public string? SegundoNombre { get; set; }

		/// <summary>
		/// Primer apellido del usuario.
		/// </summary>
		[Required(ErrorMessage = "El primer apellido es obligatorio.")]
		[StringLength(15, ErrorMessage = "El campo no debe superar los 10 caracteres.")]
		public string? PrimerApellido { get; set; }

		/// <summary>
		/// Segundo apellido del usuario (opcional).
		/// </summary>
		[StringLength(15, ErrorMessage = "El campo no debe superar los 10 caracteres.")]
		public string? SegundoApellido { get; set; }

		/// <summary>
		/// Nombre completo del nuevo usuario. Este campo puede combinar nombres y apellidos para visualización o almacenamiento.
		/// </summary>
		[BindNever]
		public string? Nombre { get; set; }

		/// <summary>
		/// Dirección de correo electrónico institucional o personal del usuario.
		/// </summary>
		[Required(ErrorMessage = "El correo es obligatorio.")]
		[EmailAddress(ErrorMessage = "Debe ingresar un correo válido.")]
		public string? Correo { get; set; }

		/// <summary>
		/// Contraseña que utilizará el usuario para iniciar sesión. Se debe cifrar antes de ser almacenada.
		/// </summary>
		[Required(ErrorMessage = "La clave es obligatoria.")]
		[DataType(DataType.Password)]
		public string? Clave { get; set; }

		/// <summary>
		/// Confirmación de la contraseña ingresada. Usado para validación en el formulario de registro.
		/// </summary>
		[Required(ErrorMessage = "Debe confirmar su clave.")]
		[DataType(DataType.Password)]
		[Compare("Clave", ErrorMessage = "Las contraseñas no coinciden.")]
		public string? ConfirmarClave { get; set; }

		/// <summary>
		/// Indica si el usuario aceptó los Términos y Condiciones vigentes.
		/// </summary>
		/// <remarks>
		/// Debe ser <c>true</c> para permitir el registro o continuar con flujos que lo requieran.
		/// Refleja la columna <c>MASCOTA.USUARIO.TERMINOS_ACEPTADOS</c> (0/1).
		/// </remarks>
		[Display(Name = "Acepto los Términos y Condiciones")]
		public bool AceptoTerminos { get; set; }

		/// <summary>
		/// Versión publicada de Términos y Condiciones aceptada por el usuario (p. ej. <c>v1.0</c>).
		/// </summary>
		/// <remarks>
		/// Guarda la etiqueta de versión aceptada y debe existir en <c>MASCOTA.TERMINOS_VERSION.VERSION</c>
		/// si aplicas la FK opcional. Longitud sugerida: 20 caracteres.
		/// </remarks>
		[Display(Name = "Versión de Términos")]
		[StringLength(20, ErrorMessage = "La versión no debe exceder 20 caracteres.")]
		public string? VersionTerminos { get; set; }
	}
}
