using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad.AdopcionMascotas.Models;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace AdopcionMascotas.Repositorios.Seguridad
{
	/// <summary>
	/// Implementación de <see cref="IRepositorioPermiso"/> que utiliza Oracle y Dapper
	/// para la gestión de permisos del sistema.
	/// </summary>
	public class RepositorioPermiso : IRepositorioPermiso
	{

		private readonly IDbConnection _conexion;
		private readonly ILogger<RepositorioUsuario> _logger;

		public RepositorioPermiso(
			IDbConnection conexion,
			ILogger<RepositorioUsuario> logger)
		{
			this._conexion = conexion;
			this._logger = logger;
		}

		/// <inheritdoc />
		public async Task<Permiso> ObtenerPorId(int id)
		{
			try
			{
				string sql = @"
								SELECT 
									ID,
									NOMBRE,
									DESCRIPCION,
									ESTADO,
									FECHA_CREACION AS FechaCreacion,
									CREADO_POR AS CreadoPor
								FROM MASCOTA.PERMISO
								WHERE ID = :Id";

				return await _conexion.QueryFirstOrDefaultAsync<Permiso>(sql, new { Id = id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener permiso por ID");
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<IEnumerable<Permiso>> Listar()
		{
			try
			{
				string sql = @"
								SELECT 
									ID,
									NOMBRE,
									DESCRIPCION,
									ESTADO,
									FECHA_CREACION AS FechaCreacion,
									CREADO_POR AS CreadoPor
								FROM MASCOTA.PERMISO
								ORDER BY NOMBRE";

				return await _conexion.QueryAsync<Permiso>(sql);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener lista de permisos");
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<int> Crear(Permiso permiso)
		{
			try
			{
				string sql = @"
								INSERT INTO MASCOTA.PERMISO (
									NOMBRE, DESCRIPCION, FECHA_CREACION, CREADO_POR, ESTADO
								) VALUES (:Nombre, :Descripcion, SYSDATE, :CreadoPor, :Estado)
								RETURNING ID INTO :Id";

				var parametros = new DynamicParameters(permiso);
				parametros.Add(":Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

				await _conexion.ExecuteAsync(sql, parametros);
				return parametros.Get<int>("Id");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al crear permiso");
				throw;
			}
		}

		/// <inheritdoc />
		public async Task Actualizar(Permiso permiso)
		{
			try
			{
				string sql = @"
								UPDATE MASCOTA.PERMISO SET
									NOMBRE = :Nombre,
									DESCRIPCION = :Descripcion,
									ESTADO = :Estado
								WHERE ID = :Id";

				await _conexion.ExecuteAsync(sql, permiso);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al actualizar permiso ID {Id}", permiso.Id);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task Eliminar(int id)
		{
			try
			{
				string sql = "DELETE FROM MASCOTA.PERMISO WHERE ID = :Id";
				await _conexion.ExecuteAsync(sql, new { Id = id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al eliminar permiso ID {Id}", id);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<IEnumerable<Permiso>> Buscar(string nombre, int pagina, int tamanio)
		{
			string sql = @"
							SELECT *
							FROM (
								SELECT 
									P.ID,
									P.NOMBRE,      
									P.DESCRIPCION,
									P.ESTADO,
									P.FECHA_CREACION AS FechaCreacion,
									ROW_NUMBER() OVER (ORDER BY P.NOMBRE) AS Rn
								FROM MASCOTA.PERMISO P
								WHERE (:Nombre IS NULL OR UPPER(P.NOMBRE) LIKE '%' || UPPER(:Nombre) || '%')
							)
							WHERE Rn BETWEEN (:Offset + 1) AND (:Offset + :Tamanio)
						";

			return await _conexion.QueryAsync<Permiso>(sql, new
			{
				Nombre = nombre,
				Offset = (pagina - 1) * tamanio,
				Tamanio = tamanio
			});
		}

		/// <inheritdoc />
		public async Task<int> Contar(string nombre)
		{
			string sql = @"
							SELECT COUNT(*)
							FROM MASCOTA.PERMISO
							WHERE (:Nombre IS NULL OR UPPER(NOMBRE) LIKE '%' || UPPER(:Nombre) || '%')
						";

			return await _conexion.ExecuteScalarAsync<int>(sql, new { Nombre = nombre });
		}

		/// <inheritdoc />
		public async Task<bool> ExistePorNombre(string nombre)
		{
			string sql = "SELECT COUNT(*) FROM MASCOTA.PERMISO WHERE UPPER(NOMBRE) = UPPER(:Nombre)";
			var total = await _conexion.ExecuteScalarAsync<int>(sql, new { Nombre = nombre });
			return total > 0;
		}
	}
}
