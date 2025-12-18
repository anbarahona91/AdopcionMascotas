using AdopcionMascotas.Interfaces;

namespace AdopcionMascotas.Helpers
{
	public static class CorreoBrandingHelper
	{
		/// Obtiene el nombre del sistema con fallback seguro
		public static async Task<string> ObtenerNombreSistemaAsync(IRepositorioConfiguracion repo)
		{
			var cfg = await repo.ObtenerConfiguracion();
			return string.IsNullOrWhiteSpace(cfg?.NombreSistema)
				? "Amigos de Cuatro Patas"
				: cfg!.NombreSistema.Trim();
		}

		/// Prefija el asunto con [NombreSistema]
		public static async Task<string> PrefijarAsuntoAsync(IRepositorioConfiguracion repo, string asuntoPlano)
		{
			var nombre = await ObtenerNombreSistemaAsync(repo);
			return $"[{nombre}] {asuntoPlano}";
		}

		/// Envuelve el cuerpo con una plantilla HTML simple y cuidada
		public static async Task<string> EnvolverCuerpoHtmlAsync(
			IRepositorioConfiguracion repo,
			string titulo,
			string contenidoHtml,
			string? notaPie = null)
		{
			var nombre = await ObtenerNombreSistemaAsync(repo);
			var pie = notaPie ?? $"{nombre} · Mensaje automático, no responder.";

			// Puedes enriquecer estilos si lo deseas; limpio y compatible con la mayoría de clientes.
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
							  <h2 style=""margin:0;font-size:18px;line-height:1.3;"">{nombre}</h2>
							  <div style=""opacity:.9;font-size:13px;"">{titulo}</div>
							</td>
						  </tr>
						  <tr>
							<td style=""padding:20px;color:#222;"">
							  {contenidoHtml}
							</td>
						  </tr>
						  <tr>
							<td style=""background:#fafbff;border-top:1px solid #e6e8ef;color:#5b6170;padding:14px 20px;font-size:12px;"">
							  {pie}
							</td>
						  </tr>
						</table>
					  </td>
					</tr>
				  </table>
				</body>
				</html>";
		}
	}
}
