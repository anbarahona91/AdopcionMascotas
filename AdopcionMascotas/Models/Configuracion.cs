namespace AdopcionMascotas.Models
{
	/// <summary>
	/// Representa los parámetros de configuración del sistema ,
	/// utilizados para personalizar reglas, alertas y visualización general.
	/// </summary>
	public class Configuracion
	{
		#region Identificador

		/// <summary>
		/// Identificador único de la configuración.
		/// </summary>
		public int Id { get; set; }

		#endregion

		#region Parámetros de tiempo y alertas


		#endregion

		#region Opciones del sistema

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
		/// Parametro que hace dinamico el nombre del sistema
		/// </summary>
		public string? NombreSistema { get; set; }

		#endregion

		#region Visualización

		/// <summary>
		/// Ruta relativa o nombre del logo a mostrar en el menú de navegación del sistema.
		/// </summary>
		public string? LogoNavbar { get; set; }

		/// <summary>
		/// Ruta o nombre del favicon personalizado.
		/// </summary>
		public string? FaviconRuta { get; set; }

		/// <summary>
		/// Ruta de la imagen de fondo para la pantalla de Login
		/// </summary>
		public string? FondoLoginRuta { get; set; }

		#endregion
	}

	/// <summary>
	/// Representa las opciones de seguridad utilizadas para cifrar o descifrar credenciales sensibles relacionadas con el correo del sistema.
	/// </summary>
	public class SeguridadCorreoOptions
	{
		/// <summary>
		/// Llave secreta utilizada para el cifrado y descifrado de la contraseña del correo institucional.
		/// Debe ser una cadena segura, almacenada en variables de entorno o en el archivo de configuración protegido.
		/// </summary>
		public string? LlaveCifrado { get; set; }
	}
}
