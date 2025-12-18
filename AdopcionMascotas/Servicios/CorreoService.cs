using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Servicios.Seguridad;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace AdopcionMascotas.Servicios
{
	/// <summary>
	/// Define operaciones para enviar correos electrónicos desde el sistema.
	/// </summary>
	public interface ICorreoService
	{
		Task EnviarCorreoAsync(string para, string asunto, string cuerpoHtml, string replyTo = null, Attachment adjunto = null);
		Task<(bool exito, string mensaje)> ProbarConexionAsync();
	}

	/// <summary>
	/// Servicio de envío de correos con branding dinámico (Nombre del sistema).
	/// </summary>
	public class ServicioCorreo : ICorreoService
	{
		private readonly IRepositorioConfiguracion _repositorioConfiguracion;
		private readonly CifradoService _cifradoService;

		public ServicioCorreo(
			IRepositorioConfiguracion repositorioConfiguracion,
			CifradoService cifradoService)
		{
			_repositorioConfiguracion = repositorioConfiguracion;
			_cifradoService = cifradoService;
		}

		/// <inheritdoc/>
		public async Task EnviarCorreoAsync(string para, string asunto, string cuerpoHtml, string replyTo = null, Attachment adjunto = null)
		{
			var config = await _repositorioConfiguracion.ObtenerConfiguracion();
			if (config == null)
				throw new InvalidOperationException("No hay configuración del sistema para envío de correo.");

			var nombreSistema = string.IsNullOrWhiteSpace(config.NombreSistema)
				? "Amigos de Cuatro Patas"
				: config.NombreSistema.Trim();

			var claveDescifrada = _cifradoService.Descifrar(config.ClaveAppCorreo);

			try
			{
				// 1) Asunto con prefijo [Nombre sistema]
				var asuntoConMarca = $"[{nombreSistema}] {asunto}";

				// 2) Cuerpo HTML: se envuelve si no es un documento HTML completo
				var cuerpoFinalHtml = EsDocumentoHtml(cuerpoHtml)
					? cuerpoHtml
					: EnvolverCuerpoHtml(nombreSistema, titulo: asunto, contenidoHtml: cuerpoHtml, notaPie: $"{nombreSistema} · Mensaje automático, no responder.");

				// 3) Remitente con Nombre del sistema
				var mensaje = new MailMessage
				{
					From = new MailAddress(config.CorreoSistema, nombreSistema, Encoding.UTF8),
					Subject = asuntoConMarca,
					Body = cuerpoFinalHtml,
					IsBodyHtml = true,
					BodyEncoding = Encoding.UTF8,
					SubjectEncoding = Encoding.UTF8
				};

				mensaje.To.Add(para);

				if (!string.IsNullOrWhiteSpace(replyTo))
					mensaje.ReplyToList.Add(new MailAddress(replyTo));

				if (adjunto != null)
					mensaje.Attachments.Add(adjunto);

				using var smtp = new SmtpClient(config.SmtpServidor)
				{
					Port = config.SmtpPuerto,
					Credentials = new NetworkCredential(config.CorreoSistema, claveDescifrada),
					EnableSsl = config.SmtpSsl
				};

				await smtp.SendMailAsync(mensaje);
				Console.WriteLine($"Correo enviado a {para} | Asunto: {asuntoConMarca}");
			}
			catch (SmtpException ex)
			{
				Console.WriteLine($"Error SMTP al enviar correo a {para}: {ex.Message}");
				throw;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error general al enviar correo a {para}: {ex.Message}");
				throw;
			}
		}

		/// <inheritdoc/>
		public async Task<(bool exito, string mensaje)> ProbarConexionAsync()
		{
			try
			{
				var config = await _repositorioConfiguracion.ObtenerConfiguracion();
				if (config == null)
					return (false, "No hay configuración del sistema.");

				var nombreSistema = string.IsNullOrWhiteSpace(config.NombreSistema)
					? "Amigos de Cuatro Patas"
					: config.NombreSistema.Trim();

				var clave = _cifradoService.Descifrar(config.ClaveAppCorreo);

				using var smtp = new SmtpClient(config.SmtpServidor)
				{
					Port = config.SmtpPuerto,
					Credentials = new NetworkCredential(config.CorreoSistema, clave),
					EnableSsl = config.SmtpSsl,
					Timeout = 7000
				};

				var asunto = $"[{nombreSistema}] Prueba de Conexión SMTP";
				var cuerpo = EnvolverCuerpoHtml(
					nombreSistema,
					"Prueba de Conexión SMTP",
					"<p>Este es un mensaje de prueba para verificar la conectividad y credenciales SMTP.</p>"
				);

				var dummy = new MailMessage
				{
					From = new MailAddress(config.CorreoSistema, nombreSistema, Encoding.UTF8),
					Subject = asunto,
					Body = cuerpo,
					IsBodyHtml = true,
					BodyEncoding = Encoding.UTF8,
					SubjectEncoding = Encoding.UTF8
				};
				dummy.To.Add(config.CorreoSistema);

				await smtp.SendMailAsync(dummy);
				return (true, "Conexión SMTP exitosa. Configuración válida.");
			}
			catch (SmtpException ex)
			{
				return (false, $"Error SMTP: {ex.Message}");
			}
			catch (Exception ex)
			{
				return (false, $"Error general: {ex.Message}");
			}
		}

		// -------------------------
		// Helpers de plantilla HTML
		// -------------------------

		private static bool EsDocumentoHtml(string contenido)
		{
			if (string.IsNullOrWhiteSpace(contenido)) return false;
			return contenido.IndexOf("<html", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		private static string EnvolverCuerpoHtml(string nombreSistema, string titulo, string contenidoHtml, string? notaPie = null)
		{
			var pie = string.IsNullOrWhiteSpace(notaPie) ? $"{nombreSistema} · Mensaje automático, no responder." : notaPie;

			return $@"
				<!DOCTYPE html>
				<html lang=""es"">
				<head>
				<meta charset=""UTF-8"">
				<meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
				</head>
				<body style=""font-family:Segoe UI,Arial,sans-serif;background:#f5f7fb;padding:24px;margin:0;"">
				  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
					<tr>
					  <td align=""center"">
						<table role=""presentation"" width=""640"" cellspacing=""0"" cellpadding=""0"" style=""max-width:640px;background:#ffffff;border:1px solid #e6e8ef;border-radius:12px;overflow:hidden;"">
						  <tr>
							<td style=""background:#2d6cdf;color:#fff;padding:16px 20px;"">
							  <h2 style=""margin:0;font-size:18px;line-height:1.3;"">{Esc(nombreSistema)}</h2>
							  <div style=""opacity:.9;font-size:13px;"">{Esc(titulo)}</div>
							</td>
						  </tr>
						  <tr>
							<td style=""padding:20px;color:#222;"">
							  {contenidoHtml}
							</td>
						  </tr>
						  <tr>
							<td style=""background:#fafbff;border-top:1px solid #e6e8ef;color:#5b6170;padding:14px 20px;font-size:12px;"">
							  {Esc(pie)}
							</td>
						  </tr>
						</table>
					  </td>
					</tr>
				  </table>
				</body>
				</html>";
		}

		private static string Esc(string? s) =>
			string.IsNullOrEmpty(s) ? string.Empty : System.Net.WebUtility.HtmlEncode(s);
	}
}
