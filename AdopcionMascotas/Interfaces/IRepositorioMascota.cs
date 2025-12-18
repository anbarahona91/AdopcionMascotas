using AdopcionMascotas.Models.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdopcionMascotas.Interfaces
{
	/// <summary>
	/// Contrato de acceso a datos para consultas públicas de mascotas
	/// (destacadas y disponibles para adopción).
	/// </summary>
	/// <remarks>
	/// Esta interfaz está pensada para lecturas en el sitio público.
	/// Las implementaciones deberían aplicar filtros de estado (p. ej., solo
	/// mascotas activas/publicadas) y un ordenamiento consistente.
	/// </remarks>
	public interface IRepositorioMascota
	{
		/// <summary>
		/// Obtiene un listado de mascotas destacadas para la página de inicio.
		/// </summary>
		/// <param name="top">
		/// Límite máximo de registros a devolver (por defecto 4).
		/// Se recomienda un rango pequeño para optimizar tiempos de respuesta.
		/// </param>
		/// <returns>
		/// Lista de <see cref="MascotaDestacadaDto"/> ordenada de forma consistente
		/// (p. ej., por prioridad de destaque y/o fecha de publicación descendente).
		/// Si no hay resultados, retorna una lista vacía.
		/// </returns>
		/// <remarks>
		/// La implementación debería filtrar por estado “publicada/visible” y,
		/// si aplica, por un flag de “destacada”.
		/// </remarks>
		Task<List<MascotaDestacadaDto>> ObtenerDestacadasAsync(int top = 4);

		/// <summary>
		/// Obtiene el listado público de mascotas disponibles para adopción.
		/// </summary>
		/// <param name="top">
		/// Límite máximo de registros a devolver (por defecto 30).
		/// Ajusta este valor según la paginación o la vista.
		/// </param>
		/// <returns>
		/// Lista de <see cref="MascotaDestacadaDto"/> lista para renderizar en el
		/// catálogo de adopción. Si no hay resultados, retorna una lista vacía.
		/// </returns>
		/// <remarks>
		/// La implementación debería:
		/// <list type="bullet">
		///   <item>Filtrar por estado “disponible/visible”.</item>
		///   <item>Aplicar orden (p. ej., más recientes primero).</item>
		///   <item>Respetar el límite <paramref name="top"/> para eficiencia.</item>
		/// </list>
		/// </remarks>
		Task<List<MascotaDestacadaDto>> ObtenerListadoAdopcionAsync(int top = 30);

		/// <summary>
		/// Devuelve el total de mascotas activas en el sistema (no adoptadas ni inactivas).
		/// </summary>
		Task<int> ContarActivas();

		/// <summary>
		/// Devuelve la cantidad de mascotas disponibles pertenecientes a un refugio.
		/// </summary>
		Task<int> ContarDisponiblesPorRefugio(int idRefugio);

		/// <summary>
		/// Busca mascotas aplicando filtros opcionales y devuelve un resultado paginado.
		/// </summary>
		/// <param name="q">
		/// Texto libre para coincidencia parcial sobre el campo indexado de búsqueda 
		/// (se normaliza/usa con <c>LIKE</c>), por ejemplo nombre, raza o color.
		/// </param>
		/// <param name="especie">
		/// Filtro por especie (p. ej. <c>PERRO</c>, <c>GATO</c>, <c>OTRO</c>). Si es nulo o vacío, no se aplica.
		/// </param>
		/// <param name="estadoAdopcion">
		/// Filtro por estado de adopción (p. ej. <c>DISPONIBLE</c>, <c>RESERVADO</c>, <c>EN_PROCESO</c>, 
		/// <c>ADOPTADO</c>, <c>NO_ADOPTABLE</c>). Si es nulo o vacío, no se aplica.
		/// </param>
		/// <param name="tamano">
		/// Filtro por tamaño (p. ej. <c>PEQUENO</c>, <c>MEDIANO</c>, <c>GRANDE</c>). Si es nulo o vacío, no se aplica.
		/// </param>
		/// <param name="pagina">
		/// Número de página (1-based). Valores menores a 1 se normalizan a 1.
		/// </param>
		/// <param name="tamanoPagina">
		/// Cantidad de elementos por página. Se acota al rango [5, 60].
		/// </param>
		/// <returns>
		/// Una tupla con:
		/// <list type="bullet">
		/// <item><description><c>Items</c>: secuencia de filas (dinámicas) de la página solicitada.</description></item>
		/// <item><description><c>Total</c>: total de registros que cumplen los filtros (sin paginar).</description></item>
		/// </list>
		/// </returns>
		Task<(IEnumerable<dynamic> Items, int Total)> BuscarPaginadoAsync(
			string? q, string? especie, string? estadoAdopcion, string? tamano, int pagina, int tamanoPagina);

		/// <summary>
		/// Crea una mascota en la tabla <c>MASCOTA</c>.
		/// </summary>
		/// <param name="modelo">Objeto con los campos mapeables a columnas.</param>
		/// <param name="usuario">Usuario responsable de la creación (auditoría).</param>
		/// <returns>Id generado (<c>ID_MASCOTA</c>).</returns>
		Task<int> CrearAsync(object modelo, string usuario);

		/// <summary>
		/// Actualiza una mascota por Id aplicando control de concurrencia optimista.
		/// </summary>
		/// <param name="id">Identificador de la mascota.</param>
		/// <param name="modelo">Objeto con los nuevos valores.</param>
		/// <param name="usuario">Usuario que actualiza (auditoría).</param>
		/// <param name="rowVersion">Versión esperada de fila (<c>VERSION_FILA</c>).</param>
		/// <returns>Número de filas afectadas (0 si la versión no coincide).</returns>
		Task<int> ActualizarAsync(int id, object modelo, string usuario, long rowVersion);

		/// <summary>
		/// Marca una mascota como eliminada lógicamente (soft delete).
		/// </summary>
		/// <param name="id">Identificador de la mascota.</param>
		/// <param name="usuario">Usuario que realiza la eliminación.</param>
		/// <returns>Número de filas afectadas (0 si ya estaba eliminada).</returns>
		Task<int> EliminarLogicoAsync(int id, string usuario);

		/// <summary>
		/// Obtiene una mascota por Id (solo registros no eliminados).
		/// </summary>
		/// <param name="id">Identificador de la mascota.</param>
		/// <returns>
		/// Objeto dinámico con los campos principales y metadatos de auditoría; 
		/// <c>null</c> si no existe o está eliminada.
		/// </returns>
		Task<dynamic?> ObtenerPorIdAsync(int id);

		/// <summary>
		/// Obtiene el detalle público de una mascota para su visualización en el sitio (sección “Adopta”),
		/// aplicando las reglas de visibilidad correspondientes (solo registros publicados/no eliminados).
		/// </summary>
		/// <param name="id">
		/// Identificador de la mascota.
		/// </param>
		/// <returns>
		/// Un <see cref="MascotaDetalleViewModel"/> con la información lista para mostrar al público,
		/// o <c>null</c> si no existe, está eliminada o no es visible públicamente.
		/// </returns>
		/// <remarks>
		/// Debe excluir campos sensibles o internos del backoffice y, de ser necesario,
		/// mapear valores por defecto (p. ej. imagen por defecto cuando no hay <c>FotoUrl</c>).
		/// Es habitual incluir datos derivados (edad amigable, textos de etiquetas, etc.).
		/// </remarks>
		/// <example>
		/// var dto = await _repoMascota.ObtenerDetallePublicoAsync(id);
		/// if (dto is null) return NotFound();
		/// return View(dto);
		/// </example>
		Task<MascotaDetalleViewModel?> ObtenerDetallePublicoAsync(int id);

	}
}
