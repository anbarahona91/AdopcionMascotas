using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels;
using AdopcionMascotas.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers;

/// <summary>
/// Controlador para Historias de Éxito: páginas públicas (listado/detalle/compartir)
/// y backoffice (gestión editorial: crear/editar/publicar/rechazar/eliminar).
/// </summary>
/// <remarks>
/// <para>Lecturas públicas consumen <c>VW_HISTORIA_PUBLICA</c>; backoffice opera sobre <c>HISTORIA_EXITO</c>.</para>
/// <para>Seguridad:</para>
/// <list type="bullet">
/// <item><description>Rutas públicas marcadas con <see cref="AllowAnonymousAttribute"/>.</description></item>
/// <item><description>Rutas administrativas con <see cref="AuthorizeAttribute"/> (roles) y filtros de permiso por ruta.</description></item>
/// </list>
/// </remarks>
public class HistoriasController : BaseController
{
	private readonly IRepositorioHistoriaExito _repo;
	private readonly ILogger<HistoriasController> _logger;
	private readonly IWebHostEnvironment _env;
	private readonly IRepositorioUsuario _repoUsuario;

	/// <summary>
	/// Crea el controlador de Historias de Éxito.
	/// </summary>
	public HistoriasController(
		IRepositorioHistoriaExito repo,
		ILogger<HistoriasController> logger,
		IWebHostEnvironment env,
		IRepositorioConfiguracion repositorioConfiguracion,
		IRepositorioUsuario repoUsuario) : base(repositorioConfiguracion, repoUsuario)
	{
		_repo = repo;
		_logger = logger;
		_env = env;
		_repoUsuario = repoUsuario;
	}

	// -------------------------------
	// Público
	// -------------------------------

	/// <summary>
	/// Formulario público para compartir una historia (queda en estado PENDIENTE).
	/// </summary>
	[HttpGet("/historias/compartir")]
	[AllowAnonymous]
	public IActionResult Compartir() => View("Compartir", new HistoriaFormularioViewModel());

	/// <summary>
	/// Recibe el formulario público de compartir historia.
	/// Sube imágenes (si hay), genera slug y crea el registro en estado PENDIENTE.
	/// </summary>
	[HttpPost("/historias/compartir")]
	[ValidateAntiForgeryToken]
	[AllowAnonymous]
	public async Task<IActionResult> Compartir(HistoriaFormularioViewModel vm)
	{
		_logger.LogInformation("POST Compartir recibido para {Nombre}", vm?.NombreMascota);

		if (!ModelState.IsValid) return View("Compartir", vm);

		if (!ModelState.IsValid)
		{
			_logger.LogWarning("ModelState inválido: {Errores}",
				string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
			return View("Compartir", vm);
		}

		// Subida de imágenes (opcional, validada en helper)
		vm.FotoAntesRuta = await GuardarImagenAsync(vm.FotoAntes);
		vm.FotoDespuesRuta = await GuardarImagenAsync(vm.FotoDespues);

		var entidad = new HistoriaExito
		{
			NombreMascota = vm.NombreMascota,
			Especie = vm.Especie,
			AdoptanteNombre = vm.AdoptanteNombre,
			Resumen = vm.Resumen,
			RelatoHtml = vm.RelatoHtml,
			FechaAdopcion = vm.FechaAdopcion,
			FotoAntesRuta = vm.FotoAntesRuta,
			FotoDespuesRuta = vm.FotoDespuesRuta,
			Estado = "PENDIENTE",
			Slug = GenerarSlug(vm.Slug, vm.NombreMascota),
			CreadoPor = User?.Identity?.Name
		};

		try
		{
			var id = await _repo.CrearAsync(entidad);
			TempData["Ok"] = "¡Gracias! Tu historia quedó pendiente de aprobación.";
			return RedirectToAction("Historia", "Public");
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error al crear historia");
			TempData["Error"] = "No pudimos guardar tu historia. Intenta nuevamente.";
			return View("Compartir", vm);
		}

	}

	// -------------------------------
	// Backoffice
	// -------------------------------

	/// <summary>
	/// Lista, filtra y pagina historias de éxito para el backoffice.
	/// </summary>
	/// <param name="q">
	/// Texto de búsqueda (nombre de la mascota, adoptante o resumen).
	/// </param>
	/// <param name="estado">
	/// Estado editorial a filtrar: BORRADOR, PENDIENTE, PUBLICADA, RECHAZADA.
	/// Si se omite, se muestran todos los estados.
	/// </param>
	/// <param name="pagina">
	/// Número de página (1-based). Por defecto 1.
	/// </param>
	/// <param name="tamanoPagina">
	/// Tamaño de página (registros por página). Por defecto 20.
	/// </param>
	/// <returns>
	/// Vista de listado del backoffice con la colección de <see cref="HistoriaExito"/>.
	/// </returns>
	/// <remarks>
	/// Ruta: <c>GET /admin/historias</c>.<br/>
	/// La vista se resuelve explícitamente en <c>~/Views/Historias/BackofficeIndex.cshtml</c>
	/// para evitar depender de subcarpetas tipo "Admin".
	/// </remarks>
	[HttpGet]
	[Authorize(Roles = "ADMINISTRADOR,REFUGIO")]
	public async Task<IActionResult> Index(string? q, string? estado, int pagina = 1, int tamanoPagina = 20)
	{
		var (items, total) = await _repo.BuscarAdminAsync(q, estado, pagina, tamanoPagina);
		ViewBag.Total = total; ViewBag.Q = q; ViewBag.Estado = estado;
		ViewBag.Pagina = pagina; ViewBag.TamanoPagina = tamanoPagina;

		// Usa una vista sencilla en Views/Historias/BackofficeIndex.cshtml
		return View("~/Views/Historias/Index.cshtml", items);
	}

	/// <summary>
	/// Formulario de creación (backoffice).
	/// </summary>
	[HttpGet]
	[Authorize(Roles = "ADMINISTRADOR,REFUGIO")]
	public IActionResult Crear() => View("~/Views/Historias/Editar.cshtml",
											   new HistoriaFormularioViewModel { Estado = "BORRADOR" });

	/// <summary>
	/// Crea una historia desde backoffice. Sube imágenes y genera slug.
	/// </summary>
	[HttpPost]
	[ValidateAntiForgeryToken]
	[Authorize(Roles = "ADMINISTRADOR,REFUGIO")]
	public async Task<IActionResult> Crear(HistoriaFormularioViewModel vm)
	{
		if (!ModelState.IsValid) return View("~/Views/Historias/Editar.cshtml", vm);

		vm.FotoAntesRuta = await GuardarImagenAsync(vm.FotoAntes);
		vm.FotoDespuesRuta = await GuardarImagenAsync(vm.FotoDespues);

		var e = new HistoriaExito
		{
			NombreMascota = vm.NombreMascota,
			Especie = vm.Especie,
			AdoptanteNombre = vm.AdoptanteNombre,
			Resumen = vm.Resumen,
			RelatoHtml = vm.RelatoHtml,
			FechaAdopcion = vm.FechaAdopcion,
			FotoAntesRuta = vm.FotoAntesRuta,
			FotoDespuesRuta = vm.FotoDespuesRuta,
			Estado = vm.Estado,
			Slug = GenerarSlug(vm.Slug, vm.NombreMascota),
			CreadoPor = User?.Identity?.Name
		};
		var id = await _repo.CrearAsync(e);
		TempData["Ok"] = "Historia creada.";
		return RedirectToAction(nameof(Editar), new { id });
	}

	/// <summary>
	/// Carga la historia a editar (backoffice).
	/// </summary>
	[HttpGet]
	[Authorize(Roles = "ADMINISTRADOR,REFUGIO")]
	public async Task<IActionResult> Editar(int id)
	{
		var e = await _repo.ObtenerPorIdAsync(id);
		if (e == null) return NotFound();

		var vm = new HistoriaFormularioViewModel
		{
			Id = e.Id,
			NombreMascota = e.NombreMascota,
			Especie = e.Especie,
			AdoptanteNombre = e.AdoptanteNombre,
			Resumen = e.Resumen,
			RelatoHtml = e.RelatoHtml,
			FechaAdopcion = e.FechaAdopcion,
			FotoAntesRuta = e.FotoAntesRuta,
			FotoDespuesRuta = e.FotoDespuesRuta,
			Estado = e.Estado,
			Slug = e.Slug
		};
		return View("~/Views/Historias/Editar.cshtml", vm);
	}

	/// <summary>
	/// Actualiza la historia (backoffice). Reemplaza imágenes si se suben nuevas.
	/// </summary>
	[HttpPost]
	[ValidateAntiForgeryToken]
	[Authorize(Roles = "ADMINISTRADOR,REFUGIO")]
	public async Task<IActionResult> Editar(int id, HistoriaFormularioViewModel vm)
	{
		if (!ModelState.IsValid) return View("~/Views/Historias/Editar.cshtml", vm);

		var nuevaAntes = await GuardarImagenAsync(vm.FotoAntes);
		var nuevaDespues = await GuardarImagenAsync(vm.FotoDespues);
		if (!string.IsNullOrWhiteSpace(nuevaAntes)) vm.FotoAntesRuta = nuevaAntes;
		if (!string.IsNullOrWhiteSpace(nuevaDespues)) vm.FotoDespuesRuta = nuevaDespues;

		var e = new HistoriaExito
		{
			Id = id,
			NombreMascota = vm.NombreMascota,
			Especie = vm.Especie,
			AdoptanteNombre = vm.AdoptanteNombre,
			Resumen = vm.Resumen,
			RelatoHtml = vm.RelatoHtml,
			FechaAdopcion = vm.FechaAdopcion,
			FotoAntesRuta = vm.FotoAntesRuta,
			FotoDespuesRuta = vm.FotoDespuesRuta,
			Slug = GenerarSlug(vm.Slug, vm.NombreMascota),
			ModificadoPor = User?.Identity?.Name
		};
		await _repo.ActualizarAsync(e);
		TempData["Ok"] = "Historia actualizada.";
		return RedirectToAction(nameof(Editar), new { id });
	}

	/// <summary>
	/// Cambia estado a PUBLICADA (publicación).
	/// </summary>
	[HttpPost]
	[ValidateAntiForgeryToken]
	[Authorize(Roles = "ADMINISTRADOR,REFUGIO")]
	public async Task<IActionResult> Aprobar(int id)
	{
		await _repo.CambiarEstadoAsync(id, "PUBLICADA", User?.Identity?.Name);
		TempData["Ok"] = "Historia publicada.";
		return RedirectToAction(nameof(Index));
	}

	/// <summary>
	/// Cambia estado a RECHAZADA.
	/// </summary>
	[HttpPost]
	[ValidateAntiForgeryToken]
	[Authorize(Roles = "ADMINISTRADOR,REFUGIO")]
	public async Task<IActionResult> Rechazar(int id)
	{
		await _repo.CambiarEstadoAsync(id, "RECHAZADA", User?.Identity?.Name);
		TempData["Ok"] = "Historia rechazada.";
		return RedirectToAction(nameof(Index));
	}

	/// <summary>
	/// Elimina lógicamente una historia (soft delete).
	/// </summary>
	[HttpPost]
	[ValidateAntiForgeryToken]
	[Authorize(Roles = "ADMINISTRADOR,REFUGIO")]
	public async Task<IActionResult> Eliminar(int id)
	{
		await _repo.EliminarLogicoAsync(id, User?.Identity?.Name);
		TempData["Ok"] = "Historia eliminada.";
		return RedirectToAction(nameof(Index));
	}

	// -------------------------------
	// Helpers
	// -------------------------------

	/// <summary>
	/// Guarda una imagen en <c>/wwwroot/img/historias</c> validando extensión y tamaño.
	/// Devuelve la ruta relativa web o <c>null</c> si no se guardó.
	/// </summary>
	/// <param name="file">Archivo subido.</param>
	private async Task<string?> GuardarImagenAsync(IFormFile? file)
	{
		try
		{
			if (file == null || file.Length == 0) return null;

			var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
			var permitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
			if (!permitidas.Contains(ext)) throw new InvalidOperationException("Formato de imagen no permitido.");
			if (file.Length > 4 * 1024 * 1024) throw new InvalidOperationException("La imagen supera 4 MB.");

			var folder = Path.Combine(_env.WebRootPath, "img", "historias");
			Directory.CreateDirectory(folder);

			var nombre = $"h_{Guid.NewGuid():N}{ext}";
			var rutaFisica = Path.Combine(folder, nombre);
			using (var fs = new FileStream(rutaFisica, FileMode.CreateNew))
				await file.CopyToAsync(fs);

			// Nota: asegúrate que el casing del folder en la URL coincida con el del disco (aquí usamos 'historias').
			return $"/img/historias/{nombre}";
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error guardando imagen de historia");
			return null;
		}
	}

	/// <summary>
	/// Genera un slug URL-safe a partir de un slug manual o del nombre.
	/// </summary>
	/// <param name="slugManual">Slug proporcionado (opcional).</param>
	/// <param name="nombre">Nombre base para generar slug si no hay manual.</param>
	/// <returns>Slug en minúsculas, sin acentos, alfanumérico con guiones.</returns>
	private static string GenerarSlug(string? slugManual, string nombre)
	{
		var baseTxt = string.IsNullOrWhiteSpace(slugManual) ? nombre : slugManual;
		baseTxt = baseTxt.ToLowerInvariant()
			.Replace('á', 'a').Replace('é', 'e').Replace('í', 'i').Replace('ó', 'o').Replace('ú', 'u').Replace('ñ', 'n');
		var s = new string(baseTxt.Where(c => char.IsLetterOrDigit(c) || c == ' ').ToArray()).Trim().Replace(' ', '-');
		return string.IsNullOrWhiteSpace(s) ? Guid.NewGuid().ToString("n").Substring(0, 8) : s;
	}
}
