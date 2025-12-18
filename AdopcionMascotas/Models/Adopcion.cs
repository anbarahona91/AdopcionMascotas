namespace AdopcionMascotas.Models
{
	/// <summary>
	/// Estados posibles del trámite de una solicitud de adopción.
	/// </summary>
	/// <remarks>Debe coincidir con los valores del CHECK <c>CK_SOLI_ESTADO</c> en BD.</remarks>
	public enum EstadoSolicitud { Pendiente, Aprobada, Rechazada, Cancelada, Finalizada }

	/// <summary>
	/// Tipos de seguimiento post-adopción.
	/// </summary>
	/// <remarks>Debe coincidir con los valores del CHECK <c>CK_SEG_TIPO</c> en BD.</remarks>
	public enum TipoSeguimiento { Llamada, Mensajeria, Email,Visita, Vacunacion, Otro }

	/// <summary>
	/// Estados del seguimiento programado.
	/// </summary>
	/// <remarks>Debe coincidir con los valores del CHECK <c>CK_SEG_ESTADO</c> en BD.</remarks>
	public enum EstadoSeguimiento { Pendiente, Realizado, Omitido, Cancelado, Reprogramado, Fallido }

	/// <summary>
	/// Entidad de dominio que representa una solicitud de adopción.
	/// </summary>
	/// <remarks>
	/// Se persiste en <c>MASCOTA.ADOPCION_SOLICITUD</c>. 
	/// <list type="bullet">
	///   <item><description><c>IdMascota</c> → FK a <c>MASCOTA.MASCOTA(ID_MASCOTA)</c>.</description></item>
	///   <item><description><c>IdAdoptante</c> e <c>IdRefugio</c> → FK a <c>MASCOTA.USUARIO</c> (columna PK/UNIQUE real).</description></item>
	/// </list>
	/// </remarks>
	public sealed class SolicitudAdopcion
	{
		/// <summary>Identificador único de la solicitud.</summary>
		public int Id { get; set; }

		/// <summary>Identificador de la mascota solicitada.</summary>
		public int IdMascota { get; set; }

		/// <summary>Identificador del usuario adoptante.</summary>
		public int IdAdoptante { get; set; }

		/// <summary>Identificador del usuario/refugio que gestiona la solicitud.</summary>
		public int IdRefugio { get; set; }

		/// <summary>Estado actual del trámite de adopción.</summary>
		public EstadoSolicitud Estado { get; set; }

		/// <summary>Mensaje u observación enviada con la solicitud.</summary>
		public string? Mensaje { get; set; }

		/// <summary>Fecha y hora de creación del registro.</summary>
		public DateTime FechaCreacion { get; set; }

		/// <summary>Usuario o proceso que creó el registro.</summary>
		public string? CreadoPor { get; set; }

		/// <summary>Fecha y hora de última actualización.</summary>
		public DateTime? FechaActualizacion { get; set; }

		/// <summary>Usuario o proceso que realizó la última actualización.</summary>
		public string? ActualizadoPor { get; set; }

		/// <summary>Indicador lógico de actividad de la solicitud.</summary>
		/// <remarks>Equivale a la columna <c>ACTIVO</c> (S/N) en BD.</remarks>
		public bool Activo { get; set; } = true;

		/// <summary>Nombre del adoptante.</summary>
		public string AdoptanteNombre { get; set; } = "";

		/// <summary>Nombre de la mascota solicitada.</summary>
		public string MascotaNombre { get; set; } = "";

		/// <summary>Nombre del usuario/refugio que gestiona la solicitud.</summary>
		public string RefugioNombre { get; set; } = "";
	}

	/// <summary>
	/// Registro de una adopción concretada (cierre de una solicitud como “Finalizada”).
	/// </summary>
	/// <remarks>Se persiste en <c>MASCOTA.ADOPCION_REGISTRO</c>.</remarks>
	public sealed class RegistroAdopcion
	{
		/// <summary>Identificador único del registro de adopción.</summary>
		public int Id { get; set; }

		/// <summary>Identificador de la solicitud que dio origen a la adopción.</summary>
		public int IdSolicitud { get; set; }

		/// <summary>Fecha en que se concretó la adopción.</summary>
		public DateTime FechaAdopcion { get; set; }

		/// <summary>Notas u observaciones del cierre.</summary>
		public string? Observacion { get; set; }

		/// <summary>Usuario o proceso que creó el registro.</summary>
		public string? CreadoPor { get; set; }

		/// <summary>Fecha de creación del registro.</summary>
		public DateTime FechaCreacion { get; set; }
	}

	/// <summary>
	/// Seguimiento post-adopción (visitas, vacunaciones, otros controles).
	/// </summary>
	/// <remarks>Se persiste en <c>MASCOTA.ADOPCION_SEGUIMIENTO</c>.</remarks>
	public sealed class SeguimientoAdopcion
	{
		/// <summary>Identificador único del seguimiento.</summary>
		public int Id { get; set; }

		/// <summary>Identificador de la solicitud a la que pertenece el seguimiento.</summary>
		public int IdSolicitud { get; set; }

		/// <summary>Tipo de seguimiento a realizar.</summary>
		public TipoSeguimiento Tipo { get; set; }

		/// <summary>Fecha programada para realizar el seguimiento.</summary>
		public DateTime FechaProgramada { get; set; }

		/// <summary>Estado actual del seguimiento programado.</summary>
		public EstadoSeguimiento Estado { get; set; }

		/// <summary>Notas u observaciones del seguimiento.</summary>
		public string? Notas { get; set; }

		/// <summary>Usuario o proceso que creó el registro.</summary>
		public string? CreadoPor { get; set; }

		/// <summary>Fecha de creación del seguimiento.</summary>
		public DateTime FechaCreacion { get; set; }

		/// <summary>Usuario o proceso que realizó la última actualización.</summary>
		public string? ActualizadoPor { get; set; }

		/// <summary>Fecha y hora de última actualización.</summary>
		public DateTime? FechaActualizacion { get; set; }
	}
}