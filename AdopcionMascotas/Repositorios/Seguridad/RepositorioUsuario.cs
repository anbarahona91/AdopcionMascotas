using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Enums;
using AdopcionMascotas.Models.Seguridad;
using AdopcionMascotas.Models.Seguridad.AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels.Seguridad;
using Dapper;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace AdopcionMascotas.Repositorios.Seguridad
{
	public class RepositorioUsuario : IRepositorioUsuario
	{
		private readonly IDbConnection _conexion;
		private readonly ILogger<RepositorioUsuario> _logger;

		public RepositorioUsuario(
			IDbConnection conexion,
			ILogger<RepositorioUsuario> logger)
		{
			this._conexion = conexion;
			this._logger = logger;
		}

		/// <inheritdoc/>
		public async Task<IEnumerable<Usuario>> Listar()
		{
			try
			{
				string sql = @"
								SELECT 
									ID,
									NOMBRE,
									USUARIO AS UsuarioSistema,
									CORREO,
									CLAVE,
									ESTADO,
									FECHA_CREACION AS FechaCreacion,
									CREADO_POR AS CreadoPor,
									INTENTOS_FALLIDOS AS IntentosFallidos,
									BLOQUEADO,
									FECHA_BLOQUEO AS FechaBloqueo,
									ULTIMA_ACTUALIZACION AS UltimaActualizacion,
									ACTUALIZADO_POR AS ActualizadoPor
								FROM MASCOTA.USUARIO
								ORDER BY NOMBRE";

				return await _conexion.QueryAsync<Usuario>(sql);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener la lista de usuarios");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<Usuario> ObtenerPorId(int id)
		{
			try
			{
				string sql = @"
								SELECT 
									ID,
									NOMBRE,
									USUARIO AS UsuarioSistema,
									CORREO,
									CLAVE,
									ESTADO,
									FECHA_CREACION AS FechaCreacion,
									INTENTOS_FALLIDOS AS IntentosFallidos,
									BLOQUEADO,
									FECHA_BLOQUEO AS FechaBloqueo,
									CREADO_POR AS CreadoPor,
									ULTIMA_ACTUALIZACION AS UltimaActualizacion,
									ACTUALIZADO_POR AS ActualizadoPor
								FROM MASCOTA.USUARIO
								WHERE ID = :Id";

				return await _conexion.QueryFirstOrDefaultAsync<Usuario>(sql, new { Id = id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener usuario por ID");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<Usuario> ObtenerPorUsuario(string usuarioSistema)
		{
			try
			{
				string sql = @"
							SELECT 
								ID,
								NOMBRE,
								USUARIO AS UsuarioSistema,
								CORREO,
								CLAVE,
								ESTADO,
								INTENTOS_FALLIDOS AS IntentosFallidos,
								BLOQUEADO,
								FECHA_BLOQUEO AS FechaBloqueo,
								FECHA_CREACION AS FechaCreacion,
								CREADO_POR AS CreadoPor,
								ULTIMA_ACTUALIZACION AS UltimaActualizacion,
								ACTUALIZADO_POR AS ActualizadoPor,
								ID_REFUGIO              AS IdRefugio
							FROM MASCOTA.USUARIO
							WHERE USUARIO = :Usuario";

				return await _conexion.QueryFirstOrDefaultAsync<Usuario>(sql, new { Usuario = usuarioSistema });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener usuario por su nombre de usuario");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<IEnumerable<Rol>> ObtenerRoles(int idUsuario)
		{
			try
			{
				string sql = @"
							SELECT 
								R.ID,
								R.NOMBRE,
								R.DESCRIPCION,
								R.ESTADO,
								R.FECHA_CREACION AS FechaCreacion,
								R.CREADO_POR AS CreadoPor
							FROM MASCOTA.ROL R
							INNER JOIN MASCOTA.USUARIO_ROL UR ON UR.ID_ROL = R.ID
							WHERE UR.ID_USUARIO = :IdUsuario";

				return await _conexion.QueryAsync<Rol>(sql, new { IdUsuario = idUsuario });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener los roles del usuario");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<IEnumerable<Permiso>> ObtenerPermisos(int idUsuario)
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
							INNER JOIN MASCOTA.USUARIO_PERMISO UP ON UP.ID_PERMISO = P.ID
							WHERE UP.ID_USUARIO = :IdUsuario";

				return await _conexion.QueryAsync<Permiso>(sql, new { IdUsuario = idUsuario });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener los permisos del usuario");
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<IEnumerable<string>> ObtenerPermisosPorUsuario(string usuarioSistema)
		{
			try
			{
				string sql = @"
						SELECT DISTINCT P.NOMBRE
						FROM MASCOTA.USUARIO U
						LEFT JOIN MASCOTA.USUARIO_ROL UR ON UR.ID_USUARIO = U.ID
						LEFT JOIN MASCOTA.ROL_PERMISO RP ON RP.ID_ROL = UR.ID_ROL
						LEFT JOIN MASCOTA.PERMISO P ON P.ID = RP.ID_PERMISO
						WHERE U.USUARIO = :UsuarioSistema

						UNION

						SELECT DISTINCT P.NOMBRE
						FROM MASCOTA.USUARIO U
						LEFT JOIN MASCOTA.USUARIO_PERMISO UP ON UP.ID_USUARIO = U.ID
						LEFT JOIN MASCOTA.PERMISO P ON P.ID = UP.ID_PERMISO
						WHERE U.USUARIO = :UsuarioSistema
					";

				var permisos = await _conexion.QueryAsync<string>(sql, new { UsuarioSistema = usuarioSistema });
				return permisos.Distinct(StringComparer.OrdinalIgnoreCase);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener los permisos del nombre de usuario");
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<IEnumerable<PermisoAsignadoUsuarioViewModel>> ObtenerPermisosDisponiblesPorUsuario(int idUsuario)
		{
			try
			{
				string sql = @"
							SELECT 
								P.ID,
								P.NOMBRE,
								P.DESCRIPCION,
								CASE 
									WHEN UP.ID_PERMISO IS NOT NULL THEN 1 
									ELSE 0 
								END AS Asignado
							FROM MASCOTA.PERMISO P
							LEFT JOIN MASCOTA.USUARIO_PERMISO UP
								ON UP.ID_PERMISO = P.ID AND UP.ID_USUARIO = :IdUsuario
							ORDER BY P.NOMBRE";

				return await _conexion.QueryAsync<PermisoAsignadoUsuarioViewModel>(sql, new { IdUsuario = idUsuario });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener los permisos disponibles por usuario");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<int> Crear(Usuario usuario)
		{
			try
			{
				string sql = @"
						  INSERT INTO MASCOTA.USUARIO (
							NOMBRE, USUARIO, CORREO, CLAVE, ESTADO,
							TERMINOS_ACEPTADOS, FECHA_ACEPTACION, VERSION_TERMINOS,
							FECHA_CREACION, CREADO_POR
						  ) VALUES (
							:Nombre, :UsuarioSistema, :Correo, :Clave, :Estado,
							:TerminosAceptados, :FechaAceptacion, :VersionTerminos,
							SYSDATE, :CreadoPor
						  )
						  RETURNING ID INTO :Id";

				var parametros = new DynamicParameters(usuario);
				parametros.Add(":Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

				await _conexion.ExecuteAsync(sql, parametros);
				return parametros.Get<int>("Id");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al crear un nuevo usuario");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task Actualizar(Usuario usuario)
		{
			try
			{
				string sql = @"
					UPDATE MASCOTA.USUARIO SET
						NOMBRE = :Nombre,
						CORREO = :Correo,
						ESTADO = :Estado,
						ULTIMA_ACTUALIZACION = SYSDATE,
						ACTUALIZADO_POR = :ActualizadoPor
						{0}
					WHERE ID = :Id";

				string camposDesbloqueo = "";

				// Solo si el estado no es Bloqueado (2), limpiamos datos de bloqueo
				if (usuario.Estado != EstadoUsuario.Bloqueado)
				{
					camposDesbloqueo = @",
						BLOQUEADO = 0,
						INTENTOS_FALLIDOS = 0,
						FECHA_BLOQUEO = NULL";
				}

				sql = string.Format(sql, camposDesbloqueo);

				await _conexion.ExecuteAsync(sql, usuario);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al actualizar usuario ID {Id}", usuario.Id);
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task Desactivar(int id)
		{
			try
			{
				string sql = @"
					UPDATE MASCOTA.USUARIO
					SET ESTADO = :Estado,
						ULTIMA_ACTUALIZACION = SYSDATE,
						ACTUALIZADO_POR = :ActualizadoPor
					WHERE ID = :Id";

				await _conexion.ExecuteAsync(sql, new
				{
					Id = id,
					Estado = (int)EstadoUsuario.Inactivo
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al desactivar usuario ID {Id}", id);
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task AsignarRoles(int idUsuario, List<int> idsRoles)
		{
			try
			{
				if (_conexion.State != ConnectionState.Open)
					_conexion.Open();

				using var transaccion = _conexion.BeginTransaction();

				// Eliminar roles anteriores
				string eliminarSql = "DELETE FROM MASCOTA.USUARIO_ROL WHERE ID_USUARIO = :IdUsuario";
				await _conexion.ExecuteAsync(eliminarSql, new { IdUsuario = idUsuario }, transaccion);

				// Insertar nuevos roles
				string insertarSql = @"
									INSERT INTO MASCOTA.USUARIO_ROL (ID_USUARIO, ID_ROL, FECHA_ASIGNACION)
									VALUES (:IdUsuario, :IdRol, SYSDATE)";

				foreach (var idRol in idsRoles.Distinct())
				{
					var parametros = new { IdUsuario = idUsuario, IdRol = idRol };
					await _conexion.ExecuteAsync(insertarSql, parametros, transaccion);
				}

				transaccion.Commit();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al asignar roles al usuario ID {Id}", idUsuario);
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task AsignarPermisos(int idUsuario, List<int> idsPermisos)
		{
			try
			{
				if (_conexion.State != ConnectionState.Open)
					_conexion.Open();

				using var transaccion = _conexion.BeginTransaction();

				// Siempre borrar los anteriores, aunque no se seleccionen nuevos
				string eliminarSql = "DELETE FROM MASCOTA.USUARIO_PERMISO WHERE ID_USUARIO = :IdUsuario";
				await _conexion.ExecuteAsync(eliminarSql, new { IdUsuario = idUsuario }, transaccion);
				_logger.LogInformation("Permisos anteriores eliminados para usuario {IdUsuario}.", idUsuario);

				// Insertar solo si hay nuevos
				if (idsPermisos != null && idsPermisos.Any())
				{
					_logger.LogInformation("Insertando {Cantidad} nuevos permisos para usuario ID {IdUsuario}.", idsPermisos.Count, idUsuario);

					string insertarSql = @"
									INSERT INTO MASCOTA.USUARIO_PERMISO (ID_USUARIO, ID_PERMISO, FECHA_ASIGNACION)
									VALUES (:IdUsuario, :IdPermiso, SYSDATE)";

					foreach (var idPermiso in idsPermisos.Distinct())
					{
						var parametros = new { IdUsuario = idUsuario, IdPermiso = idPermiso };
						await _conexion.ExecuteAsync(insertarSql, parametros, transaccion);
					}
				}

				transaccion.Commit();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al asignar permisos directos al usuario ID {Id}", idUsuario);
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<bool> ExisteCorreo(string correo)
		{
			try
			{
				string sql = @"
								SELECT COUNT(1)
								FROM MASCOTA.USUARIO
								WHERE UPPER(CORREO) = :Correo";

				var count = await _conexion.ExecuteScalarAsync<int>(sql, new { Correo = correo.ToUpper() });
				return count > 0;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al verificar existencia de correo");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<bool> ExisteUsuario(string usuarioSistema)
		{
			try
			{
				string sql = @"SELECT COUNT(1) FROM MASCOTA.USUARIO WHERE USUARIO = :Usuario";
				var count = await _conexion.ExecuteScalarAsync<int>(sql, new { Usuario = usuarioSistema.ToLower() });
				return count > 0;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al verificar existencia de nombre de usuario");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<IEnumerable<UsuarioListadoViewModel>> BuscarUsuarios(string nombre, EstadoUsuario? estado, int pagina, int tamanioPagina)
		{
			try
			{
				string sql = @"
							SELECT *
							FROM (
								SELECT 
									U.ID AS Id,
									U.NOMBRE,
									U.USUARIO AS UsuarioSistema,
									U.CORREO,
									U.ESTADO,
									U.INTENTOS_FALLIDOS AS IntentosFallidos,
									U.BLOQUEADO,
									U.FECHA_BLOQUEO AS FechaBloqueo,
									ROW_NUMBER() OVER (ORDER BY U.NOMBRE) AS Rn
								FROM MASCOTA.USUARIO U
								WHERE (:Nombre IS NULL OR UPPER(U.NOMBRE) LIKE '%' || UPPER(:Nombre) || '%')
								  AND (:Estado IS NULL OR U.ESTADO = :Estado)
							)
							WHERE Rn BETWEEN (:Offset + 1) AND (:Offset + :Tamanio)";

				var parametros = new
				{
					Nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim(),
					Estado = estado.HasValue ? (int?)estado : null,
					Offset = (pagina - 1) * tamanioPagina,
					Tamanio = tamanioPagina
				};

				return await _conexion.QueryAsync<UsuarioListadoViewModel>(sql, parametros);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al buscar usuarios");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<int> ContarUsuarios(string? nombre,EstadoUsuario? estado)
		{
			try
			{
				string sql = @"
							SELECT COUNT(1)
							FROM MASCOTA.USUARIO U
							WHERE (:Nombre IS NULL OR UPPER(U.NOMBRE) LIKE '%' || UPPER(:Nombre) || '%')
							  AND (:Estado IS NULL OR U.ESTADO = :Estado)";

				var parametros = new
				{
					Nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim(),
					Estado = estado.HasValue ? (int?)estado : null
				};

				return await _conexion.ExecuteScalarAsync<int>(sql, parametros);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al contar usuarios");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<int> ContarUsuarios()
		{
			const string sql = @"SELECT COUNT(1) FROM MASCOTA.USUARIO WHERE ESTADO = 1";
			return await _conexion.ExecuteScalarAsync<int>(sql);
		}

		/// <inheritdoc />
		public async Task RegistrarIntentoFallido(int idUsuario)
		{
			try
			{
				string sql = "UPDATE MASCOTA.USUARIO SET INTENTOS_FALLIDOS = INTENTOS_FALLIDOS + 1 WHERE ID = :Id";
				await _conexion.ExecuteAsync(sql, new { Id = idUsuario });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al registrar intento fallido de inicio de sesión");
				throw;
			}

		}

		/// <inheritdoc />
		public async Task ReiniciarIntentos(int idUsuario)
		{
			try
			{
				string sql = "UPDATE MASCOTA.USUARIO SET INTENTOS_FALLIDOS = 0 WHERE ID = :Id";
				await _conexion.ExecuteAsync(sql, new { Id = idUsuario });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al intentar reiniciar los intentos fallidos");
				throw;
			}

		}

		/// <inheritdoc />
		public async Task Bloquear(int idUsuario)
		{
			try
			{
				string sql = @"
							UPDATE MASCOTA.USUARIO 
							SET BLOQUEADO = 1, 
								ESTADO = :Estado, 
								FECHA_BLOQUEO = SYSDATE 
							WHERE ID = :Id";

				var parametros = new
				{
					Id = idUsuario,
					Estado = (int)EstadoUsuario.Bloqueado
				};

				await _conexion.ExecuteAsync(sql, parametros);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al intentar bloquear al usuario ID {Id}", idUsuario);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<bool> EstaBloqueado(int idUsuario)
		{
			try
			{
				const string sql = @"SELECT BLOQUEADO FROM MASCOTA.USUARIO WHERE ID = :Id";

				int valor = await _conexion.ExecuteScalarAsync<int>(sql, new { Id = idUsuario });

				return valor == 1;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al verificar si el usuario está bloqueado");
				throw;
			}
		}

		/// <inheritdoc />
		public async Task ActualizarClave(int idUsuario, string nuevaClave)
		{
			try
			{
				// Hashear la nueva clave con BCrypt
				string claveHasheada = BCrypt.Net.BCrypt.HashPassword(nuevaClave);

				string sql = @"UPDATE MASCOTA.USUARIO
								SET CLAVE = :Clave 
								WHERE ID = :IdUsuario";

				await _conexion.ExecuteAsync(sql, new
				{
					Clave = claveHasheada,
					IdUsuario = idUsuario
				});

				_logger.LogInformation("Contraseña actualizada correctamente para el usuario ID {IdUsuario}.", idUsuario);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al actualizar la contraseña del usuario ID {IdUsuario}.", idUsuario);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<IEnumerable<Usuario>> ObtenerUsuariosPorRol(string nombreRol)
		{
			try
			{
				const string sql = @"
									SELECT 
										U.ID,
										U.NOMBRE,
										U.USUARIO AS UsuarioSistema,
										U.CORREO,
										U.ESTADO
									FROM MASCOTA.USUARIO U
									INNER JOIN MASCOTA.USUARIO_ROL UR ON UR.ID_USUARIO = U.ID
									INNER JOIN MASCOTA.ROL R ON R.ID = UR.ID_ROL
									WHERE R.NOMBRE = :NombreRol
									  AND R.ESTADO = 1
									  AND U.ESTADO = 1
									ORDER BY U.NOMBRE";

				return await _conexion.QueryAsync<Usuario>(sql, new { NombreRol = nombreRol });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener usuarios con el rol {NombreRol}", nombreRol);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<string> ObtenerNombrePorId(int idUsuario)
		{
			const string sql = @"
						SELECT NOMBRE 
						FROM MASCOTA.USUARIO 
						WHERE ID = :Id AND ESTADO = 1";

			var nombre = await _conexion.QueryFirstOrDefaultAsync<string>(sql, new { Id = idUsuario });
			return nombre ?? string.Empty;
		}
	}
}

