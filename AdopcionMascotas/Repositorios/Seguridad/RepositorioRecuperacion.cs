using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad;
using Dapper;
using System.Data;

namespace AdopcionMascotas.Repositorios.Seguridad
{
	/// <summary>
	/// Implementación de <see cref="IRepositorioRecuperacion"/> que gestiona las solicitudes de recuperación de contraseña.
	/// </summary>
	public class RepositorioRecuperacion : IRepositorioRecuperacion
	{
		private readonly IDbConnection _conexion;
		private readonly ILogger<RepositorioRecuperacion> _logger;

		/// <summary>
		/// Constructor con inyección de conexión a base de datos y logger.
		/// </summary>
		/// <param name="conexion">Conexión a Oracle.</param>
		/// <param name="logger">Logger para registrar eventos y errores.</param>
		public RepositorioRecuperacion(
			IDbConnection conexion,
			ILogger<RepositorioRecuperacion> logger)
		{
			_conexion = conexion;
			_logger = logger;
		}

		/// <inheritdoc/>
		public async Task Crear(SolicitudRecuperacion solicitud)
		{
			try
			{
				const string sql = @"
					INSERT INTO MASCOTA.SOLICITUD_RECUPERACION (
						USUARIO_SOLICITANTE,
						CORREO_CONTACTO,
						MENSAJE_ADICIONAL,
						ESTADO,
						FECHA_SOLICITUD
					) VALUES (
						:UsuarioSolicitante,
						:CorreoContacto,
						:MensajeAdicional,
						'Pendiente',
						SYSDATE
					)";

				await _conexion.ExecuteAsync(sql, solicitud);

				await _conexion.ExecuteAsync(
				  "INSERT INTO MASCOTA.RATE_RECUPERACION (CORREO, IP) VALUES (:c,:ip)",
				  new { c = solicitud.CorreoContacto, ip = solicitud.IpSolicitante });

			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al guardar solicitud de recuperación.");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<List<SolicitudRecuperacion>> Obtener()
		{
			try
			{
				const string sql = @"
					SELECT 
						ID,
						USUARIO_SOLICITANTE AS UsuarioSolicitante,
						CORREO_CONTACTO AS CorreoContacto,
						MENSAJE_ADICIONAL AS MensajeAdicional,
						ESTADO,
						FECHA_SOLICITUD AS FechaSolicitud,
						ATENDIDO_POR AS AtendidoPor,
						FECHA_ATENCION AS FechaAtencion,
						IP_SOLICITANTE AS IpSolicitante
					FROM MASCOTA.SOLICITUD_RECUPERACION
					ORDER BY FECHA_SOLICITUD DESC";

				var resultado = await _conexion.QueryAsync<SolicitudRecuperacion>(sql);
				return resultado.ToList();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener solicitudes de recuperación.");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<SolicitudRecuperacion?> ObtenerPorId(int id)
		{
			try
			{
				const string sql = @"
					SELECT 
						ID,
						USUARIO_SOLICITANTE AS UsuarioSolicitante,
						CORREO_CONTACTO AS CorreoContacto,
						MENSAJE_ADICIONAL AS MensajeAdicional,
						ESTADO,
						FECHA_SOLICITUD AS FechaSolicitud,
						ATENDIDO_POR AS AtendidoPor,
						FECHA_ATENCION AS FechaAtencion,
						IP_SOLICITANTE AS IpSolicitante
					FROM MASCOTA.SOLICITUD_RECUPERACION
					WHERE ID = :Id";

				return await _conexion.QueryFirstOrDefaultAsync<SolicitudRecuperacion>(sql, new { Id = id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener solicitud de recuperación por ID.");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task ActualizarEstado(int id, string nuevoEstado, string atendidoPor, string? respuesta = null)
		{
			try
			{
				const string sql = @"
					UPDATE MASCOTA.SOLICITUD_RECUPERACION
					SET 
						ESTADO = :Estado,
						ATENDIDO_POR = :AtendidoPor,
						FECHA_ATENCION = SYSDATE,
						MENSAJE_ADICIONAL = NVL(:Respuesta, MENSAJE_ADICIONAL)
					WHERE ID = :Id";

				await _conexion.ExecuteAsync(sql, new
				{
					Id = id,
					Estado = nuevoEstado,
					Respuesta = respuesta,
					AtendidoPor = atendidoPor
				});
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al actualizar estado de solicitud de recuperación.");
				throw;
			}
		}
	}
}
