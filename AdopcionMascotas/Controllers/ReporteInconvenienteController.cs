using AdopcionMascotas.Atributos;
using AdopcionMascotas.Helpers;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels;
using AdopcionMascotas.Servicios;
using AdopcionMascotas.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net.Mime;

namespace AdopcionMascotas.Controllers
{
	/// <summary>
	/// Controlador responsable de gestionar los reportes de inconvenientes técnicos enviados por los usuarios.
	/// </summary>
	public class ReporteInconvenienteController : BaseController
	{
		private readonly ILogger<ReporteInconvenienteController> _logger;
		private readonly IRepositorioReporteInconveniente _repositorioReporte;
		private readonly ICorreoService _correoService;
		// (Opcional) si prefieres usar explícitamente el repo en este controlador:
		// private readonly IRepositorioConfiguracion _repositorioConfiguracion;

		/// <summary>
		/// Constructor del controlador ReporteInconvenienteController.
		/// </summary>
		public ReporteInconvenienteController(
			ILogger<ReporteInconvenienteController> logger,
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioReporteInconveniente repositorioReporte,
			IRepositorioUsuario repositorioUsuario,
			ICorreoService correoService) : base(repositorioConfiguracion, repositorioUsuario)
		{
			_logger = logger;
			_repositorioReporte = repositorioReporte;
			_correoService = correoService;
			// _repositorioConfiguracion = repositorioConfiguracion; // (si lo quieres local)
		}

		/// <summary>
		/// Muestra el listado de reportes enviados, con posibilidad de filtrar por estado, categoría y fechas.
		/// </summary>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Index(string estado, string categoria, DateTime? desde, DateTime? hasta)
		{
			try
			{
				var reportes = await _repositorioReporte.Buscar(estado, categoria, desde, hasta);
				return View(reportes);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al cargar reportes de inconvenientes.");
				TempData["Error"] = "No se pudo cargar la información de los reportes.";
				return View(new List<ReporteInconveniente>());
			}
		}

		/// <summary>
		/// Muestra el formulario para reportar un inconveniente.
		/// </summary>
		[HttpGet]
		[AllowAnonymous]
		public IActionResult Reportar()
		{
			var model = new ReporteInconvenienteViewModel
			{
				UrlVista = HttpContext.Request.Headers["Referer"].ToString()
			};
			return View(model);
		}

		/// <summary>
		/// Procesa el envío del formulario de reporte de inconveniente.
		/// Envía un correo al equipo de soporte y guarda el registro en la base de datos.
		/// </summary>
		[HttpPost]
		[AllowAnonymous]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Reportar(ReporteInconvenienteViewModel model)
		{
			if (!ModelState.IsValid)
			{
				var errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
				return Json(new { exito = false, mensaje = "Formulario inválido", errores });
			}

			try
			{
				// 1) Obtener configuración y correo de soporte
				var config = await _repositorioConfiguracion.ObtenerConfiguracion();
				var correoSoporte = !string.IsNullOrWhiteSpace(config?.CorreoSoporte)
					? config!.CorreoSoporte
					: (config?.CorreoSistema ?? "soporte@ejemplo.com");

				// 2) Contenido del correo (solo "contenido", sin <html> raíz)
				var contenidoHtml = $@"
					<h3 style='margin:0 0 10px 0;'>Nuevo reporte de inconveniente</h3>
					<table style='width:100%;border-collapse:collapse;'>
					  <tr>
						<td style='padding:6px 8px;border-bottom:1px solid #eee;font-weight:600;'>Nombre:</td>
						<td style='padding:6px 8px;border-bottom:1px solid #eee;'>{(model.EsAnonimo ? "Anónimo" : (model.Nombre ?? "—"))}</td>
					  </tr>
					  <tr>
						<td style='padding:6px 8px;border-bottom:1px solid #eee;font-weight:600;'>Correo:</td>
						<td style='padding:6px 8px;border-bottom:1px solid #eee;'>{(model.EsAnonimo ? "No proporcionado" : (model.Correo ?? "—"))}</td>
					  </tr>
					  <tr>
						<td style='padding:6px 8px;border-bottom:1px solid #eee;font-weight:600;'>Categoría:</td>
						<td style='padding:6px 8px;border-bottom:1px solid #eee;'>{model.Categoria}</td>
					  </tr>
					  <tr>
						<td style='padding:6px 8px;border-bottom:1px solid #eee;font-weight:600;'>Descripción:</td>
						<td style='padding:6px 8px;border-bottom:1px solid #eee;white-space:pre-wrap;'>{model.Descripcion}</td>
					  </tr>
					  <tr>
						<td style='padding:6px 8px;border-bottom:1px solid #eee;font-weight:600;'>URL:</td>
						<td style='padding:6px 8px;border-bottom:1px solid #eee;'>{model.UrlVista}</td>
					  </tr>
					  <tr>
						<td style='padding:6px 8px;font-weight:600;'>Fecha y hora:</td>
						<td style='padding:6px 8px;'>{DateTime.Now:dd/MM/yyyy HH:mm}</td>
					  </tr>
					</table>";

				// 3) Branding: asunto y cuerpo envueltos con nombre del sistema
				var asuntoPlano = $"Reporte de Inconveniente - {model.Categoria}";
				var asunto = await CorreoBrandingHelper.PrefijarAsuntoAsync(_repositorioConfiguracion, asuntoPlano);
				var cuerpoHtml = await CorreoBrandingHelper.EnvolverCuerpoHtmlAsync(
					_repositorioConfiguracion,
					titulo: "Nuevo reporte recibido",
					contenidoHtml: contenidoHtml,
					notaPie: null // usa el pie por defecto del helper
				);

				// 4) Adjunto (opcional)
				Attachment adjunto = null;
				if (model.ArchivoAdjunto != null && model.ArchivoAdjunto.Length > 0)
				{
					var stream = model.ArchivoAdjunto.OpenReadStream();
					adjunto = new Attachment(stream, model.ArchivoAdjunto.FileName, MediaTypeNames.Application.Octet);
				}

				// 5) Enviar correo (el ServicioCorreo además prefija [NombreSistema] si no lo hiciera aquí)
				await _correoService.EnviarCorreoAsync(
					para: correoSoporte,
					asunto: asunto,
					cuerpoHtml: cuerpoHtml,
					replyTo: model.EsAnonimo ? null : model.Correo,
					adjunto: adjunto
				);

				// 6) Guardar en la base de datos
				var reporte = new ReporteInconveniente
				{
					Nombre = model.EsAnonimo ? null : model.Nombre,
					Correo = model.EsAnonimo ? null : model.Correo,
					Categoria = model.Categoria,
					Descripcion = model.Descripcion,
					UrlVista = model.UrlVista,
					FechaReporte = DateTime.Now,
					Estado = "Pendiente",
					EsAnonimo = model.EsAnonimo
				};

				await _repositorioReporte.Insertar(reporte);

				TempData["Success"] = "Tu reporte ha sido enviado exitosamente.";
				return Json(new { exito = true, mensaje = "Tu reporte ha sido enviado exitosamente." });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al enviar reporte de inconveniente.");
				TempData["Error"] = "Ocurrió un error al enviar el reporte. Intenta más tarde.";
				return Json(new { exito = false, mensaje = "Ocurrió un error al enviar el reporte." });
			}
		}

		/// <summary>
		/// Muestra el detalle de un reporte de inconveniente específico.
		/// </summary>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Ver(int id)
		{
			try
			{
				var reporte = await _repositorioReporte.ObtenerPorId(id);
				if (reporte == null)
				{
					TempData["Error"] = "El reporte no fue encontrado.";
					return RedirectToAction("Index");
				}

				return View(reporte);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al cargar el detalle del reporte con ID {Id}.", id);
				TempData["Error"] = "Ocurrió un error al intentar cargar el reporte.";
				return RedirectToAction("Index");
			}
		}

		/// <summary>
		/// Guarda los cambios realizados al reporte (cambio de estado, observaciones, etc.).
		/// </summary>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Ver(ReporteInconveniente model)
		{
			if (!ModelState.IsValid)
				return View(model);

			try
			{
				await _repositorioReporte.Actualizar(model);
				TempData["Success"] = "El reporte fue actualizado correctamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al actualizar el reporte con ID {Id}.", model.Id);
				TempData["Error"] = "No se pudo guardar la información. Intente más tarde.";
				return View(model);
			}
		}
	}
}
