using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels;
using AdopcionMascotas.Servicios;
using AdopcionMascotas.Servicios.Seguridad;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers
{
	/// <summary>
	/// Controlador responsable de la configuración general del sistema.
	/// Permite administrar parámetros como el correo institucional, clave SMTP, logotipos y otros valores globales.
	/// </summary>
	public class ConfiguracionController : BaseController
	{
		private readonly ICorreoService correoService;
		private readonly CifradoService cifradoService;
		private readonly ILogger<ConfiguracionController> _logger;
		private readonly IRepositorioConfiguracion _repositorioConfiguracion;

		/// <summary>
		/// Constructor del <see cref="ConfiguracionController"/> que inicializa los servicios de configuración, correo y cifrado.
		/// </summary>
		/// <param name="repositorioConfiguracion">Repositorio que proporciona acceso a los parámetros de configuración del sistema.</param>
		/// <param name="repositorioUsuario">Repositorio para obtener los datos del usuario autenticado (heredado de <see cref="BaseController"/>).</param>
		/// <param name="correoService">Servicio que gestiona el envío de correos electrónicos desde el sistema.</param>
		/// <param name="cifradoService">Servicio de cifrado utilizado para proteger claves sensibles como contraseñas de correo.</param>
		/// <param name="logger">Registrador para guardar logs de eventos y errores relacionados a configuración.</param>
		public ConfiguracionController(
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioUsuario repositorioUsuario,
			ICorreoService correoService,
			CifradoService cifradoService,
			ILogger<ConfiguracionController> logger) : base(repositorioConfiguracion, repositorioUsuario)
		{
			this.correoService = correoService;
			this.cifradoService = cifradoService;
			_logger = logger;
			_repositorioConfiguracion = repositorioConfiguracion;
		}

		/// <summary>
		/// Muestra la configuración actual del sistema.
		/// </summary>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Index()
		{
			try
			{
				var configuracion = await _repositorioConfiguracion.ObtenerConfiguracion();

				if (configuracion == null)
				{
					_logger.LogWarning("No se encontró configuración en la base de datos.");
					TempData["Error"] = "No se ha definido una configuración inicial del sistema.";
					return RedirectToAction("Error", "Home");
				}

				var model = new ConfiguracionViewModel
				{
					Id = configuracion.Id,
					LogoNavbar = configuracion.LogoNavbar,
					FaviconRuta = configuracion.FaviconRuta,
					CorreoSoporte = configuracion.CorreoSoporte,
					TelefonoSoporte = configuracion.TelefonoSoporte,
					ExtensionSoporte = configuracion.ExtensionSoporte,
					CorreoSistema = configuracion.CorreoSistema,
					ClaveAppCorreo = configuracion.ClaveAppCorreo,
					SmtpServidor = configuracion.SmtpServidor,
					SmtpPuerto = configuracion.SmtpPuerto,
					SmtpSsl = configuracion.SmtpSsl,
					NombreSistema = configuracion.NombreSistema,
					FondoLoginRuta = configuracion.FondoLoginRuta
				};

				return View(model);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al cargar la configuración.");
				TempData["Error"] = "Ocurrió un error al cargar la configuración.";
				return RedirectToAction("Error", "Home");
			}
		}

		/// <summary>
		/// Guarda los cambios realizados en la configuración del sistema.
		/// </summary>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Index(ConfiguracionViewModel model)
		{

			if (!ModelState.IsValid)
			{
				foreach (var entry in ModelState)
				{
					if (entry.Value?.Errors.Count > 0)
					{
						_logger.LogWarning("Error en campo: {Campo} => {Errores}",
							entry.Key,
							string.Join(", ", entry.Value.Errors.Select(e => e.ErrorMessage)));
					}
				}

				TempData["Error"] = "Hay errores de validación. Revisa los campos obligatorios.";
				return View(model);
			}

			if (!ModelState.IsValid) return View(model);

			try
			{
				// Obtener configuración actual (para saber si hay logo anterior que eliminar)
				var configActual = await _repositorioConfiguracion.ObtenerConfiguracion();

				// 1) Procesar FONDO LOGIN (opcional)
				string fondoLoginNombre = configActual?.FondoLoginRuta ?? "fondo.png";

				if (model.FondoLoginFile is { Length: > 0 })
				{
					var ext = Path.GetExtension(model.FondoLoginFile.FileName).ToLowerInvariant();
					var permitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
					if (!permitidas.Contains(ext))
					{
						ModelState.AddModelError(nameof(model.FondoLoginFile), "Formato no permitido. Usa JPG, PNG o WEBP.");
						return View(model);
					}

					var nuevoNombre = $"fondo_{Guid.NewGuid():N}{ext}";
					var rutaNueva = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "Fondos", nuevoNombre);
					Directory.CreateDirectory(Path.GetDirectoryName(rutaNueva)!);

					using var stream = new FileStream(rutaNueva, FileMode.Create);
					await model.FondoLoginFile.CopyToAsync(stream);

					// Elimina el anterior si no es el default
					if (!string.IsNullOrEmpty(configActual?.FondoLoginRuta) &&
						!string.Equals(configActual.FondoLoginRuta, "fondo.png", StringComparison.OrdinalIgnoreCase))
					{
						var rutaAnterior = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "Fondos", configActual.FondoLoginRuta);
						if (System.IO.File.Exists(rutaAnterior)) System.IO.File.Delete(rutaAnterior);
					}

					fondoLoginNombre = nuevoNombre;
					TempData["NuevoFondoLogin"] = fondoLoginNombre;
				}

				string logoNombre = configActual.LogoNavbar; // por defecto conserva el actual

				if (model.LogoFile != null && model.LogoFile.Length > 0)
				{
					var extension = Path.GetExtension(model.LogoFile.FileName);
					logoNombre = $"logo_{Guid.NewGuid()}{extension}";
					var rutaNueva = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "Logos", logoNombre);

					using var stream = new FileStream(rutaNueva, FileMode.Create);
					await model.LogoFile.CopyToAsync(stream);

					if (!string.IsNullOrEmpty(configActual.LogoNavbar) && configActual.LogoNavbar != "LogoNavBar.png")
					{
						var rutaAnterior = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "Logos", configActual.LogoNavbar);
						if (System.IO.File.Exists(rutaAnterior))
						{
							System.IO.File.Delete(rutaAnterior);
						}
					}
				}


				TempData["NuevoLogo"] = logoNombre;

				//para almacenar un nuevo favicon
				string faviconNombre = configActual.FaviconRuta;

				if (model.FaviconFile != null && model.FaviconFile.Length > 0)
				{
					var extension = Path.GetExtension(model.FaviconFile.FileName);
					faviconNombre = $"favicon{extension}";
					var rutaNueva = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", faviconNombre);

					using var stream = new FileStream(rutaNueva, FileMode.Create);
					await model.FaviconFile.CopyToAsync(stream);

					if (!string.IsNullOrEmpty(configActual.FaviconRuta) && configActual.FaviconRuta != "favicon.png")
					{
						var rutaAnterior = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", configActual.FaviconRuta);
						if (System.IO.File.Exists(rutaAnterior))
						{
							System.IO.File.Delete(rutaAnterior);
						}
					}
				}

				// 2) Construir objeto Configuración con todo (incluye nombre del sistema)
				var configuracion = new Configuracion
				{
					Id = model.Id,
					LogoNavbar = string.IsNullOrWhiteSpace(model.LogoNavbar) ? configActual?.LogoNavbar : model.LogoNavbar,
					FaviconRuta = string.IsNullOrWhiteSpace(model.FaviconRuta) ? configActual?.FaviconRuta : model.FaviconRuta,
					CorreoSoporte = string.IsNullOrWhiteSpace(model.CorreoSoporte) ? configActual?.CorreoSoporte : model.CorreoSoporte,
					TelefonoSoporte = string.IsNullOrWhiteSpace(model.TelefonoSoporte) ? configActual?.TelefonoSoporte : model.TelefonoSoporte,
					ExtensionSoporte = string.IsNullOrWhiteSpace(model.ExtensionSoporte) ? configActual?.ExtensionSoporte : model.ExtensionSoporte,
					CorreoSistema = string.IsNullOrWhiteSpace(model.CorreoSistema) ? configActual?.CorreoSistema : model.CorreoSistema,
					SmtpServidor = string.IsNullOrWhiteSpace(model.SmtpServidor) ? configActual?.SmtpServidor : model.SmtpServidor,
					SmtpPuerto = model.SmtpPuerto == 0 ? (configActual?.SmtpPuerto ?? 587) : model.SmtpPuerto,
					SmtpSsl = model.SmtpSsl,
					ClaveAppCorreo = string.IsNullOrWhiteSpace(model.ClaveAppCorreo)
						? configActual?.ClaveAppCorreo
						: cifradoService.Cifrar(model.ClaveAppCorreo),
					NombreSistema = string.IsNullOrWhiteSpace(model.NombreSistema)
						? (configActual?.NombreSistema ?? "Amigos de cuatro patas")
						: model.NombreSistema!.Trim(),
					FondoLoginRuta = fondoLoginNombre
				};


				_logger.LogInformation("Intentando guardar configuración. ID recibido: {Id}", configuracion.Id);

				var filas = await _repositorioConfiguracion.GuardarConfiguracion(configuracion);

				_logger.LogInformation("Resultado de GuardarConfiguracion: filas afectadas = {Filas}", filas);

				TempData["Success"] = "Configuración actualizada correctamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al guardar configuración.");
				TempData["Error"] = "No se pudo guardar la configuración. Intente nuevamente.";
				return View(model);
			}
		}

		/// <summary>
		/// Acción POST para probar la conexión SMTP con los parámetros configurados en el sistema.
		/// Utiliza el servicio de correo para validar si las credenciales y el servidor funcionan correctamente.
		/// </summary>
		/// <returns>Redirecciona a la vista <c>Index</c> con un mensaje de éxito o error en <c>TempData</c>.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> ProbarCorreo()
		{
			var config = await _repositorioConfiguracion.ObtenerConfiguracion();
			var (exito, mensaje) = await correoService.ProbarConexionAsync();

			TempData[exito ? "SmtpPruebaExitosa" : "SmtpPruebaError"] = mensaje;
			TempData["SmtpHost"] = config.SmtpServidor;
			TempData["SmtpPuerto"] = config.SmtpPuerto;
			TempData["SmtpSsl"] = config.SmtpSsl ? "Sí" : "No";

			return RedirectToAction("Index");
		}
	}
}
