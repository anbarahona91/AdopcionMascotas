using System.ComponentModel.DataAnnotations;

namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// Formulario público de voluntariado.
	/// </summary>
	public class VoluntarioFormularioViewModel
	{
		[Required, StringLength(120)]
		public string NombreCompleto { get; set; } = "";

		[Required, EmailAddress, StringLength(120)]
		public string Correo { get; set; } = "";

		[Phone, StringLength(30)]
		public string? Telefono { get; set; }

		[StringLength(80)]
		public string? Departamento { get; set; }

		[StringLength(80)]
		public string? Municipio { get; set; }

		[Required]
		public string Disponibilidad { get; set; } = "Flexible"; // opciones del select

		[StringLength(400)]
		public string? AreasInteres { get; set; }

		[StringLength(1000)]
		public string? Mensaje { get; set; }
	}

	/// <summary>
	/// Filtro + página para la bandeja admin/refugio.
	/// </summary>
	public class VoluntarioFiltroViewModel
	{
		public string? Q { get; set; }
		public EstadoVoluntario? Estado { get; set; }
		public int? IdRefugio { get; set; }
		public int Pagina { get; set; } = 1;
		public int TamPagina { get; set; } = 20;
	}

	public class VoluntarioListadoViewModel
	{
		public IEnumerable<VoluntarioSolicitud> Items { get; set; } = Enumerable.Empty<VoluntarioSolicitud>();
		public int Total { get; set; }
		public VoluntarioFiltroViewModel Filtro { get; set; } = new();
	}
}
