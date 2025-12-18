using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad;
using AdopcionMascotas.Models.ViewModels.Seguridad;
using AdopcionMascotas.Servicios.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdopcionMascotas.Controllers.Seguridad
{
	/// <summary>
	/// Controlador responsable de la gestión de rutas protegidas en el sistema.
	/// Permite visualizar, crear, editar, eliminar y sincronizar rutas con sus respectivos permisos requeridos.
	/// </summary>
	/// <remarks>
	/// Este controlador se utiliza como parte del módulo de seguridad para mapear rutas del sistema con permisos definidos,
	/// permitiendo un control de acceso granular a cada acción del sistema.
	/// </remarks>
	/// <dependencies>
	/// - <see cref="IRepositorioRutaPermiso"/>: Proporciona acceso a la base de datos para operaciones relacionadas con rutas.
	/// - <see cref="IRepositorioPermiso"/>: Permite obtener la lista de permisos disponibles.
	/// - <see cref="RutaPermisoService"/>: Servicio encargado de sincronizar automáticamente las rutas del sistema con la base de datos.
	/// - <see cref="Microsoft.Extensions.Logging.ILogger{RutaPermisoController}"/>: Registro de errores e información para trazabilidad.
	/// </dependencies>
	[Authorize]
	public class RutaPermisoController : BaseController
	{
		private readonly IRepositorioRutaPermiso repositorioRutaPermiso;
		private readonly IRepositorioPermiso repositorioPermiso;
		private readonly RutaPermisoService rutaPermisoService;
		private readonly ILogger<RutaPermisoController> logger;

		public RutaPermisoController(
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioUsuario repositorioUsuario,
			IRepositorioRutaPermiso repositorioRutaPermiso,
			IRepositorioPermiso repositorioPermiso,
			RutaPermisoService rutaPermisoService,
			ILogger<RutaPermisoController> logger) : base(repositorioConfiguracion, repositorioUsuario)
		{
			this.repositorioRutaPermiso = repositorioRutaPermiso;
			this.repositorioPermiso = repositorioPermiso;
			this.rutaPermisoService = rutaPermisoService;
			this.logger = logger;
		}

		/// <summary>
		/// Muestra la lista de rutas protegidas actualmente registradas en el sistema,
		/// junto con los permisos disponibles para su asignación.
		/// </summary>
		/// <returns>Vista con la lista de rutas protegidas y opciones de filtrado.</returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Index()
		{
			try
			{
				// 1. Obtener todas las rutas protegidas desde la base de datos
				var rutas = await repositorioRutaPermiso.Listar();

				// 2. Obtener todos los permisos disponibles para asignación
				var permisos = await repositorioPermiso.Listar();

				// 3. Crear el ViewModel y ordenar las rutas por Controlador y Acción
				var modelo = new RutaPermisoIndexViewModel
				{
					Rutas = rutas
						.OrderBy(r => r.Controlador.ToLowerInvariant()) // Ordenar alfabéticamente por controlador
						.ThenBy(r => r.Accion.ToLowerInvariant())       // Luego por acción
						.Select(r => new RutaPermisoViewModel
						{
							Id = r.Id,
							Controlador = r.Controlador,
							Accion = r.Accion,
							PermisoRequerido = r.PermisoRequerido
						}).ToList(),

					// 4. Preparar la lista de permisos disponibles para el combo en la vista
					PermisosDisponibles = permisos
						.Select(p => new SelectListItem
						{
							Value = p.Nombre,
							Text = p.Nombre + (string.IsNullOrEmpty(p.Descripcion) ? "" : $" - {p.Descripcion}")
						}).ToList()
				};

				return View(modelo);
			}
			catch (Exception ex)
			{
				// Registro de errores para trazabilidad y diagnóstico
				logger.LogError(ex, "Error al cargar rutas protegidas");

				// Mostrar mensaje amigable al usuario
				TempData["Error"] = "Ocurrió un error al cargar las rutas protegidas.";

				// Retornar vista vacía para evitar interrupción del flujo
				return View(new RutaPermisoIndexViewModel());
			}
		}

		/// <summary>
		/// Muestra el formulario para registrar una nueva ruta protegida en el sistema.
		/// </summary>
		/// <returns>Vista con el formulario de creación de ruta.</returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Crear()
		{
			var permisos = await repositorioPermiso.Listar();
			return View(new RutaPermisoViewModel
			{
				PermisosDisponibles = permisos.Select(p => new SelectListItem(p.Nombre, p.Nombre)).ToList()
			});
		}

		/// <summary>
		/// Procesa el formulario de creación de una nueva ruta protegida.
		/// </summary>
		/// <param name="ruta">Objeto con los datos de la ruta a registrar.</param>
		/// <returns>Redirección a la vista Index o recarga del formulario en caso de error.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Crear(RutaPermiso ruta)
		{
			if (!ModelState.IsValid)
			{
				TempData["Error"] = "Datos incompletos.";
				return RedirectToAction("Crear");
			}

			ruta.CreadoPor = User.Identity?.Name ?? "Sistema";

			try
			{
				await repositorioRutaPermiso.Crear(ruta);
				TempData["Success"] = "Ruta protegida registrada.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al crear ruta protegida");
				TempData["Error"] = "Ocurrió un error.";
				return RedirectToAction("Crear");
			}
		}

		/// <summary>
		/// Muestra el formulario para editar una ruta protegida existente.
		/// </summary>
		/// <param name="id">ID de la ruta protegida a editar.</param>
		/// <returns>Vista con los datos actuales de la ruta o error 404 si no se encuentra.</returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Editar(int id)
		{
			var modelo = await repositorioRutaPermiso.ObtenerPorId(id);
			if (modelo == null)
				return NotFound();

			var permisos = await repositorioPermiso.Listar();
			modelo.PermisosDisponibles = permisos.Select(p => new SelectListItem(p.Nombre, p.Nombre)).ToList();
			return View(modelo);
		}

		/// <summary>
		/// Procesa el formulario de edición de una ruta protegida.
		/// </summary>
		/// <param name="modelo">Modelo con los nuevos valores de la ruta.</param>
		/// <returns>Redirección a Index si es exitoso; vista de edición con errores en caso contrario.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Editar(RutaPermisoViewModel modelo)
		{
			if (!ModelState.IsValid)
			{
				TempData["Error"] = "Datos incompletos.";
				return RedirectToAction("Editar", new { id = modelo.Id });
			}

			try
			{
				await repositorioRutaPermiso.Actualizar(modelo);
				TempData["Success"] = "Ruta protegida actualizada.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al actualizar ruta protegida");
				TempData["Error"] = "Error al guardar cambios.";
				return RedirectToAction("Editar", new { id = modelo.Id });
			}
		}

		/// <summary>
		/// Elimina una ruta protegida según su identificador.
		/// </summary>
		/// <param name="id">ID de la ruta a eliminar.</param>
		/// <returns>Redirección a la vista Index con mensaje de éxito o error.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Eliminar(int id)
		{
			try
			{
				await repositorioRutaPermiso.Eliminar(id);
				TempData["Success"] = "Ruta eliminada correctamente.";
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al eliminar ruta protegida");
				TempData["Error"] = "Error al eliminar.";
			}

			return RedirectToAction("Index");
		}

		/// <summary>
		/// Sincroniza las rutas públicas del sistema con la base de datos.
		/// Agrega automáticamente aquellas rutas que aún no están registradas como protegidas.
		/// </summary>
		/// <returns>Redirección a la vista Index con mensaje de estado.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Sincronizar()
		{
			try
			{
				await rutaPermisoService.SincronizarRutasAsync();
				TempData["Success"] = "Rutas sincronizadas correctamente.";
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al sincronizar rutas");
				TempData["Error"] = "Ocurrió un error al sincronizar las rutas.";
			}

			return RedirectToAction("Index");
		}

		/// <summary>
		/// Guarda los permisos asignados a múltiples rutas protegidas en una sola operación.
		/// </summary>
		/// <param name="rutas">Lista de rutas con sus permisos actualizados.</param>
		/// <returns>Redirección a la vista Index con mensaje de éxito o error.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> GuardarPermisos(List<RutaPermisoViewModel> rutas)
		{
			if (rutas == null || !rutas.Any())
			{
				TempData["Error"] = "No se recibieron rutas para actualizar.";
				return RedirectToAction("Index");
			}

			try
			{
				foreach (var ruta in rutas)
				{
					await repositorioRutaPermiso.ActualizarPermiso((int)ruta.Id, ruta.PermisoRequerido);
				}

				TempData["Success"] = "Permisos actualizados correctamente.";
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al guardar permisos de rutas");
				TempData["Error"] = "Ocurrió un error al guardar los permisos.";
			}

			return RedirectToAction("Index");
		}
	}
}
