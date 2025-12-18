using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Models;
using Dapper;
using System.Data;

namespace AdopcionMascotas.Repositorios
{
	/// <summary>
	/// Implementación de <see cref="IRepositorioReporteInconveniente"/> para la gestión de reportes de inconvenientes.
	/// </summary>
	public class RepositorioReporteInconveniente : IRepositorioReporteInconveniente
	{
		private readonly IDbConnection _conexion;
		private readonly ILogger<RepositorioReporteInconveniente> _logger;

		/// <summary>
		/// Constructor con inyección de dependencias.
		/// </summary>
		/// <param name="conexion">Conexión a Oracle.</param>
		/// <param name="logger">Logger para trazabilidad.</param>
		public RepositorioReporteInconveniente(
			IDbConnection conexion,
			ILogger<RepositorioReporteInconveniente> logger)
		{
			_conexion = conexion;
			_logger = logger;
		}

		/// <inheritdoc/>
		public async Task<int> Insertar(ReporteInconveniente reporte)
		{
			try
			{
				const string sql = @"
					INSERT INTO MASCOTA.REPORTE_INCONVENIENTE (
						NOMBRE,
						CORREO,
						CATEGORIA,
						DESCRIPCION,
						URL_VISTA,
						FECHA_REPORTE,
						ESTADO,
						RESPUESTA,
						ES_ANONIMO
					) VALUES (
						:Nombre,
						:Correo,
						:Categoria,
						:Descripcion,
						:UrlVista,
						SYSDATE,
						:Estado,
						NULL,
						:EsAnonimo
					)";

				return await _conexion.ExecuteAsync(sql, new
				{
					reporte.Nombre,
					reporte.Correo,
					reporte.Categoria,
					reporte.Descripcion,
					reporte.UrlVista,
					reporte.Estado,
					EsAnonimo = reporte.EsAnonimo ? 1 : 0
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al insertar reporte de inconveniente.");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<IEnumerable<ReporteInconveniente>> ObtenerTodos()
		{
			try
			{
				const string sql = @"
					SELECT 
						ID,
						NOMBRE,
						CORREO,
						CATEGORIA,
						DESCRIPCION,
						URL_VISTA AS UrlVista,
						FECHA_REPORTE AS FechaReporte,
						ESTADO,
						RESPUESTA,
						ES_ANONIMO AS EsAnonimo
					FROM MASCOTA.REPORTE_INCONVENIENTE
					ORDER BY FECHA_REPORTE DESC";

				return await _conexion.QueryAsync<ReporteInconveniente>(sql);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener todos los reportes de inconveniente.");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<ReporteInconveniente?> ObtenerPorId(int id)
		{
			try
			{
				const string sql = @"
					SELECT 
						ID,
						NOMBRE,
						CORREO,
						CATEGORIA,
						DESCRIPCION,
						URL_VISTA AS UrlVista,
						FECHA_REPORTE AS FechaReporte,
						ESTADO,
						RESPUESTA,
						ES_ANONIMO AS EsAnonimo
					FROM MASCOTA.REPORTE_INCONVENIENTE
					WHERE ID = :Id";

				return await _conexion.QueryFirstOrDefaultAsync<ReporteInconveniente>(sql, new { Id = id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Error al obtener reporte con ID {id}");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<int> Actualizar(ReporteInconveniente reporte)
		{
			try
			{
				const string sql = @"
					UPDATE MASCOTA.REPORTE_INCONVENIENTE
					SET 
						ESTADO = :Estado,
						RESPUESTA = :Respuesta
					WHERE ID = :Id";

				return await _conexion.ExecuteAsync(sql, new
				{
					reporte.Estado,
					reporte.Respuesta,
					reporte.Id
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Error al actualizar el estado del reporte con ID {reporte.Id}");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<IEnumerable<ReporteInconveniente>> Buscar(string estado, string categoria, DateTime? desde, DateTime? hasta)
		{
			try
			{
				var filtros = new List<string>();
				var parametros = new DynamicParameters();

				if (!string.IsNullOrWhiteSpace(estado))
				{
					filtros.Add("ESTADO = :Estado");
					parametros.Add("Estado", estado);
				}

				if (!string.IsNullOrWhiteSpace(categoria))
				{
					filtros.Add("CATEGORIA = :Categoria");
					parametros.Add("Categoria", categoria);
				}

				if (desde.HasValue)
				{
					filtros.Add("FECHA_REPORTE >= :Desde");
					parametros.Add("Desde", desde.Value);
				}

				if (hasta.HasValue)
				{
					filtros.Add("FECHA_REPORTE <= :Hasta");
					parametros.Add("Hasta", hasta.Value);
				}

				var where = filtros.Count > 0 ? "WHERE " + string.Join(" AND ", filtros) : "";

				var sql = $@"
					SELECT 
						ID,
						NOMBRE,
						CORREO,
						CATEGORIA,
						DESCRIPCION,
						URL_VISTA AS UrlVista,
						FECHA_REPORTE AS FechaReporte,
						ESTADO,
						RESPUESTA,
						ES_ANONIMO AS EsAnonimo
					FROM MASCOTA.REPORTE_INCONVENIENTE
					{where}
					ORDER BY FECHA_REPORTE DESC";

				return await _conexion.QueryAsync<ReporteInconveniente>(sql, parametros);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al buscar reportes de inconveniente con filtros.");
				throw;
			}
		}
	}
}
