using AdopcionMascotas.Models;

namespace AdopcionMascotas.Interfaces
{
	/// <summary>
	/// Acceso a datos para solicitudes de voluntariado.
	/// </summary>
	public interface IRepositorioVoluntario
	{
		Task<int> CrearAsync(VoluntarioSolicitud entidad);
		Task<(IEnumerable<VoluntarioSolicitud> items, int total)> BuscarPaginadoAsync(string? q, EstadoVoluntario? estado, int? idRefugio, int pagina, int tamPagina);
		Task<VoluntarioSolicitud?> ObtenerPorIdAsync(int id);
		Task<bool> ActualizarEstadoAsync(int id, EstadoVoluntario nuevoEstado, string usuario);
		Task<bool> AsignarRefugioAsync(int id, int? idRefugio, string usuario);
		Task<bool> ArchivarAsync(int id, string usuario);
	}
}
