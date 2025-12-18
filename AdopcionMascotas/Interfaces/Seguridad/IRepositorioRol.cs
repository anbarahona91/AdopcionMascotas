using AdopcionMascotas.Models.Seguridad.AdopcionMascotas.Models;
using AdopcionMascotas.Models.Seguridad;

namespace AdopcionMascotas.Interfaces.Seguridad
{
	/// <summary>
	/// Define el contrato para la gestión de roles dentro del sistema,
	/// incluyendo operaciones CRUD y asignación de permisos.
	/// </summary>
	public interface IRepositorioRol
	{
		/// <summary>
		/// Obtiene un rol por su identificador único.
		/// </summary>
		/// <param name="id">ID del rol.</param>
		/// <returns>Instancia del rol encontrado o null si no existe.</returns>
		Task<Rol> ObtenerPorId(int id);

		/// <summary>
		/// Obtiene el listado completo de roles existentes.
		/// </summary>
		/// <returns>Colección de roles.</returns>
		Task<IEnumerable<Rol>> Listar();

		/// <summary>
		/// Inserta un nuevo rol en la base de datos y devuelve el ID generado.
		/// </summary>
		/// <param name="rol">Objeto <see cref="Rol"/> que contiene los datos del nuevo rol a registrar.</param>
		/// <returns>Un entero que representa el ID del nuevo rol generado automáticamente por la base de datos.</returns>
		/// <remarks>
		/// El campo <c>FECHA_CREACION</c> se establece automáticamente con <c>SYSDATE</c> (fecha actual del servidor).
		/// </remarks>
		Task<int> Crear(Rol rol);

		/// <summary>
		/// Actualiza los datos de un rol existente.
		/// </summary>
		/// <param name="rol">Objeto con los datos actualizados.</param>
		Task Actualizar(Rol rol);

		/// <summary>
		/// Elimina un rol de forma permanente por su ID.
		/// </summary>
		/// <param name="id">ID del rol a eliminar.</param>
		Task Eliminar(int id);

		/// <summary>
		/// Asigna una lista de permisos a un rol, reemplazando los anteriores.
		/// </summary>
		/// <param name="idRol">ID del rol.</param>
		/// <param name="idsPermisos">Lista de IDs de permisos.</param>
		Task AsignarPermisos(int idRol, List<int> idsPermisos);


		/// <summary>
		/// Obtiene los permisos asignados a un rol.
		/// </summary>
		/// <param name="idRol">ID del rol.</param>
		/// <returns>Listado de permisos.</returns>
		Task<IEnumerable<Permiso>> ObtenerPermisos(int idRol);

		/// <summary>
		/// Obtiene la lista de permisos asignados a un rol específico mediante la relación ROL_PERMISO.
		/// </summary>
		/// <param name="idRol">Identificador del rol del cual se desean obtener los permisos.</param>
		/// <returns>Una colección de objetos <see cref="Permiso"/> que representan los permisos asignados al rol.</returns>
		/// <exception cref="System.Exception">Se lanza si ocurre un error al consultar la base de datos.</exception>
		/// <remarks>
		/// Este método consulta los permisos vinculados indirectamente mediante la tabla intermedia ROL_PERMISO.
		/// </remarks>
		Task<IEnumerable<Permiso>> ObtenerPermisosPorRol(int idRol);

		/// <summary>
		/// Realiza una búsqueda paginada de roles en función del nombre, estado y la página solicitada.
		/// </summary>
		/// <param name="nombre">Nombre parcial del rol a buscar. Si es null, se omite el filtro.</param>
		/// <param name="estado">Estado del rol a filtrar (por ejemplo, "Activo"). Si es null, se incluyen todos los estados.</param>
		/// <param name="pagina">Número de página a recuperar (base 1).</param>
		/// <param name="tamanioPagina">Cantidad de registros por página.</param>
		/// <returns>Una colección de roles que coinciden con los criterios especificados.</returns>
		Task<IEnumerable<Rol>> BuscarRoles(string nombre, string estado, int pagina, int tamanioPagina);


		/// <summary>
		/// Cuenta la cantidad total de roles que coinciden con los filtros especificados.
		/// </summary>
		/// <param name="nombre">Nombre parcial del rol a buscar. Si es null, se omite el filtro.</param>
		/// <param name="estado">Estado del rol a filtrar (por ejemplo, "Activo"). Si es null, se incluyen todos los estados.</param>
		/// <returns>El número total de roles que cumplen con los filtros.</returns>
		Task<int> ContarRoles(string nombre, string estado);
	}
}