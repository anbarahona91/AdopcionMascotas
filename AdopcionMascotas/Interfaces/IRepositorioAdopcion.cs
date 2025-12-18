using System.Collections.Generic;
using System.Threading.Tasks;
using AdopcionMascotas.Models;

namespace AdopcionMascotas.Interfaces
{
	/// <summary>
	/// Contrato de acceso a datos para el módulo de adopciones:
	/// solicitudes, registro de adopciones y seguimientos.
	/// </summary>
	/// <remarks>
	/// Las implementaciones deben aplicar filtros de seguridad por usuario/refugio
	/// cuando corresponda, y respetar las reglas de negocio (p. ej., transición
	/// válida de estados, unicidad de solicitud activa, etc.).
	/// </remarks>
	public interface IRepositorioAdopcion
	{
		// ==========================
		// Conteos para dashboard
		// ==========================

		/// <summary>
		/// Cuenta el total de adopciones finalizadas en el sistema.
		/// </summary>
		/// <returns>Número de registros con adopción finalizada.</returns>
		Task<int> ContarFinalizadas();

		/// <summary>
		/// Cuenta las solicitudes <see cref="EstadoSolicitud.Pendiente"/> asignadas
		/// a un refugio específico.
		/// </summary>
		/// <param name="idRefugio">Identificador del refugio (usuario/organización).</param>
		/// <returns>Cantidad de solicitudes pendientes del refugio.</returns>
		Task<int> ContarPendientesPorRefugio(int idRefugio);

		/// <summary>
		/// Cuenta las solicitudes finalizadas (adopción concretada) para un refugio.
		/// </summary>
		/// <param name="idRefugio">Identificador del refugio.</param>
		/// <returns>Cantidad de adopciones finalizadas del refugio.</returns>
		Task<int> ContarFinalizadasPorRefugio(int idRefugio);

		// ==========================
		// Solicitudes
		// ==========================

		/// <summary>
		/// Crea una nueva solicitud de adopción.
		/// </summary>
		/// <param name="s">Entidad con los datos de la solicitud.</param>
		/// <returns>Identificador generado para la solicitud.</returns>
		Task<int> CrearSolicitud(SolicitudAdopcion s);

		/// <summary>
		/// Obtiene una solicitud por su identificador.
		/// </summary>
		/// <param name="id">Identificador de la solicitud.</param>
		/// <returns>
		/// Instancia de <see cref="SolicitudAdopcion"/> si existe; en caso contrario, <c>null</c>.
		/// </returns>
		Task<SolicitudAdopcion?> ObtenerSolicitud(int id);

		/// <summary>
		/// Actualiza el estado de una solicitud de adopción.
		/// </summary>
		/// <param name="idSolicitud">Identificador de la solicitud.</param>
		/// <param name="nuevoEstado">Nuevo estado a establecer.</param>
		/// <param name="usuarioAct">Usuario que realiza la actualización (auditoría).</param>
		Task ActualizarEstadoSolicitud(int idSolicitud, EstadoSolicitud nuevoEstado, string usuarioAct);

		/// <summary>
		/// Actualiza el estado de una solicitud <b>solo si</b> su estado actual coincide con el esperado.
		/// </summary>
		/// <param name="idSolicitud">Identificador de la solicitud a actualizar.</param>
		/// <param name="estadoActualEsperado">Estado que se espera tenga actualmente la solicitud.</param>
		/// <param name="nuevoEstado">Nuevo estado a establecer si la precondición se cumple.</param>
		/// <param name="usuarioAct">Usuario del sistema que realiza la actualización (auditoría).</param>
		/// <returns>
		/// <c>true</c> si exactamente una fila fue actualizada (éxito); 
		/// <c>false</c> si no se actualizó (no existía, no coincidía el estado actual, o error).
		/// </returns>
		/// <remarks>
		/// Útil para evitar condiciones de carrera cuando múltiples actores intentan cambiar el estado.
		/// Recomendado envolver transiciones complejas en una transacción cuando haya más de una operación.
		/// </remarks>
		Task<bool> ActualizarEstadoSolicitudSi(int idSolicitud, EstadoSolicitud estadoActualEsperado, EstadoSolicitud nuevoEstado, string usuarioAct);

		/// <summary>
		/// Lista las solicitudes de adopción realizadas por un adoptante,
		/// opcionalmente filtradas por estado.
		/// </summary>
		/// <param name="idAdoptante">Identificador del usuario adoptante.</param>
		/// <param name="estado">Estado opcional para filtrar (si es <c>null</c>, devuelve todos).</param>
		/// <returns>Secuencia de <see cref="SolicitudAdopcion"/>.</returns>
		Task<IEnumerable<SolicitudAdopcion>> ListarSolicitudesPorAdoptante(int idAdoptante, EstadoSolicitud? estado = null);

		/// <summary>
		/// Lista las solicitudes asignadas a un refugio, con filtro opcional por estado
		/// y paginación básica.
		/// </summary>
		/// <param name="idRefugio">Identificador del refugio.</param>
		/// <param name="estado">Estado opcional para filtrar (si es <c>null</c>, devuelve todos).</param>
		/// <param name="pagina">Página a recuperar (1-based). Por defecto 1.</param>
		/// <param name="tam">Tamaño de página (número de filas por página). Por defecto 20.</param>
		/// <returns>Secuencia paginada de <see cref="SolicitudAdopcion"/>.</returns>
		/// <remarks>
		/// La implementación debe aplicar un orden determinístico (por ejemplo, por fecha de creación descendente)
		/// y traducir <paramref name="pagina"/> y <paramref name="tam"/> a la sintaxis de paginación de la base de datos.
		/// </remarks>
		Task<IEnumerable<SolicitudAdopcion>> ListarSolicitudesPorRefugio(int idRefugio, EstadoSolicitud? estado = null, int pagina = 1, int tam = 20);

		// ==========================
		// Registro de adopción
		// ==========================

		/// <summary>
		/// Registra una adopción finalizada a partir de una solicitud.
		/// </summary>
		/// <param name="r">Entidad con los datos del registro de adopción.</param>
		/// <returns>Identificador generado del registro de adopción.</returns>
		/// <remarks>
		/// La implementación debe crear la fila en <c>ADOPCION_REGISTRO</c> y
		/// marcar la solicitud asociada como <see cref="EstadoSolicitud.Finalizada"/>.
		/// </remarks>
		Task<int> RegistrarAdopcion(RegistroAdopcion r);

		// ==========================
		// Seguimientos
		// ==========================

		/// <summary>
		/// Crea un seguimiento post-adopción para una solicitud.
		/// </summary>
		/// <param name="seg">Entidad con la información del seguimiento.</param>
		/// <returns>Identificador generado del seguimiento.</returns>
		Task<int> CrearSeguimiento(SeguimientoAdopcion seg);

		/// <summary>
		/// Lista los seguimientos asociados a una solicitud dada.
		/// </summary>
		/// <param name="idSolicitud">Identificador de la solicitud.</param>
		/// <returns>Secuencia de <see cref="SeguimientoAdopcion"/> asociados.</returns>
		Task<IEnumerable<SeguimientoAdopcion>> ListarSeguimientosPorSolicitud(int idSolicitud);

		/// <summary>
		/// Cuenta los seguimientos pendientes para un usuario (adoptante o refugio),
		/// útil para indicadores de dashboard.
		/// </summary>
		/// <param name="idUsuario">Identificador del usuario.</param>
		/// <returns>Cantidad de seguimientos pendientes.</returns>
		Task<int> ContarSeguimientosPendientesPorUsuario(int idUsuario);

		/// <summary>
		/// Actualiza el estado de un seguimiento post-adopción.
		/// </summary>
		/// <param name="idSeguimiento">Identificador del seguimiento.</param>
		/// <param name="nuevoEstado">Nuevo estado a establecer.</param>
		/// <param name="usuarioAct">Usuario que realiza la actualización (auditoría).</param>
		Task ActualizarEstadoSeguimiento(int idSeguimiento, EstadoSeguimiento nuevoEstado, string usuarioAct);

		// ==========================
		// Helpers
		// ==========================

		/// <summary>
		/// Cambia el estado de adopción de la mascota asociada a una solicitud.
		/// </summary>
		/// <param name="idSolicitud">Identificador de la solicitud de adopción.</param>
		/// <param name="nuevoEstadoAdopcion">
		/// Nuevo estado de adopción a establecer para la mascota. 
		/// Valores esperados: "DISPONIBLE", "RESERVADA", "ADOPTADA", "NO_ADOPTABLE" (u otros definidos en dominio).
		/// </param>
		/// <returns>
		/// <para><c>true</c> si se actualizó exactamente un registro (éxito).</para>
		/// <para><c>false</c> si no se pudo actualizar (solicitud inexistente, mascota inexistente, estado inválido, etc.).</para>
		/// </returns>
		/// <remarks>
		/// Reglas:
		/// <list type="bullet">
		/// <item><description>La solicitud debe existir.</description></item>
		/// <item><description>La solicitud debe estar vinculada a una mascota activa (no eliminada).</description></item>
		/// <item><description>El nuevo estado debe ser válido según la política de transiciones.</description></item>
		/// </list>
		/// Auditoría: se recomienda actualizar usuario/fecha de modificación en <c>MASCOTA</c>.
		/// </remarks>
		Task CambiarEstadoMascotaPorSolicitud(int idSolicitud, string nuevoEstadoAdopcion);
	}
}
