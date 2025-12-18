using AdopcionMascotas.Models;

namespace AdopcionMascotas.Interfaces
{
	/// <summary>
	/// Define las operaciones de acceso a datos para los reportes de inconvenientes enviados por los usuarios.
	/// </summary>
	public interface IRepositorioReporteInconveniente
	{
		/// <summary>
		/// Inserta un nuevo reporte de inconveniente en la base de datos.
		/// </summary>
		/// <param name="reporte">Objeto con la información del reporte.</param>
		/// <returns>Cantidad de filas afectadas.</returns>
		Task<int> Insertar(ReporteInconveniente reporte);

		/// <summary>
		/// Obtiene todos los reportes registrados.
		/// </summary>
		Task<IEnumerable<ReporteInconveniente>> ObtenerTodos();

		/// <summary>
		/// Obtiene un reporte por su identificador.
		/// </summary>
		Task<ReporteInconveniente> ObtenerPorId(int id);

		/// <summary>
		/// Actualiza el estado o respuesta de un reporte existente.
		/// </summary>
		Task<int> Actualizar(ReporteInconveniente reporte);

		/// <summary>
		/// Busca reportes por filtros: estado, categoría o fechas.
		/// </summary>
		Task<IEnumerable<ReporteInconveniente>> Buscar(string estado, string categoria, DateTime? desde, DateTime? hasta);
	}
}
