namespace AdopcionMascotas.Models
{
	/// <summary>
	/// Estados para la solicitud de voluntariado.
	/// </summary>
	public enum EstadoVoluntario
	{
		Pendiente = 0,
		Aprobado = 1,
		Rechazado = 2,
		Archivado = 3
	}

	/// <summary>
	/// Solicitud de voluntariado realizada desde el formulario público.
	/// </summary>
	public class VoluntarioSolicitud
	{
		public int Id { get; set; }
		public string NombreCompleto { get; set; } = "";
		public string Correo { get; set; } = "";
		public string? Telefono { get; set; }
		public string? Departamento { get; set; }   // texto libre
		public string? Municipio { get; set; }      // texto libre
		public string Disponibilidad { get; set; } = "Flexible"; // EntreSemana | FinesDeSemana | Flexible
		public string? AreasInteres { get; set; }
		public string? Mensaje { get; set; }
		public int? IdRefugio { get; set; }
		public EstadoVoluntario Estado { get; set; } = EstadoVoluntario.Pendiente;
		public DateTime FechaCreacion { get; set; }
		public DateTime? FechaActualizacion { get; set; }
		public string? CreadoPor { get; set; }
		public string? ActualizadoPor { get; set; }
	}
}
