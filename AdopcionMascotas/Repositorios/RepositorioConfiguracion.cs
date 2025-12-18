using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Models;
using Dapper;
using System.Data;

namespace AdopcionMascotas.Repositorios
{
	/// <summary>
	/// Repositorio encargado de la gestión de la configuración general del sistema.
	/// </summary>
	public class RepositorioConfiguracion : IRepositorioConfiguracion
	{
		private readonly IDbConnection _conexion;
		private readonly ILogger<RepositorioConfiguracion> _logger;

		public RepositorioConfiguracion(IDbConnection conexion, ILogger<RepositorioConfiguracion> logger)
		{
			_conexion = conexion;
			_logger = logger;
		}

		/// <inheritdoc/>
		public async Task<Configuracion?> ObtenerConfiguracion()
		{
			try
			{
				const string consulta = @"
					SELECT 
						ID, 
						LOGO_NAVBAR AS LogoNavbar,
						FAVICON_RUTA AS FaviconRuta,
						CORREO_SOPORTE AS CorreoSoporte,
						TELEFONO_SOPORTE AS TelefonoSoporte,
						EXTENSION_SOPORTE AS ExtensionSoporte,
						CORREO_SISTEMA AS CorreoSistema,
						CLAVE_APP_CORREO AS ClaveAppCorreo,
						SMTP_SERVIDOR AS SmtpServidor,
						SMTP_PUERTO AS SmtpPuerto,
						SMTP_SSL AS SmtpSsl,
						NOMBRE_SISTEMA     AS NombreSistema,
						FONDO_LOGIN_RUTA   AS FondoLoginRuta
					FROM MASCOTA.CONFIGURACION 
					WHERE ID = 1";

				return await _conexion.QueryFirstOrDefaultAsync<Configuracion>(consulta);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener la configuración del sistema.");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<int> GuardarConfiguracion(Configuracion configuracion)
		{
			try
			{
				const string consulta = @"
					UPDATE MASCOTA.CONFIGURACION 
					SET 
						LOGO_NAVBAR = :LogoNavbar,
						FAVICON_RUTA = :FaviconRuta,
						CORREO_SOPORTE = :CorreoSoporte,
						TELEFONO_SOPORTE = :TelefonoSoporte,
						EXTENSION_SOPORTE = :ExtensionSoporte,
						CORREO_SISTEMA = :CorreoSistema,
						CLAVE_APP_CORREO = :ClaveAppCorreo,
						SMTP_SERVIDOR = :SmtpServidor,
						SMTP_PUERTO = :SmtpPuerto,
						SMTP_SSL = :SmtpSsl,
					    NOMBRE_SISTEMA    = :NombreSistema,
					    FONDO_LOGIN_RUTA  = :FondoLoginRuta
					WHERE ID = :Id";

				var parametros = new
				{
					Id = configuracion.Id,
					configuracion.LogoNavbar,
					configuracion.FaviconRuta,
					configuracion.CorreoSoporte,
					configuracion.TelefonoSoporte,
					configuracion.ExtensionSoporte,
					configuracion.CorreoSistema,
					configuracion.ClaveAppCorreo,
					configuracion.SmtpServidor,
					configuracion.SmtpPuerto,
					SmtpSsl = configuracion.SmtpSsl ? 1 : 0,
					configuracion.NombreSistema,
					configuracion.FondoLoginRuta
				};

				_logger.LogInformation("Parámetros para actualización: {@Parametros}", parametros);

				var filasAfectadas = await _conexion.ExecuteAsync(consulta, parametros);
				return filasAfectadas;

			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al guardar la configuración del sistema.");
				throw;
			}
		}
	}
}
