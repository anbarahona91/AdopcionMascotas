using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.ViewModels;
using AdopcionMascotas.Repositorios.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdopcionMascotas.Controllers
{
	/// <summary>
	/// Controlador CRUD para la gestión de mascotas del refugio.
	/// Restringido a los roles <c>Administrador</c> y <c>Refugio</c>.
	/// Expone acciones de listado con filtros/paginación, creación, edición, detalle y eliminación lógica.
	/// </summary>
	[Authorize(Roles = "ADMINISTRADOR,REFUGIO")]
	[Route("mascotas")]
	public class MascotasController : BaseController
	{
		private readonly IRepositorioMascota _repoMascota;
		private readonly ILogger<MascotasController> _logger;
		private readonly IRepositorioUsuario _repoUsuario;

		// ▲ Claves TempData estandarizadas
		private const string OK = "Ok";
		private const string WARN = "Warn";
		private const string ERROR = "Error";
		private const string INFO = "Info";

		/// <summary>
		/// Inicializa una nueva instancia del controlador.
		/// </summary>
		/// <param name="repoMascota">Repositorio de acceso a datos de mascotas.</param>
		/// <param name="logger">Logger para trazas y errores.</param>
		/// <param name="repoUsuario">Repositorio para obtener el usuario actual.</param>
		public MascotasController(
			IRepositorioMascota repoMascota, 
			ILogger<MascotasController> logger,
			IRepositorioConfiguracion repositorioConfiguracion, 
			IRepositorioUsuario repoUsuario) : base(repositorioConfiguracion, repoUsuario)
		{
			_repoMascota = repoMascota;
			_logger = logger;
			_repoUsuario = repoUsuario;
		}

		/// <summary>
		/// Página de índice: lista mascotas con filtros y paginación.
		/// </summary>
		/// <param name="q">Texto libre de búsqueda.</param>
		/// <param name="especie">Filtro por especie (PERRO, GATO, OTRO).</param>
		/// <param name="estadoAdopcion">Filtro por estado de adopción (DISPONIBLE, RESERVADO, etc.).</param>
		/// <param name="tamano">Filtro por tamaño (PEQUENO, MEDIANO, GRANDE).</param>
		/// <param name="pagina">Número de página (1-based). Por defecto 1.</param>
		/// <param name="tamanoPagina">Tamaño de página. Por defecto 12.</param>
		/// <returns>Vista con <see cref="MascotaListadoViewModel"/> poblado.</returns>
		// GET /mascotas
		[HttpGet("")]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Index(string? q, string? especie, string? estadoAdopcion, string? tamano, int pagina = 1, int tamanoPagina = 12)
		{
			try
			{
				var (items, total) = await _repoMascota.BuscarPaginadoAsync(q, especie, estadoAdopcion, tamano, pagina, tamanoPagina);
				var vm = new MascotaListadoViewModel
				{
					Q = q,
					Especie = especie,
					EstadoAdopcion = estadoAdopcion,
					Tamano = tamano,
					Pagina = pagina,
					TamanoPagina = tamanoPagina,
					Total = total,
					Registros = items
				};
				return View(vm);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error en Index de Mascotas. Filtros: q={q}, especie={especie}, estado={estadoAdopcion}, tamano={tamano}, pagina={pagina}", q, especie, estadoAdopcion, tamano, pagina);
				TempData[ERROR] = "Ocurrió un error al cargar el listado de mascotas.";
				return View(new MascotaListadoViewModel()); // vista no se quiebra
			}
		}

		/// <summary>
		/// Muestra el formulario de creación de una nueva mascota.
		/// </summary>
		/// <returns>Vista con un <see cref="MascotaFormularioVm"/> en blanco.</returns>
		// GET /mascotas/crear
		[HttpGet("crear")]
		[FiltroPermisoRutaAtribute]
		public IActionResult Crear()
		{
			try
			{
				return View(new MascotaFormularioViewModel());
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al abrir formulario de creación.");
				TempData[ERROR] = "No se pudo abrir el formulario de creación.";
				return RedirectToAction(nameof(Index));
			}
		}

		/// <summary>
		/// Procesa la creación de una nueva mascota.
		/// </summary>
		/// <param name="vm">Modelo con los datos capturados en el formulario.</param>
		/// <returns>
		/// Redirige a <see cref="Editar(int)"/> al crear con éxito; si la validación falla, retorna la misma vista con errores.
		/// </returns>
		/// <remarks>
		/// Establece una imagen por defecto si <c>FotoUrl</c> no fue provista.
		/// Registra auditoría con el usuario actual.
		/// </remarks>
		// POST /mascotas/crear
		[HttpPost("crear"), ValidateAntiForgeryToken]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Crear(MascotaFormularioViewModel vm)
		{
			try
			{
				if (!ModelState.IsValid)
				{
					_logger.LogWarning("ModelState inválido en Crear: {errores}", string.Join(" | ", ModelState.Where(kv => kv.Value?.Errors.Count > 0).Select(kv => $"{kv.Key}:{string.Join(",", kv.Value!.Errors.Select(e => e.ErrorMessage))}")));
					TempData[WARN] = "Revisa los datos del formulario.";
					return View(vm);
				}

				// ▲ Procesar imagen si viene adjunta
				string? fotoFinal = vm.FotoUrl;
				if (vm.FotoArchivo != null && vm.FotoArchivo.Length > 0)
				{
					try
					{
						fotoFinal = await GuardarImagenAsync(vm.FotoArchivo);
					}
					catch (Exception exImg)
					{
						_logger.LogWarning(exImg, "Error al guardar la imagen en Crear.");
						ModelState.AddModelError(nameof(vm.FotoArchivo), "No se pudo guardar la imagen.");
						TempData[WARN] = "La imagen no se pudo guardar. Inténtalo de nuevo o usa otra imagen.";
						return View(vm);
					}
				}

				if (string.IsNullOrWhiteSpace(fotoFinal))
					fotoFinal = "/img/Mascotas/imagenDefault.png"; // ▲ usa misma carpeta que guardado

				var usuario = await ObtenerLoginAuditoriaAsync();
				var id = await _repoMascota.CrearAsync(new
				{
					vm.Nombre,
					vm.Especie,
					vm.Raza,
					Sexo = vm.Sexo,
					Tamano = vm.Tamano,
					vm.Color,
					vm.PesoKg,
					vm.EdadMeses,
					FechaIngreso = vm.FechaIngreso,
					vm.Esterilizado,
					vm.Vacunado,
					vm.Desparasitado,
					vm.Microchip,
					EstadoAdopcion = vm.EstadoAdopcion,
					vm.Temperamento,
					vm.Descripcion,
					FotoUrl = fotoFinal, // ▲ consistente
					Destacado = vm.Destacado,
					vm.Ubicacion
				}, usuario);

				TempData[OK] = "Mascota creada correctamente.";
				return RedirectToAction(nameof(Editar), new { id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error inesperado en Crear.");
				TempData[ERROR] = "Ocurrió un error al crear la mascota.";
				return View(vm);
			}
		}

		/// <summary>
		/// Muestra el formulario de edición para la mascota indicada.
		/// </summary>
		/// <param name="id">Identificador de la mascota.</param>
		/// <returns>
		/// Vista de edición con <see cref="MascotaFormularioVm"/>; <c>404</c> si no existe.
		/// </returns>
		// GET /mascotas/editar/{id}
		[HttpGet("editar/{id:int}")]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Editar(int id)
		{
			try
			{
				var d = await _repoMascota.ObtenerPorIdAsync(id);
				if (d == null)
				{
					_logger.LogWarning("Editar: no se encontró la mascota {id}.", id);
					return NotFound();
				}

				var vm = new MascotaFormularioViewModel
				{
					IdMascota = (int)d.IdMascota,
					Nombre = (string)d.Nombre,
					Especie = (string)d.Especie,
					Raza = d.Raza as string,
					Sexo = (string)d.Sexo,
					Tamano = (string)d.Tamano,
					Color = d.Color as string,
					PesoKg = (decimal?)(d.PesoKg ?? null),
					EdadMeses = (int)d.EdadMeses,
					FechaIngreso = (DateTime)d.FechaIngreso,
					Esterilizado = (string)d.Esterilizado,
					Vacunado = (string)d.Vacunado,
					Desparasitado = (string)d.Desparasitado,
					Microchip = d.Microchip as string,
					EstadoAdopcion = (string)d.EstadoAdopcion,
					Temperamento = d.Temperamento as string,
					Descripcion = d.Descripcion as string,
					FotoUrl = d.FotoUrl as string,
					Destacado = (string)d.Destacado,
					Ubicacion = d.Ubicacion as string,
					VersionFila = (long)d.VersionFila
				};
				return View(vm);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al cargar edición de mascota {id}.", id);
				TempData[ERROR] = "No se pudo cargar la información de la mascota.";
				return RedirectToAction(nameof(Index));
			}
		}

		/// <summary>
		/// Procesa la edición de la mascota indicada.
		/// </summary>
		/// <param name="id">Identificador de la mascota (ruta).</param>
		/// <param name="vm">Modelo con cambios a guardar.</param>
		/// <returns>
		/// Redirige a <see cref="Editar(int)"/> al guardar; si la validación falla, retorna la vista con errores.
		/// </returns>
		/// <remarks>
		/// Valida concurrencia optimista vía <c>VersionFila</c>. Si la actualización afecta 0 filas se informa al usuario para reintentar.
		/// </remarks>
		// POST /mascotas/editar/{id}
		[HttpPost("editar/{id:int}"), ValidateAntiForgeryToken]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Editar(int id, MascotaFormularioViewModel vm)
		{
			try
			{
				if (!ModelState.IsValid)
				{
					_logger.LogWarning("ModelState inválido en Editar {id}: {errores}", id, 
						string.Join(" | ", ModelState.Where(kv => kv.Value?.Errors.Count > 0).Select(kv => $"{kv.Key}:{string.Join(",", kv.Value!.Errors.Select(e => e.ErrorMessage))}")));
					TempData[WARN] = "Revisa los datos del formulario.";
					return View(vm);
				}
				if (vm.IdMascota != id)
				{
					_logger.LogWarning("Editar: mismatch de id ruta={rutaId} vs vm={vmId}", id, vm.IdMascota);
					return BadRequest();
				}

				// ▲ Si viene una nueva imagen en edición, guardarla
				if (vm.FotoArchivo != null && vm.FotoArchivo.Length > 0)
				{
					try
					{
						vm.FotoUrl = await GuardarImagenAsync(vm.FotoArchivo);
					}
					catch (Exception exImg)
					{
						_logger.LogWarning(exImg, "Error al guardar la imagen en Editar {id}.", id);
						ModelState.AddModelError(nameof(vm.FotoArchivo), "No se pudo guardar la nueva imagen.");
						TempData[WARN] = "La imagen no se pudo guardar. Inténtalo de nuevo o usa otra imagen.";
						return View(vm);
					}
				}

				if (string.IsNullOrWhiteSpace(vm.FotoUrl))
					vm.FotoUrl = "/img/Mascotas/imagenDefault.png";

				var usuario = await ObtenerLoginAuditoriaAsync();
				var filas = await _repoMascota.ActualizarAsync(id, new
				{
					vm.Nombre,
					vm.Especie,
					vm.Raza,
					Sexo = vm.Sexo,
					Tamano = vm.Tamano,
					vm.Color,
					vm.PesoKg,
					vm.EdadMeses,
					FechaIngreso = vm.FechaIngreso,
					vm.Esterilizado,
					vm.Vacunado,
					vm.Desparasitado,
					vm.Microchip,
					EstadoAdopcion = vm.EstadoAdopcion,
					vm.Temperamento,
					vm.Descripcion,
					FotoUrl = vm.FotoUrl, // ▲ consistente
					Destacado = vm.Destacado,
					vm.Ubicacion
				}, usuario, vm.VersionFila);

				if (filas == 0)
				{
					TempData[WARN] = "No se guardó: la versión cambió. Actualiza la página e inténtalo de nuevo.";
					return View(vm);
				}

				TempData[OK] = "Cambios guardados.";
				return RedirectToAction(nameof(Editar), new { id });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error inesperado al editar mascota {id}.", id);
				TempData[ERROR] = "Ocurrió un error al guardar los cambios.";
				return View(vm);
			}
		}

		/// <summary>
		/// Muestra el detalle de una mascota.
		/// </summary>
		/// <param name="id">Identificador de la mascota.</param>
		/// <returns>Vista de detalle con el registro; <c>404</c> si no existe.</returns>
		// GET /mascotas/detalle/{id}
		[HttpGet("detalle/{id:int}")]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Detalle(int id)
		{
			try
			{
				var d = await _repoMascota.ObtenerPorIdAsync(id);
				if (d == null)
				{
					_logger.LogWarning("Detalle: mascota {id} no encontrada.", id);
					return NotFound();
				}
				return View(d);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al cargar detalle de mascota {id}.", id);
				TempData[ERROR] = "No se pudo cargar el detalle.";
				return RedirectToAction(nameof(Index));
			}
		}

		/// <summary>
		/// Realiza la eliminación lógica de una mascota.
		/// </summary>
		/// <param name="id">Identificador de la mascota.</param>
		/// <returns>Redirección a <see cref="Index"/> con mensaje de resultado.</returns>
		/// <remarks>
		/// No borra físicamente; marca el registro como eliminado y registra auditoría con el usuario actual.
		/// </remarks>
		// POST /mascotas/eliminar/{id}
		[HttpPost("eliminar/{id:int}"), ValidateAntiForgeryToken]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Eliminar(int id)
		{
			try
			{
				var usuario = await ObtenerLoginAuditoriaAsync();
				var filas = await _repoMascota.EliminarLogicoAsync(id, usuario);
				TempData[filas > 0 ? OK : WARN] = filas > 0 ? "Mascota eliminada." : "No se eliminó (ya no existe o ya estaba eliminada).";
				return RedirectToAction(nameof(Index));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al eliminar lógicamente mascota {id}.", id);
				TempData[ERROR] = "Ocurrió un error al eliminar la mascota.";
				return RedirectToAction(nameof(Index));
			}
		}

		/// <summary>
		/// Devuelve un listado (JSON) con las URLs relativas de todas las imágenes de mascotas
		/// almacenadas en <c>wwwroot/uploads/mascotas</c>.
		/// </summary>
		/// <returns>
		/// Un <see cref="JsonResult"/> con un arreglo de cadenas (URLs relativas),
		/// p. ej.: <c>["/uploads/mascotas/a1b2c3.webp", "/uploads/mascotas/d4e5f6.png"]</c>.
		/// </returns>
		/// <remarks>
		/// Detalles de implementación:
		/// <list type="bullet">
		///   <item>Si la carpeta no existe, se crea automáticamente.</item>
		///   <item>Se filtran archivos por extensiones permitidas: .jpg, .jpeg, .png, .webp</item>
		///   <item>Las rutas devueltas son relativas a <c>wwwroot</c>, aptas para usarse en <c>&lt;img src="..." /&gt;</c>.</item>
		/// </list>
		/// Consideraciones:
		/// <list type="bullet">
		///   <item>Para entornos con muchas imágenes, podría convenir paginar o limitar resultados.</item>
		///   <item>Si sirves archivos estáticos, verifica que el middleware de estáticos esté habilitado.</item>
		/// </list>
		/// </remarks>
		[HttpGet("galeria")]
		public IActionResult Galeria()
		{
			try
			{
				// ▲ Unificación de rutas: carpeta física y URL relativa coherentes
				var carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "Mascotas");
				Directory.CreateDirectory(carpeta);

				var extensiones = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp" };

				var urls = Directory.EnumerateFiles(carpeta)
					.Where(p => extensiones.Contains(Path.GetExtension(p)))
					.OrderByDescending(p => System.IO.File.GetLastWriteTimeUtc(p))
					.Select(p => "/img/Mascotas/" + Path.GetFileName(p))
					.ToArray();

				return Json(urls);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al construir la galería de imágenes.");
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = "No se pudo cargar la galería." });
			}
		}

		/// <summary>
		/// Obtiene el identificador o login del usuario autenticado para auditoría.
		/// </summary>
		/// <returns>Login del usuario actual; si no está disponible, retorna <c>"sistema"</c>.</returns>
		private async Task<string> ObtenerLoginAuditoriaAsync()
		{
			const string fallback = "sistema";
			try
			{
				var u = await base.ObtenerUsuarioActualAsync();
				return u?.UsuarioSistema
					   ?? User?.Identity?.Name
					   ?? fallback;
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "No se pudo resolver el login para auditoría. Usando 'sistema'.");
				return fallback;
			}
		}

		/// <summary>
		/// Guarda de forma asíncrona una imagen subida (JPEG/PNG/WebP) en <c>wwwroot/uploads/mascotas</c>
		/// y devuelve la URL relativa para persistir en base de datos.
		/// </summary>
		/// <param name="archivo">
		/// Archivo de imagen recibido desde un formulario (IFormFile).
		/// Debe tener un <c>ContentType</c> permitido: <c>image/jpeg</c>, <c>image/png</c> o <c>image/webp</c>.
		/// </param>
		/// <returns>
		/// Ruta/URL relativa (por ejemplo: <c>/uploads/mascotas/abc123.webp</c>) que puede guardarse en la BD
		/// y usarse directamente en vistas (<c>&lt;img src="..." /&gt;</c>).
		/// </returns>
		/// <exception cref="InvalidOperationException">
		/// Se lanza cuando el tipo de contenido del archivo no es un formato de imagen permitido.
		/// </exception>
		/// <remarks>
		/// Seguridad y consideraciones:
		/// <list type="bullet">
		///   <item>
		///     Valida el <c>ContentType</c> contra una lista blanca básica. Si necesitas mayor robustez,
		///     considera inspecionar la cabecera real del archivo (firma mágica) y/o re-procesarlo.
		///   </item>
		///   <item>
		///     El nombre del archivo se genera con <see cref="Guid"/> para evitar colisiones y
		///     minimizar problemas de inyección por nombre de archivo.
		///   </item>
		///   <item>
		///     Se crea el directorio de destino si no existe.
		///   </item>
		///   <item>
		///     La ruta devuelta es relativa a <c>wwwroot</c>, apropiada para usar en la web.
		///   </item>
		/// </list>
		/// </remarks>
		private async Task<string> GuardarImagenAsync(IFormFile archivo)
		{
			if (archivo == null || archivo.Length == 0)
				throw new InvalidOperationException("Archivo vacío o inexistente.");

			var permitidos = new[] { "image/jpeg", "image/png", "image/webp" };
			if (string.IsNullOrWhiteSpace(archivo.ContentType) || !permitidos.Contains(archivo.ContentType.ToLower()))
				throw new InvalidOperationException("Formato de imagen no permitido.");

			// ▲ Usamos SIEMPRE /img/Mascotas para URL y carpeta física
			var uploadsRel = "/img/Mascotas";
			var uploadsAbs = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "Mascotas");
			Directory.CreateDirectory(uploadsAbs);

			var nombre = $"{Guid.NewGuid():N}{Path.GetExtension(archivo.FileName).ToLower()}";
			var rutaAbs = Path.Combine(uploadsAbs, nombre);

			using (var stream = System.IO.File.Create(rutaAbs))
				await archivo.CopyToAsync(stream);

			return $"{uploadsRel}/{nombre}".Replace("\\", "/");
		}
	}
}
