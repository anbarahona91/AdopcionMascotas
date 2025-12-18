using System.Threading.Tasks;

namespace AdopcionMascotas.Interfaces.Seguridad
{
	/// <summary>
	/// Repositorio para gestionar el <c>rate limiting</c> del flujo de
	/// recuperación de contraseña (por correo e IP).
	/// </summary>
	/// <remarks>
	/// Este repositorio consulta y registra intentos de recuperación en una ventana móvil
	/// de 24 horas para aplicar políticas anti-abuso (throttling / cooldown).
	/// </remarks>
	public interface IRepositorioRateRecuperacion
	{
		/// <summary>
		/// Cuenta la cantidad de intentos de recuperación registrados en las últimas 24 horas,
		/// discriminando por correo e IP.
		/// </summary>
		/// <param name="correo">Correo electrónico del solicitante.</param>
		/// <param name="ip">Dirección IP de origen de la solicitud.</param>
		/// <returns>
		/// Una tupla con dos valores:
		/// <list type="bullet">
		///   <item><description><c>porCorreo</c>: Total de intentos en 24h para el <paramref name="correo"/>.</description></item>
		///   <item><description><c>porIp</c>: Total de intentos en 24h para la <paramref name="ip"/>.</description></item>
		/// </list>
		/// </returns>
		/// <remarks>
		/// La ventana de tiempo es de 24 horas previas a la invocación (p. ej. <c>SYSDATE - 1</c>).
		/// </remarks>
		Task<(int porCorreo, int porIp)> ContarIntentos24hAsync(string correo, string ip);

		/// <summary>
		/// Registra un nuevo intento de recuperación de contraseña.
		/// </summary>
		/// <param name="correo">Correo electrónico del solicitante.</param>
		/// <param name="ip">Dirección IP de origen de la solicitud.</param>
		/// <returns>Tarea asincrónica que completa cuando el intento ha sido persistido.</returns>
		/// <remarks>
		/// Debe persistir un registro con fecha/hora del sistema (p. ej. <c>SYSDATE</c>)
		/// para que pueda ser considerado en el conteo de la ventana de 24 horas.
		/// </remarks>
		Task RegistrarIntentoAsync(string correo, string ip);
	}
}
