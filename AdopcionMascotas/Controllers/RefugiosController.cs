// Controllers/RefugiosController.cs
using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels;
using AdopcionMascotas.Repositorios;
using AdopcionMascotas.Repositorios.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers
{
	/// <summary>
	/// Controlador de backoffice para administrar el catálogo de <see cref="Refugio"/>.
	/// Expone acciones CRUD, cambio de estado y detalle con soporte de búsqueda/paginación.
	/// </summary>
	/// <remarks>
	/// <para>Seguridad:</para>
	/// <list type="bullet">
	/// <item><description>Restringido a roles <c>ADMINISTRADOR</c> y <c>Refugio</c> mediante <see cref="AuthorizeAttribute"/>.</description></item>
	/// <item><description>Además, cada acción valida permisos por ruta con <see cref="FiltroPermisoRutaAtribute"/> o <see cref="ProtegidoConPermisoAttribute"/>.</description></item>
	/// </list>
	/// <para>Archivos:</para>
	/// <para>La carga de logo escribe bajo <c>wwwroot/img/Refugios</c>. Sustituye por tu servicio de archivos cuando corresponda.</para>
	/// </remarks>
	[Authorize(Roles = "ADMINISTRADOR,REFUGIO")]
	[Route("refugios")]
	public class RefugiosController : BaseController
	{
		private readonly IRepositorioRefugio _repo;
		private readonly ILogger<RefugiosController> _logger;

		/// <summary>
		/// Inicializa el controlador de Refugios.
		/// </summary>
		/// <param name="repo">Repositorio de refugios.</param>
		/// <param name="repositorioConfiguracion">Repositorio de configuración para <see cref="BaseController"/>.</param>
		/// <param name="repositorioUsuario">Repositorio de usuarios para <see cref="BaseController"/>.</param>
		/// <param name="logger">Logger del controlador.</param>
		public RefugiosController(
			IRepositorioRefugio repo,
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioUsuario repositorioUsuario,
			ILogger<RefugiosController> logger) : base(repositorioConfiguracion, repositorioUsuario)
		{
			_repo = repo;
			_logger = logger;
		}

		/// <summary>
		/// Muestra el listado de refugios con búsqueda y paginación.
		/// </summary>
		/// <param name="filtro">Criterios de búsqueda: texto libre, estado, página y tamaño página.</param>
		/// <returns>Vista con el modelo <see cref="RefugioBuscarViewModel"/> poblado.</returns>
		/// <remarks>
		/// GET <c>/refugios</c>
		/// </remarks>
		[HttpGet("")]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Index([FromQuery] RefugioBuscarViewModel filtro)
		{
			// Consulta paginada al repositorio (Dapper/SQL).
			var (items, total) = await _repo.BuscarPaginadoAsync(filtro.Q, filtro.Estado, filtro.Pagina, filtro.TamanoPagina);
			filtro.Items = items;
			filtro.Total = total;
			return View(filtro);
		}

		/// <summary>
		/// Devuelve el formulario de creación de refugio.
		/// </summary>
		/// <returns>Vista con <see cref="RefugioFormularioViewModel"/> inicializado.</returns>
		/// <remarks>
		/// GET <c>/refugios/crear</c>
		/// </remarks>
		[HttpGet("crear")]
		[FiltroPermisoRutaAtribute]
		public IActionResult Crear()
		{
			// Estado por defecto: ACTIVO (puedes ajustar en tu lógica de negocio).
			var vm = new RefugioFormularioViewModel { Estado = "ACTIVO" };
			return View(vm);
		}

		/// <summary>
		/// Procesa la creación de un refugio.
		/// </summary>
		/// <param name="vm">Datos del formulario del refugio.</param>
		/// <returns>Redirección a Detalle si todo ok; de lo contrario re-muestra la vista con errores.</returns>
		/// <remarks>
		/// POST <c>/refugios/crear</c>
		/// </remarks>
		[HttpPost("crear")]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Crear(RefugioFormularioViewModel vm)
		{
			// Validaciones de unicidad de nombre/email a nivel aplicación (refuerza con índices únicos en BD).
			if (await _repo.ExisteNombreAsync(vm.Nombre))
				ModelState.AddModelError(nameof(vm.Nombre), "Ya existe un refugio con este nombre.");

			if (!string.IsNullOrWhiteSpace(vm.Email) && await _repo.ExisteEmailAsync(vm.Email))
				ModelState.AddModelError(nameof(vm.Email), "Ya existe un refugio con este email.");

			if (!ModelState.IsValid) return View(vm);

			// Manejo de logo: guarda archivo en wwwroot/img/Refugios
			// Sugerencia: encapsular en un servicio de archivos (validar tipo, tamaño y sanitizar nombre).
			string? logoRuta = vm.LogoRuta;
			if (vm.LogoArchivo is not null && vm.LogoArchivo.Length > 0)
			{
				var fileName = $"refugio_{Guid.NewGuid():N}{Path.GetExtension(vm.LogoArchivo.FileName)}";
				var savePath = Path.Combine("wwwroot", "img", "Refugios", fileName);
				Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);
				using var fs = new FileStream(savePath, FileMode.Create);
				await vm.LogoArchivo.CopyToAsync(fs);
				logoRuta = $"/img/Refugios/{fileName}";
			}

			// Mapeo ViewModel -> Entidad
			var entidad = new Refugio
			{
				Nombre = vm.Nombre,
				AliasPublico = vm.AliasPublico,
				Descripcion = vm.Descripcion,
				Telefono = vm.Telefono,
				Email = vm.Email,
				SitioWeb = vm.SitioWeb,
				Direccion = vm.Direccion,
				Departamento = vm.Departamento,
				Municipio = vm.Municipio,
				CapacidadAnimal = vm.CapacidadAnimal,
				Estado = vm.Estado,
				LogoRuta = logoRuta,
				FacebookUrl = vm.FacebookUrl,
				InstagramUrl = vm.InstagramUrl,
				Whatsapp = vm.Whatsapp,
				UsuarioCrea = User.Identity?.Name ?? "sistema"
			};

			var newId = await _repo.CrearAsync(entidad);
			TempData["Success"] = "Refugio creado correctamente.";
			return RedirectToAction(nameof(Detalle), new { id = newId });
		}

		/// <summary>
		/// Devuelve el formulario de edición de un refugio.
		/// </summary>
		/// <param name="id">Identificador del refugio.</param>
		/// <returns>Vista de edición con datos cargados o 404 si no existe/está eliminado.</returns>
		/// <remarks>
		/// GET <c>/refugios/editar/{id}</c>
		/// </remarks>
		[HttpGet("editar/{id:int}")]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Editar(int id)
		{
			var e = await _repo.ObtenerPorIdAsync(id);
			if (e == null || e.Eliminado) return NotFound();

			// Mapeo Entidad -> ViewModel para la edición
			var vm = new RefugioFormularioViewModel
			{
				Id = e.Id,
				Nombre = e.Nombre,
				AliasPublico = e.AliasPublico,
				Descripcion = e.Descripcion,
				Telefono = e.Telefono,
				Email = e.Email,
				SitioWeb = e.SitioWeb,
				Direccion = e.Direccion,
				Departamento = e.Departamento,
				Municipio = e.Municipio,
				CapacidadAnimal = e.CapacidadAnimal,
				Estado = e.Estado,
				LogoRuta = e.LogoRuta,
				FacebookUrl = e.FacebookUrl,
				InstagramUrl = e.InstagramUrl,
				Whatsapp = e.Whatsapp
			};
			return View(vm);
		}

		/// <summary>
		/// Procesa la actualización de un refugio.
		/// </summary>
		/// <param name="id">Identificador en ruta (debe coincidir con el del modelo).</param>
		/// <param name="vm">Datos del formulario editado.</param>
		/// <returns>Redirección a Detalle si ok; de lo contrario re-muestra la vista con errores.</returns>
		/// <remarks>
		/// POST <c>/refugios/editar/{id}</c>
		/// </remarks>
		[HttpPost("editar/{id:int}")]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Editar(int id, RefugioFormularioViewModel vm)
		{
			if (id != vm.Id) return BadRequest();

			// Validaciones de unicidad excluyendo el propio registro.
			if (await _repo.ExisteNombreAsync(vm.Nombre, id))
				ModelState.AddModelError(nameof(vm.Nombre), "Ya existe un refugio con este nombre.");

			if (!string.IsNullOrWhiteSpace(vm.Email) && await _repo.ExisteEmailAsync(vm.Email, id))
				ModelState.AddModelError(nameof(vm.Email), "Ya existe un refugio con este email.");

			if (!ModelState.IsValid) return View(vm);

			// Manejo (opcional) de nuevo logo en edición.
			string? logoRuta = vm.LogoRuta;
			if (vm.LogoArchivo is not null && vm.LogoArchivo.Length > 0)
			{
				var fileName = $"refugio_{Guid.NewGuid():N}{Path.GetExtension(vm.LogoArchivo.FileName)}";
				var savePath = Path.Combine("wwwroot", "img", "Refugios", fileName);
				Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);
				using var fs = new FileStream(savePath, FileMode.Create);
				await vm.LogoArchivo.CopyToAsync(fs);
				logoRuta = $"/img/Refugios/{fileName}";
			}

			// Mapeo ViewModel -> Entidad
			var entidad = new Refugio
			{
				Id = id,
				Nombre = vm.Nombre,
				AliasPublico = vm.AliasPublico,
				Descripcion = vm.Descripcion,
				Telefono = vm.Telefono,
				Email = vm.Email,
				SitioWeb = vm.SitioWeb,
				Direccion = vm.Direccion,
				Departamento = vm.Departamento,
				Municipio = vm.Municipio,
				CapacidadAnimal = vm.CapacidadAnimal,
				Estado = vm.Estado,
				LogoRuta = logoRuta,
				FacebookUrl = vm.FacebookUrl,
				InstagramUrl = vm.InstagramUrl,
				Whatsapp = vm.Whatsapp,
				UsuarioModifica = User.Identity?.Name ?? "sistema"
			};

			var ok = await _repo.ActualizarAsync(entidad);
			if (!ok)
			{
				TempData["Error"] = "No se pudo actualizar el refugio.";
				return View(vm);
			}
			TempData["Success"] = "Refugio actualizado correctamente.";
			return RedirectToAction(nameof(Detalle), new { id });
		}

		/// <summary>
		/// Muestra el detalle de un refugio.
		/// </summary>
		/// <param name="id">Identificador del refugio.</param>
		/// <returns>Vista de detalle o 404 si no existe/está eliminado.</returns>
		/// <remarks>
		/// GET <c>/refugios/detalle/{id}</c>
		/// </remarks>
		[HttpGet("detalle/{id:int}")]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Detalle(int id)
		{
			var e = await _repo.ObtenerPorIdAsync(id);
			if (e == null || e.Eliminado) return NotFound();
			return View(e);
		}

		/// <summary>
		/// Cambia el estado lógico de un refugio (por ejemplo: ACTIVO/INACTIVO).
		/// </summary>
		/// <param name="id">Identificador del refugio.</param>
		/// <param name="estado">Nuevo estado a aplicar.</param>
		/// <returns>Redirección a <see cref="Detalle(int)"/> con mensaje de resultado.</returns>
		/// <remarks>
		/// POST <c>/refugios/cambiar-estado/{id}?estado=INACTIVO</c>
		/// </remarks>
		[HttpPost("cambiar-estado/{id:int}")]
		[ProtegidoConPermiso]
		public async Task<IActionResult> CambiarEstado(int id, [FromQuery] string estado)
		{
			var ok = await _repo.CambiarEstadoAsync(id, estado, User.Identity?.Name ?? "sistema");
			TempData[ok ? "Success" : "Error"] = ok ? "Estado actualizado." : "No se pudo actualizar el estado.";
			return RedirectToAction(nameof(Detalle), new { id });
		}

		/// <summary>
		/// Realiza eliminación lógica (soft delete) de un refugio.
		/// </summary>
		/// <param name="id">Identificador del refugio.</param>
		/// <returns>Redirección a <see cref="Index(RefugioBuscarViewModel)"/> con mensaje de resultado.</returns>
		/// <remarks>
		/// POST <c>/refugios/eliminar/{id}</c>
		/// </remarks>
		[HttpPost("eliminar/{id:int}")]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Eliminar(int id)
		{
			var ok = await _repo.EliminarLogicoAsync(id, User.Identity?.Name ?? "sistema");
			TempData[ok ? "Success" : "Error"] = ok ? "Refugio eliminado." : "No se pudo eliminar.";
			return RedirectToAction(nameof(Index));
		}
	}
}
