using System.Collections.Generic;
using System.Threading.Tasks;
using AdopcionMascotas.Models;

namespace AdopcionMascotas.Interfaces
{
	/// <summary>
	/// Contrato de acceso a datos para la gestión de notificaciones
	/// (bandeja, “campanita” y procesos automáticos).
	/// </summary>
	/// <remarks>
	/// Las implementaciones deben respetar las reglas de negocio:
	/// <list type="bullet">
	///   <item>Las notificaciones pendientes son aquellas no vencidas y no leídas.</item>
	///   <item><see cref="VencerExpiradas"/> debe ejecutarse de forma periódica (job/cron).</item>
	/// </list>
	/// </remarks>
	public interface IRepositorioNotificacion
	{
		// ==========================
		// Dashboard
		// ==========================

		/// <summary>
		/// Cuenta el total de notificaciones pendientes en todo el sistema.
		/// </summary>
		/// <returns>Número de notificaciones pendientes (global).</returns>
		Task<int> ContarPendientesGlobal();

		/// <summary>
		/// Cuenta las notificaciones pendientes dirigidas a un usuario específico.
		/// </summary>
		/// <param name="idUsuario">Identificador del usuario destinatario.</param>
		/// <returns>Cantidad de notificaciones pendientes del usuario.</returns>
		Task<int> ContarPendientesPorUsuario(int idUsuario);

		/// <summary>
		/// Cuenta los seguimientos/recordatorios pendientes asociados a un usuario.
		/// </summary>
		/// <param name="idUsuario">Identificador del usuario.</param>
		/// <returns>Número de seguimientos pendientes (para icono “campanita”/dashboard).</returns>
		Task<int> ContarSeguimientosPorUsuario(int idUsuario);

		// ==========================
		// CRUD mínimo
		// ==========================

		/// <summary>
		/// Crea una nueva notificación.
		/// </summary>
		/// <param name="n">Entidad <see cref="Notificacion"/> con los datos a persistir.</param>
		/// <returns>Identificador generado para la notificación.</returns>
		Task<int> Crear(Notificacion n);

		/// <summary>
		/// Marca una notificación como leída.
		/// </summary>
		/// <param name="idNotificacion">Identificador de la notificación.</param>
		Task MarcarComoLeida(int idNotificacion);

		/// <summary>
		/// Lista las notificaciones pendientes del usuario, limitadas por <paramref name="top"/>.
		/// </summary>
		/// <param name="idUsuario">Identificador del usuario destinatario.</param>
		/// <param name="top">Límite máximo de resultados (por defecto 10).</param>
		/// <returns>Secuencia de <see cref="Notificacion"/> pendientes del usuario.</returns>
		Task<IEnumerable<Notificacion>> ListarPendientesPorUsuario(int idUsuario, int top = 10);

		/// <summary>
		/// Marca como vencidas las notificaciones cuya fecha de vencimiento sea anterior a hoy
		/// y que aún no estén leídas.
		/// </summary>
		/// <remarks>
		/// Pensado para ejecutarse como tarea programada (job) y mantener la higiene de la bandeja.
		/// </remarks>
		Task VencerExpiradas();
	}
}
