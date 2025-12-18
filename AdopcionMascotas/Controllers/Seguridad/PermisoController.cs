using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad.AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels.Seguridad;
using AdopcionMascotas.Servicios.Seguridad;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers.Seguridad
{
	/// <summary>
	/// Controlador responsable de la gestión de permisos en el sistema.
	/// Permite realizar operaciones de creación, edición, listado y búsqueda de permisos,
	/// así como gestionar su estado y validaciones relacionadas.
	/// </summary>
	/// <remarks>
	/// Este controlador depende de los siguientes servicios:
	/// - <see cref="IRepositorioPermiso"/>: Para operaciones de acceso y manipulación de datos de permisos.
	/// - <see cref="ILogger"/>: Para el registro de eventos e incidencias.
	/// Hereda de <see cref="BaseController"/> para acceder a parámetros de configuración global del sistema.
	/// </remarks>
	public class PermisoController : BaseController
	{
		private readonly IRepositorioPermiso repositorioPermiso;
		private readonly GeneradorPermisosService generadorPermisosService;
		private readonly ILogger<PermisoController> logger;

		public PermisoController(
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioPermiso repositorioPermiso,
			IRepositorioUsuario repositorioUsuario,
			GeneradorPermisosService generadorPermisosService,
			ILogger<PermisoController> logger) : base(repositorioConfiguracion, repositorioUsuario)
		{
			this.repositorioPermiso = repositorioPermiso;
			this.generadorPermisosService = generadorPermisosService;
			this.logger = logger;
		}

		/// <summary>
		/// Muestra el listado de permisos disponibles en el sistema, con paginación y filtros por nombre.
		/// </summary>
		/// <param name="nombre">Nombre parcial o completo del permiso a buscar.</param>
		/// <param name="pagina">Número de página actual (para paginación).</param>
		/// <param name="tamanioPagina">Cantidad de registros por página.</param>
		/// <returns>Vista con el listado filtrado de permisos.</returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Index(string nombre, int pagina = 1, int tamanioPagina = 10)
		{
			try
			{
				var permisos = await repositorioPermiso.Buscar(nombre, pagina, tamanioPagina);
				var total = await repositorioPermiso.Contar(nombre);

				var modelo = new PermisoIndexViewModel
				{
					Permisos = permisos.Select(p => new PermisoListadoViewModel
					{
						Id = p.Id,
						Nombre = p.Nombre,
						Estado = p.Estado,
						Descripcion = p.Descripcion,
						FechaCreacion = p.FechaCreacion
					}).ToList(),
					PaginaActual = pagina,
					TotalPaginas = (int)Math.Ceiling(total / (double)tamanioPagina),
					FiltroNombre = nombre
				};

				return View(modelo);
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al cargar permisos");
				TempData["Error"] = "No se pudo cargar el listado de permisos.";
				return View(new PermisoIndexViewModel());
			}
		}

		/// <summary>
		/// Muestra el formulario para crear un nuevo permiso.
		/// </summary>
		/// <returns>Vista vacía para ingreso de datos del nuevo permiso.</returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public IActionResult Crear()
		{
			return View(new PermisoCrearViewModel());
		}

		/// <summary>
		/// Procesa el formulario de creación de un nuevo permiso.
		/// </summary>
		/// <param name="modelo">Modelo con los datos ingresados del permiso a registrar.</param>
		/// <returns>Redirige a Index si se guarda correctamente, o retorna a la vista con errores si falla.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Crear(PermisoCrearViewModel modelo)
		{
			if (!ModelState.IsValid)
			{
				TempData["Error"] = "Complete correctamente los campos requeridos.";
				return View(modelo);
			}

			try
			{
				var existe = await repositorioPermiso.ExistePorNombre(modelo.Nombre.Trim());
				if (existe)
				{
					TempData["Error"] = "Ya existe un permiso con ese nombre.";
					return View(modelo);
				}

				var permiso = new Permiso
				{
					Nombre = modelo.Nombre.Trim().ToUpper(),
					Descripcion = modelo.Descripcion?.Trim(),
					Estado = 1,
					FechaCreacion = DateTime.Now,
					CreadoPor = User.Identity?.Name ?? "Sistema"
				};

				await repositorioPermiso.Crear(permiso);
				TempData["Success"] = "Permiso creado correctamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al crear permiso");
				TempData["Error"] = "Ocurrió un error al crear el permiso.";
				return View(modelo);
			}
		}

		/// <summary>
		/// Muestra el formulario para editar un permiso existente.
		/// </summary>
		/// <param name="id">Identificador del permiso a editar.</param>
		/// <returns>Vista prellenada con los datos del permiso si existe; redirige al Index si no se encuentra.</returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Editar(int id)
		{
			var permiso = await repositorioPermiso.ObtenerPorId(id);
			if (permiso == null)
			{
				TempData["Error"] = "El permiso no fue encontrado.";
				return RedirectToAction("Index");
			}

			var modelo = new PermisoEditarViewModel
			{
				Id = permiso.Id,
				Nombre = permiso.Nombre,
				Estado = permiso.Estado,
				Descripcion = permiso.Descripcion
			};

			return View(modelo);
		}

		/// <summary>
		/// Procesa el formulario de edición de un permiso existente.
		/// </summary>
		/// <param name="modelo">Modelo con los datos editados del permiso.</param>
		/// <returns>Redirige a Index si se actualiza correctamente, o retorna a la vista con errores si falla.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Editar(PermisoEditarViewModel modelo)
		{
			if (!ModelState.IsValid)
			{
				TempData["Error"] = "Complete correctamente los campos obligatorios.";
				return View(modelo);
			}

			var permiso = await repositorioPermiso.ObtenerPorId(modelo.Id);
			if (permiso == null)
			{
				TempData["Error"] = "El permiso no fue encontrado.";
				return RedirectToAction("Index");
			}

			// Validar nombre duplicado si cambió
			if (!string.Equals(permiso.Nombre, modelo.Nombre.Trim(), StringComparison.OrdinalIgnoreCase))
			{
				var existe = await repositorioPermiso.ExistePorNombre(modelo.Nombre.Trim());
				if (existe)
				{
					TempData["Error"] = "Ya existe un permiso con ese nombre.";
					return View(modelo);
				}
			}

			permiso.Nombre = modelo.Nombre.Trim().ToUpper();
			permiso.Descripcion = modelo.Descripcion?.Trim();
			permiso.Estado = modelo.Estado;

			try
			{
				await repositorioPermiso.Actualizar(permiso);
				TempData["Success"] = "Permiso actualizado correctamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al actualizar permiso");
				TempData["Error"] = "Ocurrió un error al guardar los cambios.";
				return View(modelo);
			}
		}

		/// <summary>
		/// Genera automáticamente permisos a partir de las rutas protegidas registradas en el sistema.
		/// Esta operación busca nuevas combinaciones de controlador/acción que aún no tengan permiso asignado
		/// y los inserta en la tabla de permisos.
		/// </summary>
		/// <returns>
		/// Redirige a la vista <c>Index</c> del controlador <c>Permiso</c> con un mensaje de éxito
		/// si se generaron permisos, o un mensaje de error en caso de fallo.
		/// </returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Generar()
		{
			try
			{
				var nuevos = await generadorPermisosService.GenerarPermisosAsync();
				TempData["Success"] = $"{nuevos.Count} permisos generados automáticamente.";
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al generar permisos automáticamente.");
				TempData["Error"] = "Ocurrió un error al generar los permisos automáticamente.";
				return RedirectToAction("Index", "Permiso");
			}

			return RedirectToAction("Index", "Permiso");
		}
	}
}
