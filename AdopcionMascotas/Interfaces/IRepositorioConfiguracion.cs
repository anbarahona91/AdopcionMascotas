using AdopcionMascotas.Models;

namespace AdopcionMascotas.Interfaces
{
	/// <summary>
	/// Define el contrato para el acceso y actualización de la configuración general del sistema.
	/// Incluye parámetros de control como alertas, tiempos y comportamiento global.
	/// </summary>
	public interface IRepositorioConfiguracion
	{
		/// <summary>
		/// Obtiene la configuración actual del sistema.
		/// </summary>
		/// <returns>Objeto <see cref="Configuracion"/> con los parámetros actuales.</returns>
		Task<Configuracion> ObtenerConfiguracion();

		/// <summary>
		/// Guarda (actualiza) los valores de configuración del sistema.
		/// </summary>
		/// <param name="configuracion">Objeto <see cref="Configuracion"/> con los nuevos valores.</param>
		/// <returns>Cantidad de filas afectadas.</returns>
		Task<int> GuardarConfiguracion(Configuracion configuracion);
	}
}
