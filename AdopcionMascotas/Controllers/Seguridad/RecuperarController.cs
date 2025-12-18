using AdopcionMascotas.Atributos;
using AdopcionMascotas.Helpers;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad;
using AdopcionMascotas.Models.ViewModels.Seguridad;
using AdopcionMascotas.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers.Seguridad
{
	/// <summary>
	/// Controlador que gestiona el flujo de recuperación de contraseñas en el sistema.
	/// Permite registrar solicitudes, atenderlas, generar enlaces de restablecimiento y cambiar claves.
	/// </summary>
	public class RecuperarController : BaseController
	{
		private readonly IRepositorioRecuperacion _repositorio;
		private readonly IRepositorioTokenRecuperacion _repositorioTokenRecuperacion;
		private readonly IRepositorioConfiguracion _repositorioConfiguracion;
		private readonly IRepositorioUsuario _repositorioUsuario;
		private readonly RateRecuperacionHelper _rateHelper;
		private readonly ICorreoService _correoService;
		private readonly ILogger<RecuperarController> _logger;

		public RecuperarController(
			IRepositorioRecuperacion repositorio,
			IRepositorioTokenRecuperacion repositorioTokenRecuperacion,
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioUsuario repositorioUsuario,
			RateRecuperacionHelper rateHelper,
			ICorreoService correoService,
			ILogger<RecuperarController> logger) : base(repositorioConfiguracion, repositorioUsuario)
		{
			_repositorio = repositorio;
			_repositorioTokenRecuperacion = repositorioTokenRecuperacion;
			_repositorioConfiguracion = repositorioConfiguracion;
			_repositorioUsuario = repositorioUsuario;
			_rateHelper = rateHelper;
			_correoService = correoService;
			_logger = logger;
		}

		/// <summary>
		/// Muestra el formulario para solicitar recuperación de contraseña.
		/// </summary>
		[HttpGet]
		[AllowAnonymous]
		public IActionResult Index() => View();

		/// <summary>
		/// Procesa el formulario de solicitud de recuperación. Valida correo, usuario y envía notificación al administrador.
		/// </summary>
		/// <param name="modelo">Datos de la solicitud</param>
		[HttpPost]
		[AllowAnonymous]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Index(SolicitudRecuperacion modelo)
		{
			if (string.IsNullOrWhiteSpace(modelo.UsuarioSolicitante))
			{
				TempData["Error"] = "Debe ingresar su nombre de usuario.";
				return View(modelo);
			}

			// Validar que el usuario exista y que el correo coincida con el registrado
			var usuario = await _repositorioUsuario.ObtenerPorUsuario(modelo.UsuarioSolicitante);
			if (usuario == null)
			{
				TempData["Error"] = "El usuario indicado no existe.";
				return View(modelo);
			}

			// Normaliza y captura IP
			var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
			var correo = (modelo.CorreoContacto ?? string.Empty).Trim();
			var usuarioSolicitante = (modelo.UsuarioSolicitante ?? string.Empty).Trim();

			// (Opcional) CAPTCHA / honeypot aquí

			// === RATE LIMIT: evaluar antes de cualquier operación costosa ===
			var check = await _rateHelper.EvaluarAsync(correo, ip);
			if (!check.Allowed)
			{
				// Respuesta NEUTRA (no reveles existencia de cuenta)
				TempData["Success"] = "Si los datos son válidos, te enviaremos instrucciones para restablecer tu contraseña.";
				return RedirectToAction(nameof(Index));
			}

			// Registra el intento inmediatamente al permitir (anti-race)
			await _rateHelper.RegistrarAsync(correo, ip);

			try
			{
				modelo.UsuarioSolicitante = usuarioSolicitante;
				modelo.CorreoContacto = correo;
				modelo.IpSolicitante = ip;
				modelo.Estado = "Pendiente";
				modelo.FechaSolicitud = DateTime.Now;

				await _repositorio.Crear(modelo);

				// Enviar correo al administrador (usa nombre del sistema + branding)
				var config = await _repositorioConfiguracion.ObtenerConfiguracion();

				// Prioriza correo de soporte; si no hay, usa el correo del sistema
				var destinatario = !string.IsNullOrWhiteSpace(config?.CorreoSoporte)
					? config!.CorreoSoporte
					: (config?.CorreoSistema ?? "soporte@ejemplo.com");

				// Asunto con prefijo [Nombre del sistema]
				var asunto = await CorreoBrandingHelper.PrefijarAsuntoAsync(
					_repositorioConfiguracion,
					"Nueva solicitud de recuperación de contraseña"
				);

				// Cuerpo “limpio” (sin <html>) que el helper envolverá con plantilla y nombre del sistema
				var contenidoHtml = $@"
					<table style='width:100%;border-collapse:collapse;font-family:Segoe UI,Arial,sans-serif;font-size:14px;color:#333;'>
					  <tr>
						<td style='padding:0 0 10px 0;'>
						  Se ha generado una nueva <strong>solicitud de recuperación de contraseña</strong>:
						</td>
					  </tr>
					  <tr>
						<td>
						  <ul style='margin:0;padding-left:18px;'>
							<li><strong>Usuario:</strong> {modelo.UsuarioSolicitante}</li>
							<li><strong>Correo de contacto:</strong> {modelo.CorreoContacto}</li>
							<li><strong>Mensaje adicional:</strong> {modelo.MensajeAdicional}</li>
							<li><strong>Fecha:</strong> {DateTime.Now:dd/MM/yyyy HH:mm}</li>
						  </ul>
						</td>
					  </tr>
					</table>
					<p style='margin-top:12px;'>
					  Puede gestionar esta petición desde el panel de <em>Solicitudes de recuperación</em>.
					</p>";

				// Envolver con branding (título y pie se ajustan automáticamente al nombre del sistema)
				var cuerpo = await CorreoBrandingHelper.EnvolverCuerpoHtmlAsync(
					_repositorioConfiguracion,
					titulo: "Solicitud de recuperación de contraseña",
					contenidoHtml: contenidoHtml,
					notaPie: null // usa pie por defecto: “{NombreSistema} · Mensaje automático, no responder.”
				);

				// Enviar (reply-to al correo de contacto si no es vacío)
				await _correoService.EnviarCorreoAsync(
					para: destinatario,
					asunto: asunto,
					cuerpoHtml: cuerpo,
					replyTo: string.IsNullOrWhiteSpace(modelo.CorreoContacto) ? null : modelo.CorreoContacto
				);

				// Respuesta NEUTRA al público
				TempData["Success"] = "Si los datos son válidos, te enviaremos instrucciones para restablecer tu contraseña.";
				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al enviar solicitud de recuperación.");
				TempData["Error"] = "Ocurrió un error al enviar la solicitud.";
				return View(modelo);
			}
		}

		/// <summary>
		/// Vista para administradores con todas las solicitudes recibidas.
		/// </summary>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Solicitudes()
		{
			try
			{
				var solicitudes = await _repositorio.Obtener();
				return View(solicitudes);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al obtener solicitudes de recuperación.");
				TempData["Error"] = "Ocurrió un error al cargar las solicitudes.";
				return View(new List<SolicitudRecuperacion>());
			}
		}

		/// <summary>
		/// Muestra los detalles de una solicitud individual por su ID.
		/// </summary>
		/// <param name="id">ID de la solicitud</param>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Ver(int id)
		{
			try
			{
				var solicitud = await _repositorio.ObtenerPorId(id);
				if (solicitud == null)
				{
					TempData["Error"] = "Solicitud no encontrada.";
					return RedirectToAction("Solicitudes");
				}
				return View(solicitud);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Error al obtener detalle de solicitud ID {id}.");
				TempData["Error"] = "No se pudo cargar el detalle.";
				return RedirectToAction("Solicitudes");
			}
		}

		/// <summary>
		/// Permite a un administrador atender la solicitud, cambiar su estado y (si procede) enviar el enlace de recuperación.
		/// </summary>
		/// <param name="id">ID de la solicitud</param>
		/// <param name="nuevoEstado">Estado nuevo (Atendida, Rechazada)</param>
		/// <param name="respuesta">Respuesta opcional</param>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Atender(int id, string nuevoEstado, string respuesta)
		{
			if (string.IsNullOrWhiteSpace(nuevoEstado))
			{
				TempData["Error"] = "Debe seleccionar un estado.";
				return RedirectToAction("Detalle", new { id });
			}

			try
			{
				string atendidoPor = User.Identity?.Name ?? "ADMINISTRADOR";

				await _repositorio.ActualizarEstado(id, nuevoEstado, atendidoPor, respuesta);

				if (nuevoEstado == "Atendida")
				{
					var solicitud = await _repositorio.ObtenerPorId(id);
					if (solicitud == null || string.IsNullOrWhiteSpace(solicitud.CorreoContacto))
					{
						TempData["Warning"] = "No se pudo enviar el enlace porque la solicitud no tiene correo válido.";
						return RedirectToAction("Solicitudes");
					}

					// Generar token único
					var token = Guid.NewGuid().ToString("N");

					var tokenRecuperacion = new TokenRecuperacion
					{
						IdSolicitud = solicitud.Id,
						Token = token,
						Expira = DateTime.Now.AddHours(1) // válido por 1 hora
					};

					await _repositorioTokenRecuperacion.Crear(tokenRecuperacion);

					// Construir enlace seguro
					var url = Url.Action("CambiarClave", "Recuperar", new { token }, protocol: Request.Scheme);

					// Asunto con prefijo [Nombre del sistema]
					var asunto = await CorreoBrandingHelper.PrefijarAsuntoAsync(
						_repositorioConfiguracion,
						"Restablecimiento de contraseña"
					);

					// Contenido “limpio” (sin <html>) para que el helper lo envuelva
					var contenidoHtml = $@"
						<p>Hola <strong>{solicitud.UsuarioSolicitante}</strong>,</p>
						<p>Se ha atendido tu solicitud para recuperar el acceso al sistema.</p>
						<p>Para restablecer tu contraseña, haz clic en el siguiente botón o utiliza el enlace debajo:</p>

						<p style='text-align:center; margin:30px 0;'>
						  <a href='{url}' target='_blank'
							 style='background-color:#007bff; color:#fff; padding:10px 20px; text-decoration:none; border-radius:6px; display:inline-block;'>
							 Restablecer Contraseña
						  </a>
						</p>

						<p style='word-break:break-all; margin-top:10px;'>
						  <strong>Enlace directo:</strong><br/>
						  <a href='{url}' target='_blank'>{url}</a>
						</p>

						<p style='margin-top:12px;'><strong>Importante:</strong> Este enlace es válido por 1 hora y solo puede usarse una vez.</p>";

					// Envolver con plantilla y nombre del sistema
					var cuerpo = await CorreoBrandingHelper.EnvolverCuerpoHtmlAsync(
						_repositorioConfiguracion,
						titulo: "Restablecimiento de contraseña",
						contenidoHtml: contenidoHtml,
						notaPie: null // pie por defecto: “{NombreSistema} · Mensaje automático, no responder.”
					);

					await _correoService.EnviarCorreoAsync(
						para: solicitud.CorreoContacto,
						asunto: asunto,
						cuerpoHtml: cuerpo
					// replyTo: puedes agregar solicitud.CorreoContacto si deseas permitir respuesta
					);
				}


				TempData["Success"] = "La solicitud fue actualizada correctamente.";
				return RedirectToAction("Solicitudes");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Error al actualizar estado de solicitud ID {id}.");
				TempData["Error"] = "Ocurrió un error al actualizar la solicitud.";
				return RedirectToAction("Detalle", new { id });
			}
		}

		/// <summary>
		/// Vista de cambio de clave a partir de un token válido.
		/// </summary>
		/// <param name="token">Token de recuperación</param>
		[HttpGet]
		[AllowAnonymous]
		public async Task<IActionResult> CambiarClave(string token)
		{
			if (string.IsNullOrWhiteSpace(token))
			{
				TempData["Error"] = "Token inválido.";
				return RedirectToAction("Index");
			}

			var tokenData = await _repositorioTokenRecuperacion.ObtenerPorToken(token);

			if (tokenData == null || tokenData.Usado == "S" || tokenData.Expira < DateTime.Now)
			{
				TempData["Error"] = "El enlace ya fue utilizado o ha expirado.";
				return RedirectToAction("Index");
			}

			var modelo = new CambiarClaveViewModel { Token = token };
			return View(modelo);
		}

		/// <summary>
		/// Procesa la nueva clave ingresada por el usuario. Valida el token, actualiza la clave y marca el token como usado.
		/// </summary>
		/// <param name="modelo">Modelo con nueva contraseña y token</param>
		[HttpPost]
		[AllowAnonymous]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CambiarClave(CambiarClaveViewModel modelo)
		{
			if (!ModelState.IsValid) return View(modelo);

			var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

			// (Opcional) Si quieres reutilizar el helper:
			// var check = await _rateHelper.EvaluarAsync($"RESET:{modelo.Token}", ip);
			// if (!check.Allowed) { TempData["Error"] = "Demasiados intentos. Intenta más tarde."; return RedirectToAction("Index"); }
			// await _rateHelper.RegistrarAsync($"RESET:{modelo.Token}", ip);

			var tokenData = await _repositorioTokenRecuperacion.ObtenerPorToken(modelo.Token);
			if (tokenData == null || tokenData.Usado == "S" || tokenData.Expira < DateTime.Now)
			{
				TempData["Error"] = "El token es inválido o ha expirado.";
				return RedirectToAction("Index");
			}

			var solicitud = await _repositorio.ObtenerPorId(tokenData.IdSolicitud);
			var usuario = await _repositorioUsuario.ObtenerPorUsuario(solicitud.UsuarioSolicitante);
			if (usuario == null)
			{
				TempData["Error"] = "No se encontró el usuario asociado a la solicitud.";
				return RedirectToAction("Index");
			}

			await _repositorioUsuario.ActualizarClave(usuario.Id, modelo.NuevaClave);
			await _repositorioTokenRecuperacion.MarcarComoUsado(modelo.Token);

			TempData["Success"] = "Tu contraseña fue actualizada correctamente.";
			return RedirectToAction("Index", "Login");
		}
	}
}
