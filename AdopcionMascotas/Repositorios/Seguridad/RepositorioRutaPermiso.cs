using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad;
using AdopcionMascotas.Models.ViewModels.Seguridad;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace AdopcionMascotas.Repositorios.Seguridad
{
	/// <summary>
	/// Implementación concreta del repositorioRutaPermiso <see cref="IRepositorioRutaPermiso"/> que gestiona las rutas protegidas del sistema.
	/// </summary>
	/// <remarks>
	/// Esta clase permite registrar, actualizar, buscar y eliminar rutas asociadas a permisos específicos.  
	/// Es utilizada por el filtro de autorización <see cref="Nuevo_.Filtros.FiltroPermisoRutaAttribute"/> para validar  
	/// dinámicamente si un usuario tiene acceso a una acción dentro de un controlador.
	/// </remarks>
	/// <example>
	/// Ejemplo de uso:
	/// <code>
	/// var permiso = await repositorioRutaPermiso.ObtenerPermisoPara("Vehiculo", "Editar");
	/// if (!await autorizacionService.TienePermiso(permiso)) { ... }
	/// </code>
	/// </example>
	public class RepositorioRutaPermiso : IRepositorioRutaPermiso
	{
		private readonly IDbConnection _conexion;
		private readonly ILogger<RepositorioUsuario> _logger;

		public RepositorioRutaPermiso(
			IDbConnection conexion,
			ILogger<RepositorioUsuario> logger)
		{
			this._conexion = conexion;
			this._logger = logger;
		}

		///<inheritdoc/>
		public async Task<string> ObtenerPermisoPara(string controlador, string accion)
		{
			try
			{
				var sql = @"
						SELECT PERMISO_REQUERIDO AS PermisoRequerido
						FROM MASCOTA.RUTA_PERMISO
						WHERE UPPER(CONTROLADOR) = :Controlador
						  AND UPPER(ACCION) = :Accion";

				return await _conexion.QueryFirstOrDefaultAsync<string>(sql, new
				{
					Controlador = controlador.ToUpper(),
					Accion = accion.ToUpper()
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener los permisos");
				throw;
			}

		}

		///<inheritdoc/>
		public async Task<IEnumerable<RutaPermisoViewModel>> Buscar(string controlador, string accion, string permiso)
		{
			try
			{
				var sql = @"
						SELECT ID, CONTROLADOR, ACCION, PERMISO_REQUERIDO AS PermisoRequerido,
							   FECHA_REGISTRO AS FechaRegistro, CREADO_POR AS CreadoPor
						FROM MASCOTA.RUTA_PERMISO
						WHERE (:Controlador IS NULL OR UPPER(CONTROLADOR) LIKE '%' || UPPER(:Controlador) || '%')
						  AND (:Accion IS NULL OR UPPER(ACCION) LIKE '%' || UPPER(:Accion) || '%')
						  AND (:Permiso IS NULL OR UPPER(PERMISO_REQUERIDO) LIKE '%' || UPPER(:Permiso) || '%')
						ORDER BY CONTROLADOR, ACCION";

				return await _conexion.QueryAsync<RutaPermisoViewModel>(sql, new
				{
					Controlador = controlador,
					Accion = accion,
					Permiso = permiso
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al intentar buscar las rutas especificadas");
				throw;
			}

		}

		///<inheritdoc/>
		public async Task<int> Crear(RutaPermiso ruta)
		{
			try
			{
				var sql = @"
						INSERT INTO MASCOTA.RUTA_PERMISO (CONTROLADOR, ACCION, PERMISO_REQUERIDO, CREADO_POR)
						VALUES (:Controlador, :Accion, :PermisoRequerido, :CreadoPor)
						RETURNING ID INTO :Id";

				var parametros = new DynamicParameters();
				parametros.Add(":Controlador", ruta.Controlador);
				parametros.Add(":Accion", ruta.Accion);
				parametros.Add(":PermisoRequerido", ruta.PermisoRequerido);
				parametros.Add(":CreadoPor", ruta.CreadoPor);
				parametros.Add(":Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

				await _conexion.ExecuteAsync(sql, parametros);
				return parametros.Get<int>("Id");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al intentar crear la ruta");
				throw;
			}

		}

		///<inheritdoc/>
		public async Task<bool> Actualizar(RutaPermisoViewModel modelo)
		{
			try
			{
				var sql = @"
						UPDATE MASCOTA.RUTA_PERMISO
						SET CONTROLADOR = :Controlador,
							ACCION = :Accion,
							PERMISO_REQUERIDO = :PermisoRequerido
						WHERE ID = :Id";

				var filas = await _conexion.ExecuteAsync(sql, new
				{
					modelo.Controlador,
					modelo.Accion,
					modelo.PermisoRequerido,
					modelo.Id
				});

				return filas > 0;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al intentar actualizar la ruta especificada");
				throw;
			}

		}

		///<inheritdoc/>
		public async Task<bool> Eliminar(int id)
		{
			try
			{
				var sql = "DELETE FROM MASCOTA.RUTA_PERMISO WHERE ID = :Id";
				var filas = await _conexion.ExecuteAsync(sql, new { Id = id });
				return filas > 0;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al intentar eliminar la ruta solicitada");
				throw;
			}

		}

		///<inheritdoc/>
		public async Task<RutaPermisoViewModel> ObtenerPorId(int id)
		{
			try
			{
				var sql = @"
						SELECT ID, CONTROLADOR, ACCION, PERMISO_REQUERIDO AS PermisoRequerido,
							   FECHA_REGISTRO AS FechaRegistro, CREADO_POR AS CreadoPor
						FROM MASCOTA.RUTA_PERMISO
						WHERE ID = :Id";

				return await _conexion.QueryFirstOrDefaultAsync<RutaPermisoViewModel>(sql, new { Id = id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener las ruta solicitada");
				throw;
			}

		}

		///<inheritdoc/>
		public async Task<List<RutaPermiso>> Listar()
		{
			try
			{
				string sql = @"SELECT ID, CONTROLADOR, ACCION, PERMISO_REQUERIDO AS PermisoRequerido, FECHA_REGISTRO AS FechaRegistro, CREADO_POR AS CreadoPor
				   FROM MASCOTA.RUTA_PERMISO";

				var resultado = await _conexion.QueryAsync<RutaPermiso>(sql);
				return resultado.ToList();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener la lista de rutas");
				throw;
			}

		}

		///<inheritdoc/>
		public async Task ActualizarPermiso(int idRuta, string permiso)
		{
			try
			{
				string sql = @"
						UPDATE MASCOTA.RUTA_PERMISO 
						SET PERMISO_REQUERIDO = :Permiso 
						WHERE ID = :Id";

				await _conexion.ExecuteAsync(sql, new
				{
					Id = idRuta,
					Permiso = permiso
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al actualizar permiso");
				throw;
			}
		}
	}
}
