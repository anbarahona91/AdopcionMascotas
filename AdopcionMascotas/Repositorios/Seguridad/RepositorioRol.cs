using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad.AdopcionMascotas.Models;
using AdopcionMascotas.Models.Seguridad;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace AdopcionMascotas.Repositorios.Seguridad
{
	/// <summary>
	/// Implementación de <see cref="IRepositorioRol"/> utilizando Oracle y Dapper.
	/// Gestiona operaciones relacionadas a roles y sus permisos en el sistema.
	/// </summary>
	public class RepositorioRol : IRepositorioRol
	{
		private readonly IDbConnection _conexion;
		private readonly ILogger<RepositorioUsuario> _logger;

		public RepositorioRol(
			IDbConnection conexion,
			ILogger<RepositorioUsuario> logger)
		{
			this._conexion = conexion;
			this._logger = logger;
		}

		/// <inheritdoc />
		public async Task<Rol> ObtenerPorId(int id)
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
								FROM MASCOTA.ROL
								WHERE ID = :Id";

				return await _conexion.QueryFirstOrDefaultAsync<Rol>(sql, new { Id = id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener rol por ID");
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<IEnumerable<Rol>> Listar()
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
							FROM MASCOTA.ROL
							ORDER BY NOMBRE";

				return await _conexion.QueryAsync<Rol>(sql);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener roles");
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<int> Crear(Rol rol)
		{
			try
			{
				string sql = @"
								INSERT INTO MASCOTA.ROL (
									NOMBRE, DESCRIPCION, ESTADO, FECHA_CREACION, CREADO_POR
								) VALUES (
									:Nombre, :Descripcion, :Estado, SYSDATE, :CreadoPor
								)
								RETURNING ID INTO :Id";

				var parametros = new DynamicParameters(rol);
				parametros.Add(":Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

				await _conexion.ExecuteAsync(sql, parametros);
				return parametros.Get<int>("Id");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al crear rol");
				throw;
			}
		}

		/// <inheritdoc />
		public async Task Actualizar(Rol rol)
		{
			try
			{
				string sql = @"
							UPDATE MASCOTA.ROL SET
								NOMBRE = :Nombre,
								DESCRIPCION = :Descripcion,
								ESTADO = :Estado
							WHERE ID = :Id";

				await _conexion.ExecuteAsync(sql, rol);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al actualizar rol ID {Id}", rol.Id);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task Eliminar(int id)
		{
			try
			{
				string sql = "DELETE FROM MASCOTA.ROL WHERE ID = :Id";

				await _conexion.ExecuteAsync(sql, new { Id = id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al eliminar rol ID {Id}", id);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task AsignarPermisos(int idRol, List<int> idsPermisos)
		{
			try
			{
				if (_conexion.State != ConnectionState.Open)
					_conexion.Open();

				using var transaccion = _conexion.BeginTransaction();

				string eliminarSql = "DELETE FROM MASCOTA.ROL_PERMISO WHERE ID_ROL = :IdRol";
				await _conexion.ExecuteAsync(eliminarSql, new { IdRol = idRol }, transaccion);

				string insertarSql = @"
									INSERT INTO MASCOTA.ROL_PERMISO (ID_ROL, ID_PERMISO, FECHA_ASIGNACION)
									VALUES (:IdRol, :IdPermiso, SYSDATE)";

				foreach (var idPermiso in idsPermisos.Distinct())
				{
					await _conexion.ExecuteAsync(insertarSql, new { IdRol = idRol, IdPermiso = idPermiso }, transaccion);
				}

				transaccion.Commit();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al asignar permisos al rol ID {Id}", idRol);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<IEnumerable<Permiso>> ObtenerPermisos(int idRol)
		{
			try
			{
				string sql = @"
								SELECT 
									P.ID,
									P.NOMBRE,
									P.DESCRIPCION,
									P.FECHA_CREACION AS FechaCreacion,
									P.CREADO_POR AS CreadoPor
								FROM MASCOTA.PERMISO P
								INNER JOIN MASCOTA.ROL_PERMISO RP ON RP.ID_PERMISO = P.ID
								WHERE RP.ID_ROL = :IdRol";

				return await _conexion.QueryAsync<Permiso>(sql, new { IdRol = idRol });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener permisos del rol ID {Id}", idRol);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<IEnumerable<Permiso>> ObtenerPermisosPorRol(int idRol)
		{
			try
			{
				string sql = @"
								SELECT 
									P.ID AS Id,
									P.NOMBRE AS Nombre,
									P.DESCRIPCION AS Descripcion
								FROM MASCOTA.ROL_PERMISO RP
								INNER JOIN MASCOTA.PERMISO P ON P.ID = RP.ID_PERMISO
								WHERE RP.ID_ROL = :IdRol
							";

				return await _conexion.QueryAsync<Permiso>(sql, new { IdRol = idRol });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener permisos asignados al rol {IdRol}", idRol);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<IEnumerable<Rol>> BuscarRoles(string nombre, string estado, int pagina, int tamanioPagina)
		{
			try
			{
				string sql = @"
						SELECT *
						FROM (
							SELECT 
								R.ID AS Id,
								R.NOMBRE AS Nombre,
								R.DESCRIPCION AS Descripcion,
								R.ESTADO AS Estado,
								ROW_NUMBER() OVER (ORDER BY R.NOMBRE) AS Rn
							FROM MASCOTA.ROL R
							WHERE (:Nombre IS NULL OR UPPER(R.NOMBRE) LIKE '%' || UPPER(:Nombre) || '%')
							  AND (:Estado IS NULL OR R.ESTADO = :Estado)
						)
						WHERE Rn BETWEEN (:Offset + 1) AND (:Offset + :Tamanio)
					";

				return await _conexion.QueryAsync<Rol>(sql, new
				{
					Nombre = nombre,
					Estado = estado,
					Offset = (pagina - 1) * tamanioPagina,
					Tamanio = tamanioPagina
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al intentar buscar roles");
				throw;
			}

		}

		/// <inheritdoc />
		public async Task<int> ContarRoles(string nombre, string estado)
		{
			try
			{
				string sql = @"
						SELECT COUNT(*)
						FROM MASCOTA.ROL
						WHERE (:Nombre IS NULL OR UPPER(NOMBRE) LIKE '%' || UPPER(:Nombre) || '%')
						  AND (:Estado IS NULL OR ESTADO = :Estado)
					";

				return await _conexion.ExecuteScalarAsync<int>(sql, new { Nombre = nombre, Estado = estado });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al intentar contar los roles");
				throw;
			}
		}
	}
}
