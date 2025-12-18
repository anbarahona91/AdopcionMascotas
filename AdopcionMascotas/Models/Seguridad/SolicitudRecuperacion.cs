namespace AdopcionMascotas.Models.Seguridad
{
	/// <summary>
	/// Representa una solicitud de recuperación de acceso al sistema hecha por un usuario no autenticado.
	/// </summary>
	public class SolicitudRecuperacion
	{
		/// <summary>
		/// Identificador único de la solicitud.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre de usuario que solicita la recuperación de acceso.
		/// </summary>
		public string? UsuarioSolicitante { get; set; }

		/// <summary>
		/// Correo electrónico de contacto proporcionado por el solicitante.
		/// </summary>
		public string? CorreoContacto { get; set; }

		/// <summary>
		/// Mensaje adicional opcional con detalles o justificación del usuario.
		/// </summary>
		public string? MensajeAdicional { get; set; }

		/// <summary>
		/// Estado actual de la solicitud. Puede ser 'Pendiente', 'Atendida' o 'Rechazada'.
		/// </summary>
		public string? Estado { get; set; }

		/// <summary>
		/// Fecha y hora en que se registró la solicitud.
		/// </summary>
		public DateTime FechaSolicitud { get; set; }

		/// <summary>
		/// Usuario del sistema que atendió la solicitud.
		/// </summary>
		public string? AtendidoPor { get; set; }

		/// <summary>
		/// Fecha en que se atendió o resolvió la solicitud, si aplica.
		/// </summary>
		public DateTime? FechaAtencion { get; set; }

		/// <summary>
		/// IP del usuario que ha realizado la solicitud
		/// </summary>
		public string? IpSolicitante { get; set; }
	}
}
