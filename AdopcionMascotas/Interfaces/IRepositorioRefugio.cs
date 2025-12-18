using AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels;

namespace AdopcionMascotas.Interfaces
{
	/// <summary>
	/// Contrato de acceso a datos para la entidad <see cref="Refugio"/>.
	/// Expone operaciones de consulta paginada, CRUD básico, cambios de estado y validaciones de unicidad.
	/// </summary>
	public interface IRepositorioRefugio
	{
		/// <summary>
		/// Busca refugios con filtros y paginación.
		/// </summary>
		/// <param name="q">
		/// Texto libre (opcional). Suele aplicarse sobre Nombre, Alias, Email u otros campos relevantes.
		/// </param>
		/// <param name="estado">
		/// Filtro por estado (opcional). Valores esperados: <c>"ACTIVO"</c>, <c>"INACTIVO"</c> o <c>null</c> / vacío para no filtrar.
		/// </param>
		/// <param name="pagina">
		/// Número de página (1-based). Debe ser &gt;= 1.
		/// </param>
		/// <param name="tamanoPagina">
		/// Tamaño de página (registros por página). Debe ser &gt;= 1.
		/// </param>
		/// <returns>
		/// Una tupla con:
		/// <list type="number">
		///   <item><description><c>Items</c>: secuencia de <see cref="RefugioListadoViewModel"/> para la página solicitada.</description></item>
		///   <item><description><c>Total</c>: total de registros que cumplen los criterios (sin paginar).</description></item>
		/// </list>
		/// </returns>
		Task<(IEnumerable<RefugioListadoViewModel> Items, int Total)> BuscarPaginadoAsync(string? q, string? estado, int pagina, int tamanoPagina);

		/// <summary>
		/// Obtiene un refugio por su identificador.
		/// </summary>
		/// <param name="id">Identificador del refugio.</param>
		/// <returns>
		/// La entidad <see cref="Refugio"/> si existe y no está eliminada lógicamente; en caso contrario, <c>null</c>.
		/// </returns>
		Task<Refugio?> ObtenerPorIdAsync(int id);

		/// <summary>
		/// Crea un nuevo refugio.
		/// </summary>
		/// <param name="entidad">Entidad a persistir (se esperan campos mínimos validados a nivel de dominio).</param>
		/// <returns>Identificador generado (PK) del nuevo registro.</returns>
		Task<int> CrearAsync(Refugio entidad);

		/// <summary>
		/// Actualiza un refugio existente.
		/// </summary>
		/// <param name="entidad">Entidad con los cambios a aplicar (incluye <see cref="Refugio.Id"/>).</param>
		/// <returns>
		/// <c>true</c> si se actualizó al menos una fila; <c>false</c> si no existía o no hubo cambios.
		/// </returns>
		Task<bool> ActualizarAsync(Refugio entidad);

		/// <summary>
		/// Cambia el estado del refugio (p. ej. ACTIVO/INACTIVO) registrando auditoría.
		/// </summary>
		/// <param name="id">Identificador del refugio.</param>
		/// <param name="nuevoEstado">Nuevo estado a establecer (ej.: <c>"ACTIVO"</c> o <c>"INACTIVO"</c>).</param>
		/// <param name="usuario">Usuario responsable de la acción (auditoría).</param>
		/// <returns>
		/// <c>true</c> si se actualizó el estado; <c>false</c> si no existía o el estado ya era el mismo.
		/// </returns>
		Task<bool> CambiarEstadoAsync(int id, string nuevoEstado, string usuario);

		/// <summary>
		/// Realiza borrado lógico del refugio (marca el registro como eliminado) registrando auditoría.
		/// </summary>
		/// <param name="id">Identificador del refugio.</param>
		/// <param name="usuario">Usuario responsable de la acción (auditoría).</param>
		/// <returns>
		/// <c>true</c> si se marcó como eliminado; <c>false</c> si no existía o ya estaba eliminado.
		/// </returns>
		Task<bool> EliminarLogicoAsync(int id, string usuario);

		/// <summary>
		/// Verifica si existe otro refugio con el mismo nombre.
		/// </summary>
		/// <param name="nombre">Nombre a verificar (comparación usualmente case-insensitive/trimmed).</param>
		/// <param name="excluirId">
		/// Id a excluir de la comprobación (útil en edición). Si es <c>null</c>, no se excluye ninguno.
		/// </param>
		/// <returns><c>true</c> si existe un duplicado; en caso contrario, <c>false</c>.</returns>
		Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);

		/// <summary>
		/// Verifica si existe otro refugio con el mismo email.
		/// </summary>
		/// <param name="email">Email a verificar (comparación usualmente case-insensitive/trimmed).</param>
		/// <param name="excluirId">
		/// Id a excluir de la comprobación (útil en edición). Si es <c>null</c>, no se excluye ninguno.
		/// </param>
		/// <returns><c>true</c> si existe un duplicado; en caso contrario, <c>false</c>.</returns>
		Task<bool> ExisteEmailAsync(string email, int? excluirId = null);

		/// <summary>
		/// Obtiene un listado compacto (Id, Nombre) para combos/selects.
		/// </summary>
		/// <returns>Secuencia con tuplas (Id, Nombre) de refugios vigentes/visibles.</returns>
		Task<IEnumerable<(int Id, string Nombre)>> ObtenerListadoSelectAsync();
	}
}
