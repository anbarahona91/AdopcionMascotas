using AdopcionMascotas.Models.Seguridad;
using AdopcionMascotas.Models.ViewModels.Seguridad;

namespace AdopcionMascotas.Interfaces.Seguridad
{
	/// <summary>
	/// Define las operaciones de acceso a datos para la gestión de rutas protegidas del sistema,
	/// permitiendo mapear controladores y acciones con permisos específicos requeridos para acceder.
	/// </summary>
	/// <remarks>
	/// Esta interfaz forma parte del módulo de seguridad y autorización dinámica de rutas.  
	/// Su implementación permite registrar, editar, buscar y eliminar rutas vinculadas a permisos,
	/// lo que facilita el control granular del acceso en tiempo de ejecución.
	/// </remarks>
	public interface IRepositorioRutaPermiso
	{
		/// <summary>
		/// Obtiene el permiso requerido para acceder a una acción específica dentro de un controlador.
		/// </summary>
		/// <param name="controlador">Nombre del controlador.</param>
		/// <param name="accion">Nombre de la acción dentro del controlador.</param>
		/// <returns>Nombre del permiso requerido si existe; de lo contrario, null.</returns>
		Task<string> ObtenerPermisoPara(string controlador, string accion);

		/// <summary>
		/// Busca las rutas registradas en el sistema que coincidan con los filtros especificados.
		/// </summary>
		/// <param name="controlador">Filtro opcional por nombre del controlador.</param>
		/// <param name="accion">Filtro opcional por nombre de la acción.</param>
		/// <param name="permiso">Filtro opcional por nombre del permiso requerido.</param>
		/// <returns>Lista de rutas encontradas que coinciden con los criterios de búsqueda.</returns>
		Task<IEnumerable<RutaPermisoViewModel>> Buscar(string controlador, string accion, string permiso);

		/// <summary>
		/// Inserta una nueva ruta protegida en la base de datos, asociándola con un permiso requerido.
		/// </summary>
		/// <param name="ruta">Instancia de <see cref="RutaPermiso"/> que contiene los datos de la nueva ruta protegida.</param>
		/// <returns>Identificador único (ID) generado para la ruta registrada.</returns>
		/// <remarks>
		/// Este método almacena en la tabla <c>RUTA_PERMISO</c> la combinación de controlador y acción,
		/// junto con el permiso requerido. Utiliza <c>RETURNING INTO</c> para obtener el ID generado automáticamente.
		/// </remarks>
		Task<int> Crear(RutaPermiso ruta);

		/// <summary>
		/// Actualiza los datos de una ruta protegida existente.
		/// </summary>
		/// <param name="modelo">Modelo con los nuevos valores de la ruta.</param>
		/// <returns>True si la actualización fue exitosa; False si no se encontró la ruta o no se modificó.</returns>
		Task<bool> Actualizar(RutaPermisoViewModel modelo);

		/// <summary>
		/// Elimina una ruta protegida por su identificador único.
		/// </summary>
		/// <param name="id">ID de la ruta a eliminar.</param>
		/// <returns>True si la eliminación fue exitosa; False en caso contrario.</returns>
		Task<bool> Eliminar(int id);

		/// <summary>
		/// Obtiene los detalles completos de una ruta protegida por su ID.
		/// </summary>
		/// <param name="id">Identificador único de la ruta.</param>
		/// <returns>Objeto <see cref="RutaPermisoViewModel"/> con los datos de la ruta, o null si no existe.</returns>
		Task<RutaPermisoViewModel> ObtenerPorId(int id);

		/// <summary>
		/// Obtiene todas las rutas protegidas registradas en la base de datos.
		/// </summary>
		/// <remarks>
		/// Este método consulta la tabla <c>RUTA_PROTEGIDA</c> y devuelve una lista completa de rutas,
		/// incluyendo información como controlador, acción, si están protegidas o no, la fecha de registro
		/// y el usuario que las registró.
		/// </remarks>
		/// <returns>
		/// Lista de objetos <see cref="RutaPermiso"/> que representan las rutas almacenadas en la base de datos.
		/// </returns>
		Task<List<RutaPermiso>> Listar();

		/// <summary>
		/// Actualiza el permiso requerido para una ruta protegida específica en la base de datos.
		/// </summary>
		/// <param name="idRuta">Identificador único de la ruta que se desea actualizar.</param>
		/// <param name="permiso">Nombre del nuevo permiso que se asignará a la ruta.</param>
		/// <returns>Una tarea que representa la operación asincrónica.</returns>
		/// <remarks>
		/// Este método modifica el campo <c>PERMISO_REQUERIDO</c> en la tabla <c>RUTA_PERMISO</c>
		/// para la ruta con el ID especificado. No realiza validaciones previas de existencia.
		/// </remarks>
		Task ActualizarPermiso(int idRuta, string permiso);
	}
}
