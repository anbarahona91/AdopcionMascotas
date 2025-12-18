using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AdopcionMascotas.Controllers
{
	/// <summary>
	/// Controlador del sitio público (home, misión, ayuda, adopciones, contacto, historias).
	/// Renderiza páginas informativas y listados visibles sin autenticación.
	/// </summary>
	/// <remarks>
	/// Hereda de <see cref="BaseController"/> para compartir configuración y datos comunes (logo, permisos, etc.).
	/// Todas las acciones de este controlador son de acceso público (<see cref="AllowAnonymousAttribute"/>).
	/// </remarks>
	[AllowAnonymous]
	[Route("")]
	public class PublicController : BaseController
	{
		private readonly IRepositorioHistoriaExito _repoHistoria;
		private readonly IRepositorioMascota _repoMascota;
		private readonly ILogger<PublicController> _logger;

		/// <summary>
		/// Crea una nueva instancia del <see cref="PublicController"/>.
		/// </summary>
		/// <param name="repositorioConfiguracion">Repositorio de configuración general del sitio.</param>
		/// <param name="repositorioUsuario">Repositorio de usuarios (usado por <see cref="BaseController"/>).</param>
		/// <param name="repoMascota">Repositorio para consultar mascotas destacadas y disponibles en adopción.</param>
		/// <param name="logger">Logger para trazabilidad y diagnóstico.</param>
		/// <exception cref="ArgumentNullException">Se lanza si algún parámetro requerido es nulo.</exception>
		public PublicController(
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioUsuario repositorioUsuario,
			IRepositorioHistoriaExito repoHistoria,
			IRepositorioMascota repoMascota,
			ILogger<PublicController> logger)
			: base(repositorioConfiguracion, repositorioUsuario)
		{
			_repoHistoria = repoHistoria ?? throw new ArgumentNullException(nameof(repoHistoria)); ;
			_repoMascota = repoMascota ?? throw new ArgumentNullException(nameof(repoMascota));
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		/// <summary>
		/// Página de inicio del sitio público.
		/// </summary>
		/// <returns>
		/// Vista <c>Index</c> con un <see cref="PublicHomeViewModel"/> que contiene una lista de mascotas destacadas.
		/// </returns>
		/// <remarks>
		/// Intenta obtener hasta 4 mascotas destacadas mediante <see cref="IRepositorioMascota.ObtenerDestacadasAsync"/>.
		/// En caso de error, devuelve la vista con una lista vacía (fallback seguro) y registra en logs.
		/// </remarks>
		[HttpGet("")]
		[HttpGet("inicio")]
		public async Task<IActionResult> Index()
		{
			try
			{
				var mascotas = await _repoMascota.ObtenerDestacadasAsync(top: 4)
							   ?? new List<MascotaDestacadaDto>();

				var vm = new PublicHomeViewModel
				{
					MascotasDestacadas = mascotas
				};

				return View(vm);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error cargando la página pública.");
				// Fallback seguro sin romper la navegación
				return View(new PublicHomeViewModel
				{
					MascotasDestacadas = new List<MascotaDestacadaDto>()
				});
			}
		}

		/// <summary>
		/// Página pública con la misión del proyecto.
		/// </summary>
		/// <returns>Vista <c>Mision</c>.</returns>
		[HttpGet("mision")]
		public IActionResult Mision() => View();

		/// <summary>
		/// Página pública con formas de colaborar (donaciones en especie, difusión, etc.).
		/// </summary>
		/// <returns>Vista <c>ComoAyudar</c>.</returns>
		[HttpGet("como-ayudar")]
		public IActionResult ComoAyudar() => View();

		/// <summary>
		/// Listado público de mascotas disponibles para adopción.
		/// </summary>
		/// <returns>
		/// Vista <c>Adopta</c> con una colección de <see cref="MascotaDestacadaDto"/>.
		/// </returns>
		/// <remarks>
		/// Reutiliza el repositorio para obtener el listado completo mediante
		/// <see cref="IRepositorioMascota.ObtenerListadoAdopcionAsync"/>.
		/// Devuelve lista vacía si no hay resultados.
		/// </remarks>
		[HttpGet("adopta")]
		public async Task<IActionResult> Adopta()
		{
			var mascotas = await _repoMascota.ObtenerListadoAdopcionAsync()
						   ?? new List<MascotaDestacadaDto>();

			return View(mascotas);
		}

		/// <summary>
		/// Página pública para donaciones.
		/// </summary>
		/// <returns>Vista <c>Donar</c>.</returns>
		[HttpGet("donar")]
		public IActionResult Donar() => View();

		/// <summary>
		/// Página pública con información sobre voluntariado.
		/// </summary>
		/// <returns>Vista <c>Voluntariado</c>.</returns>
		[HttpGet("voluntariados")]
		public IActionResult Voluntariado() => View();

		/// <summary>
		/// Página pública con historias de adopciones y casos de éxito.
		/// </summary>
		/// <returns>Vista <c>Historias</c>.</returns>
		[HttpGet("historia")]
		public async Task<IActionResult> Historia()
		{
			var (items, total) = await _repoHistoria.BuscarPublicoAsync(
				q: null, especie: null, anio: null, pagina: 1, tamPagina: 50); // OJO: tamanoPagina

			ViewBag.Anios = items.Where(x => x.Anio.HasValue)
								 .Select(x => x.Anio!.Value)
								 .Distinct()
								 .OrderByDescending(x => x)
								 .ToList();

			return View("~/Views/Public/Historia.cshtml", items);
		}

		[HttpGet("historias/{id:int}")]
		public async Task<IActionResult> HistoriaDetallePorId(int id)
		{
			var dto = await _repoHistoria.ObtenerPublicoPorIdOSlugAsync(id, null);
			if (dto is null) return NotFound();
			return View("~/Views/Historias/Detalle.cshtml", dto); // o tu ruta si la pusiste en /Views/Public/...
		}

		[HttpGet("historias/{slug}")]
		public async Task<IActionResult> HistoriaDetallePorSlug(string slug)
		{
			var dto = await _repoHistoria.ObtenerPublicoPorIdOSlugAsync(null, slug);
			if (dto is null) return NotFound();
			return View("~/Views/Historias/Detalle.cshtml", dto);
		}

		/// <summary>
		/// Página pública de contacto (formulario o información de contacto).
		/// </summary>
		/// <returns>Vista <c>Contacto</c>.</returns>
		[HttpGet("contacto")]
		public IActionResult Contacto() => View();

		/// <summary>
		/// Detalle público con slug amigable. Hace redirect 301 si el slug no coincide con el actual.
		/// </summary>
		/// <param name="id">Id de la mascota.</param>
		/// <param name="slug">Slug esperado (derivado del nombre).</param>
		[HttpGet("adopta/detalle/{id:int}/{slug?}")]
		[ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> DetalleMascota(int id, string? slug)
		{
			var vm = await _repoMascota.ObtenerDetallePublicoAsync(id);
			if (vm == null)
				return NotFound();

			// Redirección canonical si el slug no coincide
			if (!string.IsNullOrWhiteSpace(vm.Slug) && !string.Equals(slug, vm.Slug, StringComparison.OrdinalIgnoreCase))
				return RedirectToRoute(new { id, slug = vm.Slug });

			ViewData["Title"] = $"{vm.Nombre} en adopción | {vm.Especie} • {vm.EdadTexto}";
			return View("DetalleMascota", vm);
		}

	}
}
