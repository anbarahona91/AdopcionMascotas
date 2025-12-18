using AdopcionMascotas.Models.Seguridad;

namespace AdopcionMascotas.Interfaces.Seguridad
{
	/// <summary>
	/// Define los métodos para gestionar las solicitudes de recuperación de acceso.
	/// </summary>
	public interface IRepositorioRecuperacion
	{
		/// <summary>
		/// Crea una nueva solicitud de recuperación.
		/// </summary>
		/// <param name="solicitud">Objeto que contiene los datos de la solicitud.</param>
		Task Crear(SolicitudRecuperacion solicitud);

		/// <summary>
		/// Obtiene el listado completo de solicitudes de recuperación.
		/// </summary>
		/// <returns>Lista de solicitudes registradas.</returns>
		Task<List<SolicitudRecuperacion>> Obtener();

		/// <summary>
		/// Obtiene los detalles de una solicitud específica por su ID.
		/// </summary>
		/// <param name="id">Identificador único de la solicitud.</param>
		/// <returns>Objeto con la información de la solicitud encontrada.</returns>
		Task<SolicitudRecuperacion> ObtenerPorId(int id);

		/// <summary>
		/// Actualiza el estado de una solicitud de recuperación.
		/// </summary>
		/// <param name="id">Identificador de la solicitud a actualizar.</param>
		/// <param name="nuevoEstado">Nuevo estado a asignar (Pendiente, Atendida, Rechazada).</param>
		/// <param name="atendidoPor">Nombre del usuario que atendió la solicitud.</param>
		/// <param name="respuesta">Respuesta opcional o comentario que se agregará.</param>
		Task ActualizarEstado(int id, string nuevoEstado, string atendidoPor, string respuesta = null);
	}
}
