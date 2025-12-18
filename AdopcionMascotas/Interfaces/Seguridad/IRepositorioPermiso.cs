using AdopcionMascotas.Models.Seguridad.AdopcionMascotas.Models;

namespace AdopcionMascotas.Interfaces.Seguridad
{
	/// <summary>
	/// Define el contrato para las operaciones CRUD sobre los permisos del sistema.
	/// </summary>
	public interface IRepositorioPermiso
	{
		/// <summary>
		/// Obtiene un permiso por su identificador único.
		/// </summary>
		/// <param name="id">ID del permiso.</param>
		/// <returns>Permiso correspondiente o null si no se encuentra.</returns>
		Task<Permiso> ObtenerPorId(int id);

		/// <summary>
		/// Recupera todos los permisos registrados en el sistema.
		/// </summary>
		/// <returns>Colección de permisos.</returns>
		Task<IEnumerable<Permiso>> Listar();

		/// <summary>
		/// Crea un nuevo permiso en la base de datos.
		/// </summary>
		/// <param name="permiso">Objeto con los datos del permiso.</param>
		/// <returns>ID generado para el permiso creado.</returns>
		Task<int> Crear(Permiso permiso);

		/// <summary>
		/// Actualiza la información de un permiso existente.
		/// </summary>
		/// <param name="permiso">Permiso con los datos modificados.</param>
		Task Actualizar(Permiso permiso);

		/// <summary>
		/// Elimina un permiso de forma permanente por su ID.
		/// </summary>
		/// <param name="id">Identificador del permiso a eliminar.</param>
		Task Eliminar(int id);

		/// <summary>
		/// Busca permisos utilizando un filtro opcional por nombre y retorna los resultados paginados.
		/// </summary>
		/// <param name="nombre">Texto parcial para filtrar permisos por nombre (opcional).</param>
		/// <param name="pagina">Número de página a consultar (inicia en 1).</param>
		/// <param name="tamanio">Cantidad de registros por página.</param>
		/// <returns>Una lista de permisos que coinciden con el filtro y la paginación.</returns>
		Task<IEnumerable<Permiso>> Buscar(string nombre, int pagina, int tamanio);

		/// <summary>
		/// Cuenta la cantidad total de permisos que coinciden con un filtro por nombre.
		/// </summary>
		/// <param name="nombre">Texto parcial del nombre del permiso (opcional).</param>
		/// <returns>El número total de registros que cumplen con el filtro especificado.</returns>
		Task<int> Contar(string nombre);

		/// <summary>
		/// Verifica si ya existe un permiso registrado con el nombre especificado, sin distinguir mayúsculas.
		/// </summary>
		/// <param name="nombre">Nombre del permiso a verificar.</param>
		/// <returns>
		/// Retorna <c>true</c> si el permiso ya existe en la base de datos; de lo contrario, <c>false</c>.
		/// </returns>
		Task<bool> ExistePorNombre(string nombre);
	}
}
