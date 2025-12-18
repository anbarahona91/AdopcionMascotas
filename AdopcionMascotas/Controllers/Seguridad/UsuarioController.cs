using AdopcionMascotas.Atributos;
using AdopcionMascotas.Helpers;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Enums;
using AdopcionMascotas.Models.Seguridad;
using AdopcionMascotas.Models.ViewModels.Seguridad;
using AdopcionMascotas.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace AdopcionMascotas.Controllers.Seguridad
{
    public class UsuarioController : BaseController
    {
		private readonly IRepositorioConfiguracion repositorioConfiguracion;
		private readonly IRepositorioRol repositorioRol;
		private readonly IRepositorioUsuario repositorioUsuario;
		private readonly ICorreoService correoService;
		private readonly ILogger<UsuarioController> logger;

		public UsuarioController(
			IRepositorioConfiguracion repositorioConfiguracion,
			IRepositorioRol repositorioRol,
			IRepositorioUsuario repositorioUsuario,
			ICorreoService correoService,
			ILogger<UsuarioController> logger) : base(repositorioConfiguracion, repositorioUsuario)
		{
			this.repositorioConfiguracion = repositorioConfiguracion;
			this.repositorioRol = repositorioRol;
			this.repositorioUsuario = repositorioUsuario;
			this.correoService = correoService;
			this.logger = logger;
		}

		/// <summary>
		/// Muestra la vista principal del módulo de usuarios.
		/// </summary>
		/// <returns>Vista <c>Index</c> del módulo de usuarios.</returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Index(string? nombre, EstadoUsuario? estado, int pagina = 1)
		{
			int tamanioPagina = 10;

			// Obtener resultados con filtros aplicados
			var usuarios = await repositorioUsuario.BuscarUsuarios(nombre, estado, pagina, tamanioPagina);
			var totalRegistros = await repositorioUsuario.ContarUsuarios(nombre, estado);

			var modelo = new UsuarioIndexViewModel
			{
				Usuarios = usuarios,
				FiltroNombre = nombre,
				FiltroEstado = estado,
				PaginaActual = pagina,
				TotalPaginas = (int)Math.Ceiling((double)totalRegistros / tamanioPagina)
			};

			return View(modelo);
		}

		/// <summary>
		/// Muestra el formulario para registrar un nuevo usuario en el sistema.
		/// </summary>
		/// <returns>Vista con el formulario de registro de usuario.</returns>
		[HttpGet]
		[AllowAnonymous]
		public async Task<IActionResult> Registrar()
		{
			var vm = new UsuarioRegistroViewModel
			{
				VersionTerminos = "v1.0" 
			};
			return View(vm);
		}

		/// <summary>
		/// Procesa el formulario de registro de un nuevo usuario.
		/// Realiza validaciones de correo institucional, coincidencia de contraseñas y fortaleza de clave.
		/// Envía correos al administrador y al nuevo usuario con la información del registro.
		/// </summary>
		/// <param name="modelo">Datos del formulario de registro proporcionados por el usuario.</param>
		/// <returns>Redirección a la vista principal si el registro fue exitoso; de lo contrario, retorna a la vista de registro.</returns>
		[HttpPost]
		[AllowAnonymous]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Registrar(UsuarioRegistroViewModel modelo)
		{
			if (!ModelState.IsValid)
			{
				Console.WriteLine("ModelState inválido. Errores:");
				foreach (var error in ModelState)
				{
					if (error.Value.Errors.Count > 0)
					{
						Console.WriteLine($" - Campo: {error.Key}");
						foreach (var e in error.Value.Errors)
						{
							Console.WriteLine($"   Error: {e.ErrorMessage}");
						}
					}
				}

				TempData["Error"] = "Complete todos los campos obligatorios.";
				return RedirectToAction("Registrar");
			}

			// Normalizar inputs
			modelo.PrimerNombre = (modelo.PrimerNombre ?? "").Trim();
			modelo.SegundoNombre = (modelo.SegundoNombre ?? "").Trim();
			modelo.PrimerApellido = (modelo.PrimerApellido ?? "").Trim();
			modelo.SegundoApellido = (modelo.SegundoApellido ?? "").Trim();
			modelo.VersionTerminos = string.IsNullOrWhiteSpace(modelo.VersionTerminos) ? "v1.0" : modelo.VersionTerminos;

			var correoNormalizado = (modelo.Correo ?? "").Trim().ToLowerInvariant();

			// Validación de correo (formato básico robusto)
			var emailOk = Regex.IsMatch(
				correoNormalizado,
				@"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$",
				RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

			if (!emailOk)
			{
				TempData["Error"] = "Ingrese un correo electrónico válido.";
				return RedirectToAction("Registrar");
			}

			// (Opcional recomendado) exigir aceptación de Términos
			if (modelo is { AceptoTerminos: false })
			{
				TempData["Error"] = "Debe aceptar los Términos y Condiciones para registrarse.";
				return RedirectToAction("Registrar");
			}

			//validacion de correo existente
			if (await repositorioUsuario.ExisteCorreo(modelo.Correo))
			{
				TempData["Error"] = "Este correo ya está registrado en el sistema.";
				return RedirectToAction("Registrar");
			}

			//validacion de contraseñas
			if (modelo.Clave != modelo.ConfirmarClave)
			{
				TempData["Error"] = "Las contraseñas no coinciden.";
				return RedirectToAction("Registrar");
			}

			// Validación de contraseña segura
			if (!Regex.IsMatch(modelo.Clave, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$"))
			{
				TempData["Error"] = "La contraseña debe tener al menos 8 caracteres, incluyendo una mayúscula, una minúscula, un número y un símbolo.";
				return RedirectToAction("Registrar");
			}

			// Generación del nombre de usuario
			string usuarioGenerado = await GenerarUsuarioUnico(modelo.PrimerNombre, modelo.SegundoNombre, modelo.PrimerApellido, modelo.SegundoApellido);


			try
			{
				var nuevoUsuario = new Usuario
				{
					Nombre = $"{modelo.PrimerNombre} {(string.IsNullOrWhiteSpace(modelo.SegundoNombre) ? "" : modelo.SegundoNombre + " ")}{modelo.PrimerApellido} {(string.IsNullOrWhiteSpace(modelo.SegundoApellido) ? "" : modelo.SegundoApellido)}"
								.Trim()
								.ToUpperInvariant(), 
					UsuarioSistema = usuarioGenerado.ToLowerInvariant(),
					Correo = correoNormalizado,
					Clave = BCrypt.Net.BCrypt.HashPassword(modelo.Clave),
					Estado = EstadoUsuario.Pendiente, 
					CreadoPor = User.Identity?.Name ?? "Registro público por el mismo usuario",
					TerminosAceptados = true,
					FechaAceptacion = DateTime.UtcNow,
					VersionTerminos = modelo.VersionTerminos
				};

				int idNuevo = await repositorioUsuario.Crear(nuevoUsuario);

				var config = await repositorioConfiguracion.ObtenerConfiguracion();

				// Admin
				var correoAdmin = !string.IsNullOrWhiteSpace(config?.CorreoSoporte)
					? config!.CorreoSoporte
					: (config?.CorreoSistema ?? "soporte@adopcion-mascotas.test");

				var asuntoAdmin = await CorreoBrandingHelper.PrefijarAsuntoAsync(
					repositorioConfiguracion,
					"Nuevo usuario registrado"
				);

				var contenidoHtmlAdmin = $@"
    <p>Se ha registrado un nuevo usuario:</p>
    <ul>
      <li><strong>Nombre:</strong> {nuevoUsuario.Nombre}</li>
      <li><strong>Usuario:</strong> {nuevoUsuario.UsuarioSistema}</li>
      <li><strong>Correo:</strong> {nuevoUsuario.Correo}</li>
    </ul>
    <p>Origen: <strong>{nuevoUsuario.CreadoPor}</strong>.</p>";

				var cuerpoAdmin = await CorreoBrandingHelper.EnvolverCuerpoHtmlAsync(
					repositorioConfiguracion,
					titulo: "Registro de usuario",
					contenidoHtml: contenidoHtmlAdmin,
					notaPie: null
				);

				await correoService.EnviarCorreoAsync(
					para: correoAdmin,
					asunto: asuntoAdmin,
					cuerpoHtml: cuerpoAdmin,
					replyTo: nuevoUsuario.Correo
				);

				// Usuario
				var asuntoUsuario = await CorreoBrandingHelper.PrefijarAsuntoAsync(
					repositorioConfiguracion,
					"Bienvenido(a) - Acceso"
				);

				// TODO: reemplazar URL por tu Login real
				var urlLogin = Url.Action("Index", "Login", null, Request.Scheme);

				var contenidoHtmlUsuario = $@"
					<p>¡Hola <strong>{nuevoUsuario.Nombre}</strong>!</p>
					<p>Tu cuenta fue creada correctamente.</p>
					<p><strong>Usuario:</strong> {nuevoUsuario.UsuarioSistema}</p>
					<p>Puedes ingresar aquí:</p>
					<p><a href='{urlLogin}' target='_blank' style='color:#007bff;text-decoration:none;'>👉 Acceder al sistema</a></p>
					<hr style='margin:20px 0;' />
					<p style='font-size:12px;color:gray;margin:0;'>Mensaje automático. No responda este correo.</p>";

				var cuerpoUsuario = await CorreoBrandingHelper.EnvolverCuerpoHtmlAsync(
					repositorioConfiguracion,
					titulo: "Bienvenido(a) | Acceso al sistema",
					contenidoHtml: contenidoHtmlUsuario,
					notaPie: null
				);

				await correoService.EnviarCorreoAsync(
					para: nuevoUsuario.Correo,
					asunto: asuntoUsuario,
					cuerpoHtml: cuerpoUsuario
				);


				TempData["Success"] = $"Solicitud enviada. Usuario generado: '{usuarioGenerado}'. Recibirá un correo de confirmación en breve.";
				return RedirectToAction("Index", "Login");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al registrar usuario");
				TempData["Error"] = "Ocurrió un error al registrar el usuario.";
				return RedirectToAction("Registrar");
			}
		}

		/// <summary>
		/// Genera un nombre de usuario único sin acentos ni caracteres especiales,
		/// basado en los nombres y apellidos proporcionados.
		/// </summary>
		/// <param name="primerNombre">Primer nombre del usuario.</param>
		/// <param name="segundoNombre">Segundo nombre del usuario (opcional).</param>
		/// <param name="primerApellido">Primer apellido del usuario.</param>
		/// <param name="segundoApellido">Segundo apellido del usuario (opcional).</param>
		/// <returns>Nombre de usuario único y seguro.</returns>
		private async Task<string> GenerarUsuarioUnico(string primerNombre, string segundoNombre, string primerApellido, string segundoApellido)
		{
			string baseUsuario = (primerNombre?.FirstOrDefault().ToString() ?? "")
							   + (segundoNombre?.FirstOrDefault().ToString() ?? "")
							   + (primerApellido ?? "")
							   + (segundoApellido?.FirstOrDefault().ToString() ?? "");

			// Eliminar acentos, convertir a minúsculas y limpiar caracteres especiales
			baseUsuario = RemoverCaracteresEspeciales(baseUsuario.ToLower());

			string usuarioFinal = baseUsuario;
			int sufijo = 1;

			while (await repositorioUsuario.ExisteUsuario(usuarioFinal))
			{
				usuarioFinal = baseUsuario + sufijo;
				sufijo++;
			}

			return usuarioFinal;
		}

		/// <summary>
		/// Elimina acentos, espacios y caracteres especiales.
		/// </summary>
		/// <param name="texto">Texto a limpiar.</param>
		/// <returns>Texto sin acentos ni símbolos especiales.</returns>
		private string RemoverCaracteresEspeciales(string texto)
		{
			var textoNormalizado = texto.Normalize(NormalizationForm.FormD);
			var sb = new StringBuilder();

			foreach (var c in textoNormalizado)
			{
				var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
				if (unicodeCategory != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
				{
					sb.Append(c);
				}
			}

			return sb.ToString().Normalize(NormalizationForm.FormC);
		}

		/// <summary>
		/// Muestra el formulario de edición para un usuario específico.
		/// </summary>
		/// <param name="id">Identificador único del usuario a editar.</param>
		/// <returns>
		/// Una vista con el modelo <see cref="UsuarioEditarViewModel"/> prellenado con los datos del usuario,
		/// o una redirección al índice si el usuario no es encontrado.
		/// </returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> Editar(int id)
		{
			var usuario = await repositorioUsuario.ObtenerPorId(id);
			if (usuario == null)
			{
				TempData["Error"] = "El usuario no fue encontrado.";
				return RedirectToAction("Index");
			}

			var modelo = new UsuarioEditarViewModel
			{
				Id = usuario.Id,
				Nombre = usuario.Nombre,
				Correo = usuario.Correo,
				Estado = usuario.Estado,

				EstadosDisponibles = Enum.GetValues(typeof(EstadoUsuario))
					.Cast<EstadoUsuario>()
					.Select(e => new SelectListItem
					{
						Value = ((int)e).ToString(),
						Text = e.ToString()
					})
			};

			return View(modelo);
		}

		/// <summary>
		/// Procesa la solicitud para actualizar la información de un usuario existente.
		/// </summary>
		/// <param name="modelo">Modelo con los datos del usuario a editar, incluyendo estado.</param>
		/// <returns>
		/// Una redirección a la vista de índice en caso de éxito o error,
		/// o la misma vista con errores de validación si el modelo no es válido.
		/// </returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> Editar(UsuarioEditarViewModel modelo)
		{
			if (!ModelState.IsValid)
			{

				modelo.EstadosDisponibles = Enum.GetValues(typeof(EstadoUsuario))
					.Cast<EstadoUsuario>()
					.Select(e => new SelectListItem
					{
						Value = ((int)e).ToString(),
						Text = e.ToString()
					});

				TempData["Error"] = "Por favor, corrija los errores del formulario.";
				return View(modelo);
			}

			try
			{
				var usuario = await repositorioUsuario.ObtenerPorId(modelo.Id);
				if (usuario == null)
				{
					TempData["Error"] = "El usuario no fue encontrado.";
					return RedirectToAction("Index");
				}

				// Verificar si estaba bloqueado antes y será desbloqueado ahora
				bool fueBloqueado = usuario.Estado == EstadoUsuario.Bloqueado;
				bool seraDesbloqueado = modelo.Estado != EstadoUsuario.Bloqueado;

				usuario.Correo = modelo.Correo;
				usuario.Estado = modelo.Estado;
				usuario.UltimaActualizacion = DateTime.Now;
				usuario.ActualizadoPor = User.Identity?.Name ?? "Sistema";

				await repositorioUsuario.Actualizar(usuario);

				if (fueBloqueado && seraDesbloqueado)
				{
					TempData["Success"] = "El usuario fue desbloqueado y actualizado correctamente.";
				}
				else
				{
					TempData["Success"] = "Usuario actualizado correctamente.";
				}

				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al editar usuario.");
				TempData["Error"] = "Ocurrió un error al actualizar el usuario.";
				return RedirectToAction("Index");
			}
		}

		/// <summary>
		/// Muestra el formulario para asignar roles a un usuario.
		/// </summary>
		/// <param name="id">Identificador del usuario al que se asignarán los roles.</param>
		/// <returns>Vista con el listado de roles disponibles y aquellos ya asignados al usuario.</returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> AsignarRoles(int id)
		{
			var usuario = await repositorioUsuario.ObtenerPorId(id);
			if (usuario == null)
			{
				TempData["Error"] = "Usuario no encontrado.";
				return RedirectToAction("Index");
			}

			var roles = await repositorioRol.Listar();
			var rolesUsuario = await repositorioUsuario.ObtenerRoles(id);

			var modelo = new AsignarRolesViewModel
			{
				IdUsuario = usuario.Id,
				NombreUsuario = usuario.Nombre,
				RolesDisponibles = roles.Select(r => new RolCheckboxViewModel
				{
					Id = r.Id,
					Nombre = r.Nombre,
					Seleccionado = rolesUsuario.Any(ru => ru.Id == r.Id)
				}).ToList()
			};

			return View(modelo);
		}

		/// <summary>
		/// Procesa la asignación de roles seleccionados a un usuario.
		/// </summary>
		/// <param name="modelo">Modelo que contiene el ID del usuario y los roles seleccionados.</param>
		/// <returns>Redirige al índice tras asignar los roles o muestra mensaje de error en caso de fallo.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> AsignarRoles(AsignarRolesViewModel modelo)
		{
			try
			{
				var rolesSeleccionados = modelo.RolesDisponibles
					.Where(r => r.Seleccionado)
					.Select(r => r.Id)
					.ToList();

				await repositorioUsuario.AsignarRoles(modelo.IdUsuario, rolesSeleccionados);

				TempData["Success"] = "Roles asignados correctamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al asignar roles al usuario.");
				TempData["Error"] = "Ocurrió un error al asignar roles.";
				return RedirectToAction("Index");
			}
		}

		/// <summary>
		/// Muestra la vista para asignar permisos a un usuario específico.
		/// </summary>
		/// <param name="id">ID del usuario al que se desea asignar permisos.</param>
		/// <param name="pagina">Número de página actual para la paginación de los permisos. Valor predeterminado: 1.</param>
		/// <param name="elementosPorPagina">Cantidad de elementos por página a mostrar. Valor predeterminado: 50.</param>
		/// <returns>Vista con el modelo de asignación de permisos.</returns>
		[HttpGet]
		[FiltroPermisoRutaAtribute]
		public async Task<IActionResult> AsignarPermisos(int id, int pagina = 1, int elementosPorPagina = 50)
		{
			try
			{
				// Obtener usuario
				var usuario = await repositorioUsuario.ObtenerPorId(id);
				if (usuario == null)
				{
					TempData["Error"] = "Usuario no encontrado.";
					return RedirectToAction("Index");
				}

				// Obtener todos los permisos y materializar la lista
				var permisos = (await repositorioUsuario.ObtenerPermisosDisponiblesPorUsuario(id))
					.Select(p => new PermisoAsignadoUsuarioViewModel
					{
						Id = p.Id,
						Nombre = p.Nombre,
						Descripcion = p.Descripcion,
						Asignado = p.Asignado
					})
					.ToList(); // Materializar para evitar problemas con la paginación visual

				// Armar el modelo completo (sin filtrar por página)
				var modelo = new UsuarioAsignarPermisosViewModel
				{
					IdUsuario = usuario.Id,
					NombreUsuario = usuario.Nombre,
					PermisosDisponibles = permisos,
					PaginaActual = pagina,
					TotalPaginas = (int)Math.Ceiling(permisos.Count / (double)elementosPorPagina)
				};

				return View(modelo);
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al cargar la vista de asignación de permisos para el usuario ID {Id}.", id);
				TempData["Error"] = "Ocurrió un error al intentar cargar los permisos.";
				return RedirectToAction("Index");
			}
		}

		/// <summary>
		/// Asigna permisos directos a un usuario con base en la selección recibida desde el formulario.
		/// </summary>
		/// <param name="modelo">Modelo que contiene el ID del usuario y la lista de permisos disponibles con su estado de asignación.</param>
		/// <returns>Redirige a la vista principal con un mensaje de éxito o error.</returns>
		[HttpPost]
		[ProtegidoConPermiso]
		public async Task<IActionResult> AsignarPermisos(UsuarioAsignarPermisosViewModel modelo)
		{
			try
			{
				var permisosSeleccionados = modelo.PermisosDisponibles
					.Where(p => p.Asignado)
					.Select(p => p.Id)
					.ToList();

				await repositorioUsuario.AsignarPermisos(modelo.IdUsuario, permisosSeleccionados);

				TempData["Success"] = "Permisos asignados correctamente.";
				return RedirectToAction("Index");
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error al asignar permisos al usuario.");
				TempData["Error"] = "Ocurrió un error al guardar los permisos.";
				return RedirectToAction("AsignarPermisos", new { id = modelo.IdUsuario });
			}
		}
	}
}
