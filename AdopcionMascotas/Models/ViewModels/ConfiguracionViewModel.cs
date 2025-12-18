using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// ViewModel que representa la configuración general editable del sistema por parte del ADMINISTRADOR.
	/// Contiene parámetros funcionales y visuales como alertas, umbrales, comportamiento y presentación.
	/// </summary>
	public class ConfiguracionViewModel
	{
		/// <summary>
		/// Identificador único de la configuración.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Ruta o nombre del logo personalizado que se mostrará en el navbar del sistema.
		/// </summary>
		public string? LogoNavbar { get; set; }

		/// <summary>
		/// Ruta o nombre del favicon personalizado.
		/// </summary>
		public string? FaviconRuta { get; set; }

		/// <summary>
		/// Archivo de imagen que representa el favicon del sistema (ícono mostrado en la pestaña del navegador).
		/// Debe ser un archivo válido de tipo .ico o .png, preferiblemente cuadrado y de tamaño reducido (ej. 32x32).
		/// </summary>
		public IFormFile? FaviconFile { get; set; }

		/// <summary>
		/// Archivo de imagen que representa el Logo usado en varias partes del sistema
		/// </summary>
		public IFormFile? LogoFile { get; set; }

		/// <summary>
		/// Archivo de imagen para el fondo de la pantalla del modulo Login
		/// </summary>
		public IFormFile? FondoLoginFile { get; set; }

		/// <summary>
		/// Parametro que hace dinamico el nombre del sistema
		/// </summary>
		public string? NombreSistema { get; set; }

		/// <summary>
		/// Correo electrónico de contacto para soporte del sistema.
		/// </summary>
		public string? CorreoSoporte { get; set; }

		/// <summary>
		/// Número de teléfono de contacto para soporte del sistema.
		/// </summary>
		public string? TelefonoSoporte { get; set; }

		/// <summary>
		/// Extensión del contacto de soporte (opcional).
		/// </summary>
		public string? ExtensionSoporte { get; set; }

		/// <summary>
		/// Dirección de correo institucional utilizada por el sistema para enviar notificaciones o alertas automáticas.
		/// </summary>
		public string? CorreoSistema { get; set; }

		/// <summary>
		/// Contraseña o clave de aplicación del correo del sistema.
		/// Se recomienda utilizar claves de aplicación generadas por el proveedor de correo para mayor seguridad.
		/// </summary>
		public string? ClaveAppCorreo { get; set; }

		/// <summary>
		/// Servidor SMTP (Simple Mail Transfer Protocol) que se utilizará para enviar correos desde el sistema.
		/// Ejemplo: smtp.office365.com, smtp.gmail.com, etc.
		/// </summary>
		public string? SmtpServidor { get; set; }

		/// <summary>
		/// Puerto utilizado para conectarse al servidor SMTP.
		/// Valores comunes: 587 (TLS), 465 (SSL), 25 (no seguro o redes internas).
		/// </summary>
		public int SmtpPuerto { get; set; }

		/// <summary>
		/// Indica si se debe usar conexión segura (SSL/TLS) al enviar correos mediante SMTP.
		/// </summary>
		public bool SmtpSsl { get; set; }

		/// <summary>
		/// Ruta de la imagen de fondo para la pantalla de Login
		/// </summary>
		public string? FondoLoginRuta { get; set; }
	}
}
