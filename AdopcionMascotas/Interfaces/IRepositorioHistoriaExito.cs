using AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels;

namespace AdopcionMascotas.Interfaces
{
	/// <summary>
	/// Contrato de acceso a datos para Historias de Éxito.
	/// </summary>
	/// <remarks>
	/// <para>Lecturas públicas consumen la vista <c>VW_HISTORIA_PUBLICA</c>;
	/// operaciones de backoffice escriben/leen la tabla <c>HISTORIA_EXITO</c>.</para>
	/// <para>Se recomienda aplicar soft delete y control editorial (estado) a nivel de repositorio.</para>
	/// </remarks>
	public interface IRepositorioHistoriaExito
	{
		// ─────────────────────────────────────────────────────────────────────────
		// Público (VW)
		// ─────────────────────────────────────────────────────────────────────────

		/// <summary>
		/// Busca historias públicas paginadas (solo <c>PUBLICADA</c> y no eliminadas).
		/// </summary>
		/// <param name="q">Texto libre para buscar en campos relevantes (nombre mascota, resumen, relato).</param>
		/// <param name="especie">Filtro por especie (p. ej., "Perro", "Gato", "Otro").</param>
		/// <param name="anio">Filtro por año de adopción (opcional).</param>
		/// <param name="pagina">Número de página (1-based).</param>
		/// <param name="tamPagina">Tamaño de página (registros por página).</param>
		/// <returns>
		/// Tupla con <c>items</c> (colección de <see cref="HistoriaPublicaDto"/>) y <c>total</c> (registros coincidentes).
		/// </returns>
		/// <remarks>
		/// Fuente: <c>VW_HISTORIA_PUBLICA</c>. Debe excluir estados no publicados y eliminados.
		/// </remarks>
		Task<(IEnumerable<HistoriaPublicaDto> items, int total)> BuscarPublicoAsync(
			string? q, string? especie, int? anio, int pagina, int tamPagina);

		/// <summary>
		/// Obtiene una historia pública por <paramref name="id"/> o por <paramref name="slug"/>.
		/// </summary>
		/// <param name="id">Identificador de historia (opcional si se usa slug).</param>
		/// <param name="slug">Slug amigable de la historia (opcional si se usa id).</param>
		/// <returns>
		/// DTO público <see cref="HistoriaPublicaDto"/> o <c>null</c> si no existe/visible.
		/// </returns>
		/// <remarks>
		/// Si ambos parámetros se proporcionan, el <paramref name="id"/> debe tener prioridad.
		/// </remarks>
		Task<HistoriaPublicaDto?> ObtenerPublicoPorIdOSlugAsync(int? id, string? slug);

		// ─────────────────────────────────────────────────────────────────────────
		// Backoffice (tabla)
		// ─────────────────────────────────────────────────────────────────────────

		/// <summary>
		/// Crea una nueva historia de éxito en <c>HISTORIA_EXITO</c>.
		/// </summary>
		/// <param name="entidad">Entidad a persistir (incluye auditoría mínima).</param>
		/// <returns>Id generado (PK).</returns>
		/// <remarks>
		/// Debe inicializar <c>Estado</c> (p. ej. <c>PENDIENTE</c>) y setear <c>CreadoPor/CreadoEn</c>.
		/// </remarks>
		Task<int> CrearAsync(HistoriaExito entidad);

		/// <summary>
		/// Actualiza una historia existente.
		/// </summary>
		/// <param name="entidad">Entidad con datos actualizados (mismo Id).</param>
		/// <returns><c>true</c> si se afectó exactamente una fila; en otro caso <c>false</c>.</returns>
		/// <remarks>
		/// Debe actualizar <c>ModificadoPor/ModificadoEn</c>. Se recomienda validar que no esté eliminada.
		/// </remarks>
		Task<bool> ActualizarAsync(HistoriaExito entidad);

		/// <summary>
		/// Cambia el estado editorial de una historia (BORRADOR|PENDIENTE|PUBLICADA|RECHAZADA).
		/// </summary>
		/// <param name="id">Identificador de la historia.</param>
		/// <param name="nuevoEstado">Nuevo estado a aplicar.</param>
		/// <param name="usuario">Usuario que realiza la operación (auditoría).</param>
		/// <returns><c>true</c> si se actualizó; <c>false</c> si no se afectó ninguna fila.</returns>
		/// <remarks>
		/// Al publicar, se recomienda setear <c>FechaPublicacion</c>. Validar transiciones permitidas.
		/// </remarks>
		Task<bool> CambiarEstadoAsync(int id, string nuevoEstado, string? usuario);

		/// <summary>
		/// Realiza eliminación lógica (soft delete) marcando <c>ELIMINADO='S'</c>.
		/// </summary>
		/// <param name="id">Identificador de la historia.</param>
		/// <param name="usuario">Usuario que elimina (auditoría).</param>
		/// <returns><c>true</c> si se afectó una fila; en otro caso <c>false</c>.</returns>
		/// <remarks>
		/// No debe borrar físicamente; las consultas públicas deben excluir registros eliminados.
		/// </remarks>
		Task<bool> EliminarLogicoAsync(int id, string? usuario);

		/// <summary>
		/// Busca historias para backoffice con filtros y paginación.
		/// </summary>
		/// <param name="q">Texto libre para buscar en nombre/resumen/relato.</param>
		/// <param name="estado">Filtro por estado editorial (opcional).</param>
		/// <param name="pagina">Número de página (1-based).</param>
		/// <param name="tamPagina">Tamaño de página (registros por página).</param>
		/// <returns>
		/// Tupla con <c>items</c> (<see cref="HistoriaExito"/>) y <c>total</c> coincidencias.
		/// </returns>
		/// <remarks>
		/// Debe incluir registros no publicados y permitir filtrar por <c>ELIMINADO</c> si el UI lo soporta.
		/// </remarks>
		Task<(IEnumerable<HistoriaExito> items, int total)> BuscarAdminAsync(
			string? q, string? estado, int pagina, int tamPagina);

		/// <summary>
		/// Obtiene una historia por Id (área administrativa).
		/// </summary>
		/// <param name="id">Identificador de la historia.</param>
		/// <returns>
		/// Entidad <see cref="HistoriaExito"/> o <c>null</c> si no existe.
		/// </returns>
		Task<HistoriaExito?> ObtenerPorIdAsync(int id);
	}
}
