namespace AdopcionMascotas.Models
{
	/// <summary>
	/// Clasificación funcional de notificaciones internas del sistema.
	/// </summary>
	public enum TipoNotificacion { Sistema, Alerta, Seguimiento }

	/// <summary>
	/// Estado de entrega/lectura de una notificación.
	/// </summary>
	public enum EstadoNotificacion { Pendiente, Enviada, Leida, Vencida }

	/// <summary>
	/// Prioridad relativa de una notificación.
	/// </summary>
	public enum PrioridadNotificacion { Baja, Media, Alta }

	/// <summary>
	/// Entidad que representa una notificación dirigida a un usuario del sistema.
	/// </summary>
	/// <remarks>
	/// Suele persistirse en una tabla de notificaciones para bandeja/inbox interno.
	/// <list type="bullet">
	///   <item><description><c>IdUsuarioDest</c>: destinatario (FK a usuario).</description></item>
	///   <item><description><c>ReferenciaId</c>: id opcional a un objeto relacionado (p. ej. solicitud o seguimiento).</description></item>
	/// </list>
	/// </remarks>
	public sealed class Notificacion
	{
		/// <summary>Identificador único de la notificación.</summary>
		public int Id { get; set; }

		/// <summary>Identificador del usuario destinatario.</summary>
		public int IdUsuarioDest { get; set; }

		/// <summary>Tipo funcional de la notificación.</summary>
		public TipoNotificacion Tipo { get; set; }

		/// <summary>Título breve mostrable en bandeja/inbox.</summary>
		public string Titulo { get; set; } = string.Empty;

		/// <summary>Cuerpo o mensaje detallado (opcional).</summary>
		public string? Mensaje { get; set; }

		/// <summary>Estado de la notificación en su ciclo de vida.</summary>
		public EstadoNotificacion Estado { get; set; }

		/// <summary>Prioridad para orden y resaltado en UI.</summary>
		public PrioridadNotificacion Prioridad { get; set; } = PrioridadNotificacion.Media;

		/// <summary>Fecha de creación de la notificación.</summary>
		public DateTime FechaCreacion { get; set; }

		/// <summary>Fecha en que fue enviada (si aplica).</summary>
		public DateTime? FechaEnvio { get; set; }

		/// <summary>Fecha de expiración o vencimiento (si aplica).</summary>
		public DateTime? FechaVencimiento { get; set; }

		/// <summary>Indica si el destinatario marcó la notificación como leída.</summary>
		public bool Leida { get; set; }

		/// <summary>Origen del evento (módulo o servicio emisor).</summary>
		/// <remarks>Ejemplos: “Sistema”, “Adopción”, “Seguimiento”.</remarks>
		public string? Origen { get; set; }

		/// <summary>Identificador de referencia a una entidad relacionada (opcional).</summary>
		/// <remarks>Útil para navegación contextual desde la notificación.</remarks>
		public int? ReferenciaId { get; set; }

		/// <summary>Usuario o proceso que generó la notificación.</summary>
		public string? CreadoPor { get; set; }
	}
}