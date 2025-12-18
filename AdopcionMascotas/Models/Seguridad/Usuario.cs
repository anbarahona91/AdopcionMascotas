using AdopcionMascotas.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.Seguridad
{
	/// <summary>
	/// Representa un usuario del sistema, incluyendo información de autenticación, estado y trazabilidad.
	/// </summary>
	public class Usuario
	{
		#region Propiedades Basicas del usuario
		/// <summary>
		/// Identificador único del usuario.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre completo del usuario.
		/// </summary>
		public string Nombre { get; set; } = string.Empty;

		/// <summary>
		/// Nombre de usuario único para iniciar sesión en el sistema.
		/// </summary>
		public string UsuarioSistema { get; set; } = string.Empty;

		/// <summary>
		/// Correo electrónico institucional o personal del usuario.
		/// </summary>
		public string? Correo { get; set; }

		/// <summary>
		/// Clave encriptada utilizada para la autenticación del usuario.
		/// </summary>
		public string Clave { get; set; } = string.Empty;

		/// <summary>
		/// Identificador del refugio del usuario
		/// </summary>
		public int? IdRefugio { get; set; } 
		#endregion

		#region otras propiedades
		/// <summary>
		/// Estado actual del usuario (1: Activo, 0: Inactivo, 2: Bloqueado, etc.).
		/// </summary>
		public EstadoUsuario Estado { get; set; }

		/// <summary>
		/// Indica si el usuario aceptó los Términos y Condiciones vigentes.
		/// </summary>
		/// <remarks>
		/// Debe ser <c>true</c> para permitir el registro o continuar con flujos que lo requieran.
		/// Refleja la columna <c>MASCOTA.USUARIO.TERMINOS_ACEPTADOS</c> (0/1).
		/// </remarks>
		[Display(Name = "Acepto los Términos y Condiciones")]
		public bool TerminosAceptados { get; set; }

		/// <summary>
		/// Fecha y hora en la que el usuario aceptó los Términos y Condiciones.
		/// </summary>
		/// <remarks>
		/// Debe registrarse cuando <see cref="TerminosAceptados"/> sea <c>true</c>.
		/// Refleja la columna <c>MASCOTA.USUARIO.FECHA_ACEPTACION</c>.
		/// </remarks>
		[Display(Name = "Fecha de aceptación")]
		public DateTime? FechaAceptacion { get; set; }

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
		#endregion

		#region Campos de Auditoria
		/// <summary>
		/// Fecha de creación del registro del usuario.
		/// </summary>
		public DateTime? FechaCreacion { get; set; }

		/// <summary>
		/// Usuario o sistema que creó el registro.
		/// </summary>
		public string? CreadoPor { get; set; }

		/// <summary>
		/// Fecha de la última modificación del registro.
		/// </summary>
		public DateTime? UltimaActualizacion { get; set; }

		/// <summary>
		/// Nombre del usuario que realizó la última modificación.
		/// </summary>
		public string? ActualizadoPor { get; set; }

		#endregion

		#region Recuperacion de contrasena
		/// <summary>
		/// Número acumulado de intentos fallidos de inicio de sesión.
		/// </summary>
		public int? IntentosFallidos { get; set; }

		/// <summary>
		/// Indica si la cuenta está bloqueada (1: Sí, 0: No).
		/// </summary>
		public bool Bloqueado { get; set; }

		/// <summary>
		/// Fecha y hora en que la cuenta fue bloqueada.
		/// </summary>
		public DateTime? FechaBloqueo { get; set; }
		#endregion 
	}
}
