using AdopcionMascotas.Interfaces.Seguridad;
using Dapper;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Threading.Tasks;

namespace AdopcionMascotas.Repositorios.Seguridad
{
	/// <summary>
	/// Implementación Dapper para el rate limiting de recuperación de contraseña
	/// contra la tabla <c>MASCOTA.RATE_RECUPERACION</c>.
	/// </summary>
	public class RepositorioRateRecuperacion : IRepositorioRateRecuperacion
	{
		private readonly IDbConnection _conexion;
		private readonly ILogger<RepositorioRateRecuperacion> _logger;

		// Ventana por defecto (24h). Si luego lo sacas a CONFIGURACION, solo cambia aquí.
		private const double TIME_WINDOW_HOURS = 24;

		// Longitudes máximas de la tabla (defensa ante inputs largos)
		private const int MaxCorreo = 100;
		private const int MaxIp = 50;

		public RepositorioRateRecuperacion(IDbConnection conexion, ILogger<RepositorioRateRecuperacion> logger)
		{
			_conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		/// <inheritdoc/>
		public async Task<(int porCorreo, int porIp)> ContarIntentos24hAsync(string correo, string ip)
		{
			try
			{
				// Normalización y defensa ante nulos
				var correoN = (correo ?? string.Empty).Trim();
				var ipN = (ip ?? string.Empty).Trim();

				// No forzamos NOT NULL a nivel de repo, solo normalizamos.
				// Si alguno viene vacío, contamos 0 para ese componente.
				const string sql = @"
                    SELECT
                      (SELECT COUNT(1)
                         FROM MASCOTA.RATE_RECUPERACION
                        WHERE (:correoN IS NOT NULL AND :correoN <> '')
                          AND UPPER(CORREO) = UPPER(:correoN)
                          AND FECHA_SOLICITUD >= SYSDATE - (:windowHours/24)) AS PorCorreo,
                      (SELECT COUNT(1)
                         FROM MASCOTA.RATE_RECUPERACION
                        WHERE (:ipN IS NOT NULL AND :ipN <> '')
                          AND IP = :ipN
                          AND FECHA_SOLICITUD >= SYSDATE - (:windowHours/24)) AS PorIp
                    FROM DUAL";

				var res = await _conexion.QueryFirstAsync<(int PorCorreo, int PorIp)>(sql, new
				{
					correoN,
					ipN,
					windowHours = TIME_WINDOW_HOURS
				});

				return (res.PorCorreo, res.PorIp);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al contar intentos 24h. Correo={Correo}, IP={IP}", correo, ip);
				// Falla segura: si no podemos contar, devolvemos 0/0 para no bloquear.
				return (0, 0);
			}
		}

		/// <inheritdoc/>
		public async Task RegistrarIntentoAsync(string correo, string ip)
		{
			try
			{
				// Normalización + truncado defensivo
				var correoN = Trunc((correo ?? string.Empty).Trim(), MaxCorreo);
				var ipN = Trunc((ip ?? string.Empty).Trim(), MaxIp);

				const string ins = @"
                    INSERT INTO MASCOTA.RATE_RECUPERACION (CORREO, IP, FECHA_SOLICITUD)
                    VALUES (:correoN, :ipN, SYSDATE)";

				await _conexion.ExecuteAsync(ins, new { correoN, ipN });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al registrar intento de recuperación. Correo={Correo}, IP={IP}", correo, ip);
				// Propaga o decide fallar silencioso según tu política.
				throw;
			}
		}

		private static string Trunc(string value, int maxLen)
			=> value.Length <= maxLen ? value : value.Substring(0, maxLen);
	}
}
