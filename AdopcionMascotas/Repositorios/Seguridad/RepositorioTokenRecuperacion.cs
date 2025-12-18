using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace AdopcionMascotas.Repositorios.Seguridad
{
	/// <summary>
	/// Repositorio encargado de la gestión de tokens de recuperación de contraseña.
	/// </summary>
	public class RepositorioTokenRecuperacion : IRepositorioTokenRecuperacion
	{
		private readonly IDbConnection _conexion;
		private readonly ILogger<RepositorioTokenRecuperacion> _logger;

		/// <summary>
		/// Constructor con inyección de conexión a base de datos y logger.
		/// </summary>
		/// <param name="conexion">Conexión a la base de datos.</param>
		/// <param name="logger">Logger para registrar errores o eventos.</param>
		public RepositorioTokenRecuperacion(
			IDbConnection conexion,
			ILogger<RepositorioTokenRecuperacion> logger)
		{
			_conexion = conexion;
			_logger = logger;
		}

		/// <inheritdoc/>
		public async Task Crear(TokenRecuperacion token)
		{
			try
			{
				const string sql = @"
					INSERT INTO MASCOTA.TOKEN_RECUPERACION (
						ID_SOLICITUD,
						TOKEN,
						EXPIRA,
						USADO
					) VALUES (
						:IdSolicitud,
						:Token,
						:Expira,
						'N'
					)";

				await _conexion.ExecuteAsync(sql, token);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al crear token de recuperación.");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<TokenRecuperacion?> ObtenerPorToken(string token)
		{
			try
			{
				const string sql = @"
				  SELECT ID, ID_SOLICITUD AS IdSolicitud, TOKEN, EXPIRA, USADO
					FROM MASCOTA.TOKEN_RECUPERACION
				   WHERE TOKEN = :Token
					 AND USADO = 'N'
					 AND EXPIRA >= SYSDATE";

				return await _conexion.QueryFirstOrDefaultAsync<TokenRecuperacion>(sql, new { Token = token });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener token de recuperación.");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task MarcarComoUsado(string token)
		{
			try
			{
				const string sql = @"
				  UPDATE MASCOTA.TOKEN_RECUPERACION
					 SET USADO = 'S'
				   WHERE TOKEN = :Token
					 AND USADO = 'N'";

				var filas = await _conexion.ExecuteAsync(sql, new { Token = token });
				if (filas == 0) _logger.LogWarning("Token ya usado o inexistente.");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al marcar token como usado.");
				throw;
			}
		}
	}
}
