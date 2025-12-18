using AdopcionMascotas.Models.Seguridad.AdopcionMascotas.Models;
using AdopcionMascotas.Models.Seguridad;
using AdopcionMascotas.Models.Enums;
using AdopcionMascotas.Models.ViewModels.Seguridad;

namespace AdopcionMascotas.Interfaces.Seguridad
{
	/// <summary>
	/// Define las operaciones disponibles para la gestión de usuarios dentro del sistema,
	/// incluyendo creación, consulta, actualización, desactivación, y asignación de roles o permisos.
	/// </summary>
	public interface IRepositorioUsuario
	{
		/// <summary>
		/// Obtiene un usuario según su identificador único.
		/// </summary>
		/// <param name="id">ID del usuario.</param>
		/// <returns>Instancia de <see cref="Usuario"/> o null si no se encuentra.</returns>
		Task<Usuario> ObtenerPorId(int id);

		/// <summary>
		/// Obtiene un usuario según su nombre de usuario (login).
		/// </summary>
		/// <param name="usuarioSistema">Nombre de usuario.</param>
		/// <returns>Instancia de <see cref="Usuario"/> o null si no se encuentra.</returns>
		Task<Usuario> ObtenerPorUsuario(string usuarioSistema);

		/// <summary>
		/// Obtiene el listado completo de usuarios registrados en el sistema.
		/// </summary>
		Task<IEnumerable<Usuario>> Listar();

		/// <summary>
		/// Crea un nuevo usuario en la base de datos.
		/// </summary>
		/// <param name="usuario">Entidad con los datos del usuario.</param>
		/// <returns>ID generado del nuevo usuario.</returns>
		Task<int> Crear(Usuario usuario);

		/// <summary>
		/// Actualiza la información general de un usuario en la base de datos.
		/// Si el estado del usuario ya no es 'Bloqueado', se restablecen los campos de bloqueo.
		/// </summary>
		/// <param name="usuario">Objeto <see cref="Usuario"/> con los datos actualizados.</param>
		/// <exception cref="System.Exception">Se lanza si ocurre un error al consultar la base de datos.</exception>
		Task Actualizar(Usuario usuario);

		/// <summary>
		/// Marca como inactivo un usuario sin eliminarlo físicamente.
		/// </summary>
		/// <param name="id">ID del usuario a desactivar.</param>
		Task Desactivar(int id);

		/// <summary>
		/// Asigna una lista de roles a un usuario, reemplazando los anteriores.
		/// </summary>
		/// <param name="idUsuario">ID del usuario.</param>
		/// <param name="idsRoles">Lista de IDs de roles a asignar.</param>
		Task AsignarRoles(int idUsuario, List<int> idsRoles);

		/// <summary>
		/// Asigna permisos directos a un usuario, sin depender de los roles.
		/// </summary>
		/// <param name="idUsuario">ID del usuario.</param>
		/// <param name="idsPermisos">Lista de IDs de permisos a asignar.</param>
		Task AsignarPermisos(int idUsuario, List<int> idsPermisos);

		/// <summary>
		/// Obtiene los roles asignados a un usuario.
		/// </summary>
		/// <param name="idUsuario">ID del usuario.</param>
		Task<IEnumerable<Rol>> ObtenerRoles(int idUsuario);

		/// <summary>
		/// Obtiene los permisos directos asignados a un usuario (sin incluir los de roles).
		/// </summary>
		/// <param name="idUsuario">ID del usuario.</param>
		Task<IEnumerable<Permiso>> ObtenerPermisos(int idUsuario);

		/// <summary>
		/// Obtiene todos los permisos asignados a un usuario, ya sea mediante sus roles o de forma directa.
		/// </summary>
		/// <param name="usuarioSistema">Nombre de usuario en el sistema (columna USUARIO).</param>
		/// <returns>
		/// Una colección única de nombres de permisos asociados al usuario, obtenidos tanto por relación de roles
		/// (<c>ROL_PERMISO</c>) como por asignación directa (<c>USUARIO_PERMISO</c>).
		/// </returns>
		/// <remarks>
		/// - Utiliza dos consultas unidas por <c>UNION</c> para combinar permisos provenientes de roles
		///   y permisos asignados directamente.
		/// - Devuelve resultados distintos para evitar duplicados si el mismo permiso se asigna por ambas vías.
		/// </remarks>
		Task<IEnumerable<string>> ObtenerPermisosPorUsuario(string usuarioSistema);

		/// <summary>
		/// Obtiene la lista completa de permisos del sistema, indicando cuáles están asignados directamente a un usuario específico.
		/// </summary>
		/// <param name="idUsuario">Identificador del usuario para el cual se consultan los permisos.</param>
		/// <returns>
		/// Una colección de objetos <see cref="PermisoAsignadoUsuarioViewModel"/> que indican el estado de asignación
		/// de cada permiso al usuario indicado.
		/// </returns>
		/// <remarks>
		/// Este método realiza una consulta LEFT JOIN entre la tabla <c>PERMISO</c> y <c>USUARIO_PERMISO</c>,
		/// marcando con <c>Asignado = true</c> aquellos permisos que ya están asignados directamente al usuario.
		/// </remarks>
		Task<IEnumerable<PermisoAsignadoUsuarioViewModel>> ObtenerPermisosDisponiblesPorUsuario(int idUsuario);

		/// <summary>
		/// Verifica si ya existe un correo electrónico registrado en la tabla <c>USUARIO</c>.
		/// </summary>
		/// <param name="correo">Correo electrónico a verificar.</param>
		/// <returns>
		/// <c>true</c> si el correo ya está registrado; de lo contrario, <c>false</c>.
		/// </returns>
		/// <exception cref="System.Exception">Se lanza si ocurre un error al consultar la base de datos.</exception>
		Task<bool> ExisteCorreo(string correo);

		/// <summary>
		/// Verifica si existe un usuario registrado con el nombre de usuario proporcionado.
		/// </summary>
		/// <param name="usuarioSistema">Nombre de usuario a verificar (no sensible a mayúsculas).</param>
		/// <returns>
		/// Un valor <c>true</c> si el usuario existe en la base de datos; de lo contrario, <c>false</c>.
		/// </returns>
		/// <exception cref="System.Exception">Se lanza si ocurre un error al consultar la base de datos.</exception>
		Task<bool> ExisteUsuario(string usuarioSistema);

		/// <summary>
		/// Realiza una búsqueda paginada de usuarios con filtros opcionales por nombre y estado.
		/// </summary>
		/// <param name="nombre">Nombre o parte del nombre del usuario a buscar (opcional).</param>
		/// <param name="estado">Estado del usuario (Ej. "Activo", "Inactivo") (opcional).</param>
		/// <param name="pagina">Número de página a recuperar (1 basado en índice).</param>
		/// <param name="tamanioPagina">Cantidad de registros por página.</param>
		/// <returns>Una lista paginada de usuarios que coinciden con los criterios de búsqueda.</returns>
		/// <exception cref="System.Exception">Se lanza si ocurre un error al consultar la base de datos.</exception>
		Task<IEnumerable<UsuarioListadoViewModel>> BuscarUsuarios(string nombre, EstadoUsuario? estado, int pagina, int tamanioPagina);

		/// <summary>
		/// Cuenta el total de usuarios que coinciden con los filtros de búsqueda proporcionados.
		/// </summary>
		/// <param name="nombre">Nombre o parte del nombre del usuario (opcional).</param>
		/// <param name="estado">Estado del usuario (Ej. "Activo", "Inactivo") (opcional).</param>
		/// <returns>El número total de usuarios que cumplen con los criterios de búsqueda.</returns>
		/// <exception cref="System.Exception">Se lanza si ocurre un error al consultar la base de datos.</exception>
		Task<int> ContarUsuarios(string nombre, EstadoUsuario? estado);

		/// <summary>
		/// Incrementa en uno el contador de intentos fallidos de inicio de sesión para el usuario especificado.
		/// </summary>
		/// <param name="idUsuario">Identificador del usuario que ha fallado al iniciar sesión.</param>
		Task RegistrarIntentoFallido(int idUsuario);

		/// <summary>
		/// Reinicia a cero el contador de intentos fallidos de inicio de sesión para el usuario especificado.
		/// Generalmente se ejecuta después de un inicio de sesión exitoso.
		/// </summary>
		/// <param name="idUsuario">Identificador del usuario que ha iniciado sesión correctamente.</param>
		Task ReiniciarIntentos(int idUsuario);

		/// <summary>
		/// Marca al usuario como bloqueado por seguridad debido a múltiples intentos fallidos.
		/// Establece el campo <c>BLOQUEADO</c> en "SI" y registra la <c>FECHA_BLOQUEO</c>.
		/// </summary>
		/// <param name="idUsuario">Identificador del usuario a bloquear.</param>
		Task Bloquear(int idUsuario);

		/// <summary>
		/// Verifica si un usuario se encuentra actualmente bloqueado.
		/// </summary>
		/// <param name="idUsuario">Identificador del usuario a validar.</param>
		/// <returns><c>true</c> si el usuario está bloqueado; de lo contrario, <c>false</c>.</returns>
		Task<bool> EstaBloqueado(int idUsuario);

		/// <summary>
		/// Actualiza la contraseña de un usuario en la base de datos.
		/// </summary>
		/// <param name="idUsuario">Identificador del usuario al que se desea cambiar la contraseña.</param>
		/// <param name="nuevaClave">Nueva contraseña en texto plano que será hasheada antes de guardarse.</param>
		/// <remarks>
		/// La contraseña se encripta utilizando el algoritmo BCrypt antes de almacenarla.
		/// El cambio se registra mediante logging informativo. En caso de error, se captura y se vuelve a lanzar la excepción.
		/// </remarks>
		/// <exception cref="Exception">Se lanza si ocurre un error durante la operación de actualización en la base de datos.</exception>
		Task ActualizarClave(int idUsuario, string nuevaClave);

		/// <summary>
		/// Devuelve los usuarios activos que tienen asignado un rol específico.
		/// </summary>
		Task<IEnumerable<Usuario>> ObtenerUsuariosPorRol(string nombreRol);

		/// <summary>
		/// Obtiene el nombre completo de un usuario por su ID.
		/// </summary>
		/// <param name="idUsuario">ID del usuario.</param>
		/// <returns>Nombre del usuario, o una cadena vacía si no se encuentra.</returns>
		Task<string> ObtenerNombrePorId(int idUsuario);

		/// <summary>
		/// Cuenta el total de usuarios registrados en el sistema.
		/// </summary>
		/// <returns></returns>
		Task<int> ContarUsuarios();
	}
}
