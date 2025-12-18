using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad;
using AdopcionMascotas.Models.ViewModels.Seguridad;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers.Seguridad
{
	/// <summary>
	/// Controlador responsable de la gestión de roles dentro del sistema.
	/// </summary>
	/// <remarks>
	/// Permite listar, filtrar y asignar permisos a los roles registrados.  
	/// Este controlador interactúa con los servicios <see cref="IRepositorioRol"/> y <see cref="IRepositorioPermiso"/>  
	/// para recuperar y modificar información relacionada a los roles y sus permisos.  
	/// 
	/// Todas las vistas generadas están destinadas a usuarios con privilegios administrativos.
	/// </remarks>
	public class RolController : BaseController
	{
		private readonly IRepositorioRol repositorioRol;
		private readonly IRepositorioPermiso repositorioPermiso;
		private readonly ILogger<RolController> logger;

		public RolController(
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioRol repositorioRol,
			IRepositorioPermiso repositorioPermiso,
			IRepositorioUsuario repositorioUsuario,
			ILogger<RolController> logger) : base(repositorioConfiguracion, repositorioUsuario)
		{
			this.repositorioRol = repositorioRol;
			this.repositorioPermiso = repositorioPermiso;
			this.logger = logger;
		}

		/// <summary>
		/// Muestra el listado de roles del sistema con soporte para filtros y paginación.
		/// </summary>
		/// <param name="nombre">Filtro por nombre del rol.</param>
		/// <param name="estado">Filtro por estado (Activo/Inactivo).</param>
		/// <param name="pagina">Número de página actual.</param>
		/// <param name="tamanioPagina">Cantidad de registros por página.</param>
		/// <returns>Vista con los roles encontrados.</returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Index(string nombre, string estado, int pagina = 1, int tamanioPagina = 10)
		{
			try
			{
				var roles = await repositorioRol.BuscarRoles(nombre, estado, pagina, tamanioPagina);
				var total = await repositorioRol.ContarRoles(nombre, estado);

				var modelo = new RolIndexViewModel
				{
					Roles = roles.Select(r => new RolListadoViewModel
					{
						Id = r.Id,
						Nombre = r.Nombre,
						Descripcion = r.Descripcion,
						Estado = r.Estado
					}).ToList(),
					PaginaActual = pagina,
					TotalPaginas = (int)Math.Ceiling(total / (double)tamanioPagina),
					FiltroNombre = nombre,
					FiltroEstado = estado
				};

				return View(modelo);
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al mostrar el listado de roles.");
				TempData["Error"] = "Ocurrió un error al cargar los roles.";
				return View(new RolIndexViewModel());
			}
		}

		/// <summary>
		/// Muestra el formulario para asignar permisos a un rol existente.
		/// </summary>
		/// <param name="id">Identificador del rol.</param>
		/// <returns>Vista con los permisos disponibles y seleccionados para el rol.</returns>
		[HttpGet]
		[ProtegidoConPermiso]
		public async Task<IActionResult> AsignarPermisos(int id)
		{
			var rol = await repositorioRol.ObtenerPorId(id);
			if (rol == null)
			{
				TempData["Error"] = "Rol no encontrado.";
				return RedirectToAction("Index");
			}

			var permisos = await repositorioPermiso.Listar();
			var permisosAsignados = await repositorioRol.ObtenerPermisosPorRol(id);

			var modelo = new AsignarPermisosViewModel
			{
				IdRol = rol.Id,
				NombreRol = rol.Nombre,
				PermisosDisponibles = permisos.Select(p => new PermisoCheckboxViewModel
				{
					Id = p.Id,
					Nombre = p.Nombre,
					Descripcion = p.Descripcion,
					Seleccionado = permisosAsignados.Any(pa => pa.Id == p.Id)
				}).ToList()
			};

			return View(modelo);
		}

		/// <summary>
		/// Procesa y guarda los permisos seleccionados para un rol determinado.
		/// </summary>
		/// <param name="modelo">Modelo que contiene el rol y los permisos seleccionados.</param>
		/// <returns>Redirecciona al listado de roles con mensaje de éxito o error.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> AsignarPermisos(AsignarPermisosViewModel modelo)
		{
			var idsSeleccionados = modelo.PermisosDisponibles
				.Where(p => p.Seleccionado)
				.Select(p => p.Id)
				.ToList();

			try
			{
				await repositorioRol.AsignarPermisos(modelo.IdRol, idsSeleccionados);

				TempData["Success"] = "Permisos asignados correctamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al asignar permisos al rol {IdRol}", modelo.IdRol);
				TempData["Error"] = "Ocurrió un error al guardar los permisos.";
				return RedirectToAction("Index");
			}
		}

		/// <summary>
		/// Muestra el formulario para crear un nuevo rol en el sistema.
		/// </summary>
		/// <returns>Vista con un formulario vacío de tipo <see cref="RolCrearViewModel"/>.</returns>
		[HttpGet]
		[ProtegidoConPermiso]
		public IActionResult Crear()
		{
			return View(new RolCrearViewModel());
		}

		/// <summary>
		/// Procesa la creación de un nuevo rol con los datos ingresados en el formulario.
		/// </summary>
		/// <param name="modelo">Instancia de <see cref="RolCrearViewModel"/> con los datos del nuevo rol.</param>
		/// <returns>Redirige al índice si se crea correctamente; en caso de error, retorna la vista con los datos ingresados.</returns>
		/// <remarks>
		/// El nuevo rol se registra con estado activo y se guarda en mayúsculas para mantener consistencia.
		/// Se valida que los campos requeridos estén completos y correctos.
		/// </remarks>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Crear(RolCrearViewModel modelo)
		{
			if (!ModelState.IsValid)
			{
				TempData["Error"] = "Complete correctamente los campos obligatorios.";
				return View(modelo);
			}

			try
			{
				var nuevoRol = new Rol
				{
					Nombre = modelo.Nombre.ToUpper().Trim(),
					Descripcion = modelo.Descripcion?.Trim(),
					Estado = 1,
					FechaCreacion = DateTime.Now,
					CreadoPor = User.Identity?.Name ?? "Sistema"
				};

				await repositorioRol.Crear(nuevoRol);

				TempData["Success"] = "Rol creado exitosamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al crear nuevo rol.");
				TempData["Error"] = "Ocurrió un error al guardar el nuevo rol.";
				return View(modelo);
			}
		}

		/// <summary>
		/// Muestra el formulario para editar un rol existente.
		/// </summary>
		/// <param name="id">Identificador único del rol a editar.</param>
		/// <returns>Vista con los datos del rol cargados o redirección si no se encuentra.</returns>
		[HttpGet]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Editar(int id)
		{
			var rol = await repositorioRol.ObtenerPorId(id);
			if (rol == null)
			{
				TempData["Error"] = "El rol no fue encontrado.";
				return RedirectToAction("Index");
			}

			var modelo = new RolEditarViewModel
			{
				Id = rol.Id,
				Nombre = rol.Nombre,
				Descripcion = rol.Descripcion,
				Estado = rol.Estado
			};

			return View(modelo);
		}

		/// <summary>
		/// Procesa la edición de un rol con los datos proporcionados desde el formulario.
		/// </summary>
		/// <param name="modelo">Modelo con los datos editados del rol.</param>
		/// <returns>Redirección al índice si la edición es exitosa o la misma vista en caso de error.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Editar(RolEditarViewModel modelo)
		{
			if (!ModelState.IsValid)
			{
				var errores = ModelState
					.Where(kv => kv.Value?.Errors.Count > 0)
					.Select(kv => $"{kv.Key}: {string.Join(" | ", kv.Value!.Errors.Select(e => e.ErrorMessage))}");
				logger.LogWarning("Errores de validación en Editar(Rol): {Errores}", string.Join(" || ", errores));

				TempData["Error"] = "Complete correctamente los campos obligatorios.";
				return View(modelo);
			}

			try
			{
				var rol = await repositorioRol.ObtenerPorId(modelo.Id);
				if (rol == null)
				{
					TempData["Error"] = "El rol no fue encontrado.";
					return RedirectToAction("Index");
				}

				rol.Nombre = modelo.Nombre.ToUpper().Trim();
				rol.Descripcion = modelo.Descripcion?.Trim();
				rol.Estado = modelo.Estado;

				await repositorioRol.Actualizar(rol);

				TempData["Success"] = "Rol actualizado correctamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al actualizar rol.");
				TempData["Error"] = "Ocurrió un error al guardar los cambios.";
				return View(modelo);
			}
		}
	}
}
