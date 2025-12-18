using AdopcionMascotas.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para la edición de datos básicos de un usuario en el sistema.
	/// </summary>
	public class UsuarioEditarViewModel
	{
		/// <summary>
		/// Identificador único del usuario.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre completo del usuario (solo lectura, no editable en la interfaz).
		/// </summary>
		public string? Nombre { get; set; }

		/// <summary>
		/// Dirección de correo electrónico del usuario.
		/// </summary>
		public string? Correo { get; set; }

		/// <summary>
		/// Estado actual del usuario (por ejemplo: "Activo", "Inactivo").
		/// </summary>
		public EstadoUsuario Estado { get; set; }

		/// <summary>
		/// Lista de estados disponibles para seleccionar en el formulario de edición.
		/// </summary>
		public IEnumerable<SelectListItem> EstadosDisponibles { get; set; } = new List<SelectListItem>();

		/// <summary>
		/// Indica si el usuario ha aceptado los términos y condiciones del sistema
		/// al momento de registrarse o utilizar una funcionalidad que los requiera.
		/// </summary>
		/// <remarks>
		/// Este campo se utiliza principalmente para cumplir con requisitos legales
		/// de consentimiento informado y puede emplearse en validaciones del lado
		/// del servidor antes de continuar el registro o la solicitud.
		/// </remarks>
		public bool AceptoTerminos { get; set; }

	}
}
