using AdopcionMascotas.Atributos;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models;
using AdopcionMascotas.Repositorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdopcionMascotas.Controllers;

/// <summary>
/// Controlador para gestionar el flujo de adopciones: solicitudes del adoptante,
/// revisión y decisión del refugio, finalización de adopción y seguimientos.
/// </summary>
/// <remarks>
/// <para>Seguridad:</para>
/// <list type="bullet">
/// <item><description>Clase protegida con <see cref="AuthorizeAttribute"/> (usuario autenticado).</description></item>
/// <item><description>Control fino de permisos mediante <see cref="FiltroPermisoRutaAtribute"/> y <see cref="ProtegidoConPermisoAttribute"/>.</description></item>
/// </list>
/// <para>Patrón:</para>
/// <list type="bullet">
/// <item><description>Acciones separadas por rol funcional: <b>Adoptante</b> y <b>Refugio</b>.</description></item>
/// <item><description>Repositorio de adopciones (<see cref="IRepositorioAdopcion"/>) para persistencia (Dapper/SQL u otro).</description></item>
/// </list>
/// </remarks>
[Authorize]
public class AdopcionController : BaseController
{
	private readonly IRepositorioAdopcion _repoAdop;
	private readonly IRepositorioMascota repositorioMascota;
	private readonly IRepositorioRefugio repositorioRefugio;
	private readonly IRepositorioUsuario _repoUsuario;
	private readonly ILogger<AdopcionController> _logger;

	/// <summary>
	/// Crea una nueva instancia del controlador de adopción.
	/// </summary>
	/// <param name="repoConfig">Repositorio de configuración para <see cref="BaseController"/>.</param>
	/// <param name="repoUsuario">Repositorio de usuarios (resuelve identidad, roles y datos del usuario actual).</param>
	/// <param name="repoAdop">Repositorio de adopciones (solicitudes, estados, seguimientos).</param>
	/// <param name="logger">Logger del controlador.</param>
	public AdopcionController(
		IRepositorioConfiguracion repoConfig,
		IRepositorioUsuario repoUsuario,
		IRepositorioAdopcion repoAdop,
		IRepositorioMascota repositorioMascota,
		IRepositorioRefugio repositorioRefugio,
		ILogger<AdopcionController> logger
	) : base(repoConfig, repoUsuario)
	{
		_repoAdop = repoAdop;
		this.repositorioMascota = repositorioMascota;
		this.repositorioRefugio = repositorioRefugio;
		_repoUsuario = repoUsuario;
		_logger = logger;
	}

	// ---------------------------
	// ADOPTANTE
	// ---------------------------

	/// <summary>
	/// Lista las solicitudes de adopción del adoptante autenticado, opcionalmente filtradas por estado.
	/// </summary>
	/// <param name="estado">Filtro de <see cref="EstadoSolicitud"/> (opcional).</param>
	/// <returns>Vista con la colección de solicitudes del usuario.</returns>
	/// <remarks>GET: <c>/Adopcion/MisSolicitudes</c></remarks>
	// AdopcionController.MisSolicitudes
	[HttpGet]
	[FiltroPermisoRutaAtribute]
	public async Task<IActionResult> MisSolicitudes(EstadoSolicitud? estado)
	{
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		if (user is null) return Unauthorized();

		var lista = await (_repoAdop as RepositorioAdopcion)!
						  .ListarSolicitudesPorAdoptanteConNombres(user.Id, estado);
		return View(lista);
	}


	/// <summary>
	/// Crea una nueva solicitud de adopción a nombre del usuario autenticado.
	/// </summary>
	/// <param name="idMascota">Identificador de la mascota objetivo.</param>
	/// <param name="idRefugio">Identificador del refugio dueño de la mascota.</param>
	/// <param name="mensaje">Mensaje opcional del adoptante hacia el refugio.</param>
	/// <returns>Redirección al detalle de la solicitud creada o a MisSolicitudes en caso de error.</returns>
	/// <remarks>POST: <c>/Adopcion/Solicitar</c></remarks>
	[HttpPost]
	[ProtegidoConPermiso]
	public async Task<IActionResult> Solicitar(int idMascota, int idRefugio, string? mensaje)
	{
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		if (user is null) return Unauthorized();

		if (idMascota <= 0 || idRefugio <= 0)
		{
			TempData["Error"] = "Datos inválidos para crear la solicitud.";
			return RedirectToAction("MisSolicitudes");
		}

		try
		{
			var id = await _repoAdop.CrearSolicitud(new SolicitudAdopcion
			{
				IdMascota = idMascota,
				IdAdoptante = user.Id,
				IdRefugio = idRefugio,
				Estado = EstadoSolicitud.Pendiente,
				Mensaje = mensaje,
				CreadoPor = user.UsuarioSistema
			});

			TempData["Success"] = "Tu solicitud fue enviada al refugio.";
			return RedirectToAction("Detalle", new { id });
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error al crear solicitud de adopción.");
			TempData["Error"] = "No se pudo enviar la solicitud.";
			return RedirectToAction("MisSolicitudes");
		}
	}

	/// <summary>
	/// Muestra el detalle de una solicitud de adopción.
	/// </summary>
	/// <param name="id">Identificador de la solicitud.</param>
	/// <returns>
	/// Vista de detalle si el usuario (adoptante/refugio) es propietario o tiene rol ADMINISTRADOR; 
	/// redirección con mensaje si no existe; <see cref="ForbidResult"/> si no autorizado.
	/// </returns>
	/// <remarks>GET: <c>/Adopcion/Detalle/{id}</c></remarks>
	[HttpGet]
	[FiltroPermisoRutaAtribute]
	public async Task<IActionResult> Detalle(int id)
	{
		var s = await _repoAdop.ObtenerSolicitud(id);
		if (s is null)
		{
			TempData["Error"] = "Solicitud no encontrada.";
			return RedirectToAction("MisSolicitudes");
		}

		// Cargar nombres legibles
		var adoptante = await _repoUsuario.ObtenerPorId(s.IdAdoptante);
		var mascota = await repositorioMascota.ObtenerPorIdAsync(s.IdMascota);
		var refugio = await repositorioRefugio.ObtenerPorIdAsync(s.IdRefugio);

		ViewBag.AdoptanteNombre = adoptante != null
			? $"{adoptante.Nombre} - {adoptante.UsuarioSistema}".Trim()
			: $"Usuario #{s.IdAdoptante}";
		ViewBag.MascotaNombre = mascota?.Nombre ?? $"Mascota #{s.IdMascota}";
		ViewBag.RefugioNombre = refugio?.Nombre ?? $"Refugio #{s.IdRefugio}";

		// regla de visibilidad básica: adoptante, refugio o admin
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		var roles = await _repoUsuario.ObtenerRoles(user!.Id);
		bool esAdmin = roles.Any(r => r.Nombre.Equals("ADMINISTRADOR", StringComparison.OrdinalIgnoreCase));
		bool esPropietario = s.IdAdoptante == user.Id || s.IdRefugio == user.Id;

		if (!esPropietario && !esAdmin) return Forbid();

		var segs = await _repoAdop.ListarSeguimientosPorSolicitud(id);
		ViewBag.Seguimientos = segs;

		// flags para la vista
		ViewBag.PuedeGestionar = esAdmin || (s.IdRefugio == user.Id);      // refugio/admin
		ViewBag.EsAdoptanteDueno = s.IdAdoptante == user.Id;               // adoptante dueño

		return View(s);
	}

	// ---------------------------
	// REFUGIO
	// ---------------------------

	/// <summary>
	/// Lista solicitudes recibidas por el refugio autenticado (o ADMINISTRADOR), filtrables por estado.
	/// </summary>
	/// <param name="pagina">Página solicitada (1 por defecto).</param>
	/// <param name="estado">Estado a filtrar; por defecto <see cref="EstadoSolicitud.Pendiente"/>.</param>
	/// <returns>Vista con el paginado de solicitudes del refugio.</returns>
	/// <remarks>GET: <c>/Adopcion/Pendientes</c></remarks>
	[HttpGet]
	[FiltroPermisoRutaAtribute]
	public async Task<IActionResult> Pendientes(int pagina = 1, EstadoSolicitud? estado = null)
	{
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		if (user is null) return Unauthorized();

		var lista = await (_repoAdop as RepositorioAdopcion)!
			.ListarSolicitudesPorRefugioConNombres(user.Id, estado ?? EstadoSolicitud.Pendiente, pagina, 20);

		return View(lista);
	}

	/// <summary>
	/// Toma una decisión sobre una solicitud: aprobar, rechazar o cancelar.
	/// </summary>
	/// <param name="idSolicitud">Identificador de la solicitud.</param>
	/// <param name="decision">Cadena: "aprobar", "rechazar" o "cancelar".</param>
	/// <param name="observacion">Observación opcional (audit/log).</param>
	/// <returns>Redirección al detalle de la solicitud.</returns>
	/// <remarks>POST: <c>/Adopcion/Decidir</c></remarks>
	[HttpPost]
	[ProtegidoConPermiso]
	public async Task<IActionResult> Decidir(int idSolicitud, string decision, string? observacion)
	{
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		if (user is null) return Unauthorized();

		var sol = await _repoAdop.ObtenerSolicitud(idSolicitud);
		if (sol is null) { TempData["Error"] = "Solicitud no encontrada."; return RedirectToAction("Pendientes"); }

		// Autorización: dueño (refugio) o admin
		var roles = await _repoUsuario.ObtenerRoles(user.Id);
		bool esAdmin = roles.Any(r => r.Nombre.Equals("ADMINISTRADOR", StringComparison.OrdinalIgnoreCase));
		if (sol.IdRefugio != user.Id && !esAdmin) return Forbid();

		try
		{
			EstadoSolicitud nuevo = decision?.ToLower() switch
			{
				"aprobar" => EstadoSolicitud.Aprobada,
				"rechazar" => EstadoSolicitud.Rechazada,
				"cancelar" => EstadoSolicitud.Cancelada,
				_ => EstadoSolicitud.Pendiente
			};

			if (nuevo == EstadoSolicitud.Pendiente)
			{
				TempData["Error"] = "Decisión inválida.";
				return RedirectToAction("Detalle", new { id = idSolicitud });
			}

			var ok = await _repoAdop.ActualizarEstadoSolicitudSi(idSolicitud, EstadoSolicitud.Pendiente, nuevo, user.UsuarioSistema);
			if (!ok)
			{
				TempData["Error"] = "La solicitud ya no se encuentra pendiente.";
				return RedirectToAction("Detalle", new { id = idSolicitud });
			}

			// Si aprobamos, pasamos la mascota a EN_PROCESO (o RESERVADO)
			if (nuevo == EstadoSolicitud.Aprobada)
			{
				await (_repoAdop as RepositorioAdopcion)!.CambiarEstadoMascotaPorSolicitud(idSolicitud, "EN_PROCESO");
			}

			TempData["Success"] = $"Solicitud {nuevo.ToString().ToLower()} correctamente.";
			return RedirectToAction("Detalle", new { id = idSolicitud });
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error al decidir solicitud {IdSolicitud}", idSolicitud);
			TempData["Error"] = "No se pudo actualizar la solicitud.";
			return RedirectToAction("Detalle", new { id = idSolicitud });
		}
	}

	/// <summary>
	/// Finaliza el proceso de adopción registrando el acta/registro asociado a la solicitud.
	/// </summary>
	/// <param name="idSolicitud">Identificador de la solicitud a finalizar.</param>
	/// <param name="observacion">Observación o nota administrativa (opcional).</param>
	/// <returns>Redirección al detalle de la solicitud.</returns>
	/// <remarks>POST: <c>/Adopcion/Finalizar</c></remarks>
	[HttpPost]
	[ProtegidoConPermiso]
	public async Task<IActionResult> Finalizar(int idSolicitud, string? observacion)
	{
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		if (user is null) return Unauthorized();

		var sol = await _repoAdop.ObtenerSolicitud(idSolicitud);
		if (sol is null) { TempData["Error"] = "Solicitud no encontrada."; return RedirectToAction("Pendientes"); }

		var roles = await _repoUsuario.ObtenerRoles(user.Id);
		bool esAdmin = roles.Any(r => r.Nombre.Equals("ADMINISTRADOR", StringComparison.OrdinalIgnoreCase));
		if (sol.IdRefugio != user.Id && !esAdmin) return Forbid();

		try
		{
			var idReg = await _repoAdop.RegistrarAdopcion(new RegistroAdopcion
			{
				IdSolicitud = idSolicitud,
				FechaAdopcion = DateTime.Now,
				Observacion = observacion,
				CreadoPor = user.UsuarioSistema
			});

			TempData["Success"] = "Adopción finalizada.";
			return RedirectToAction("Detalle", new { id = idSolicitud });
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error al finalizar adopción de solicitud {IdSolicitud}", idSolicitud);
			TempData["Error"] = "No se pudo finalizar la adopción.";
			return RedirectToAction("Detalle", new { id = idSolicitud });
		}
	}

	// ---------------------------
	// SEGUIMIENTOS (refugio/admin)
	// ---------------------------

	/// <summary>
	/// Crea un seguimiento (visita/llamada/verificación) para una solicitud existente.
	///</summary>
	/// <param name="idSolicitud">Identificador de la solicitud de adopción.</param>
	/// <param name="tipo">Tipo de seguimiento (valor del <see cref="TipoSeguimiento"/> como texto, p. ej. "VisitaDomiciliar").</param>
	/// <param name="fecha">Fecha programada para realizar el seguimiento.</param>
	/// <param name="notas">Notas u observaciones opcionales.</param>
	/// <returns>Redirección al detalle de la solicitud con mensaje de resultado.</returns>
	/// <remarks>
	/// POST: <c>/Adopcion/SeguimientoCrear</c><br/>
	/// Autorización: refugio dueño de la solicitud o rol <c>ADMINISTRADOR</c>.
	/// </remarks>
	[HttpPost]
	[ProtegidoConPermiso]
	public async Task<IActionResult> SeguimientoCrear(int idSolicitud, string tipo, DateTime fecha, string? notas)
	{
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		if (user is null) return Unauthorized();

		var sol = await _repoAdop.ObtenerSolicitud(idSolicitud);
		if (sol is null)
		{
			TempData["Error"] = "Solicitud no encontrada.";
			return RedirectToAction("Pendientes");
		}

		// Autorización: refugio dueño o admin
		var roles = await _repoUsuario.ObtenerRoles(user.Id);
		bool esAdmin = roles.Any(r => r.Nombre.Equals("ADMINISTRADOR", StringComparison.OrdinalIgnoreCase));
		if (sol.IdRefugio != user.Id && !esAdmin) return Forbid();

		// Validación del tipo
		if (!Enum.TryParse<TipoSeguimiento>(tipo, true, out var tipoEnum))
		{
			TempData["Error"] = "Tipo de seguimiento inválido.";
			return RedirectToAction("Detalle", new { id = idSolicitud });
		}

		// Sugerencia: validar fecha >= hoy si aplica a tu negocio.
		await _repoAdop.CrearSeguimiento(new SeguimientoAdopcion
		{
			IdSolicitud = idSolicitud,
			Tipo = tipoEnum,
			FechaProgramada = fecha,
			Estado = EstadoSeguimiento.Pendiente,
			Notas = notas,
			CreadoPor = user.UsuarioSistema
		});

		TempData["Success"] = "Seguimiento programado.";
		return RedirectToAction("Detalle", new { id = idSolicitud });
	}

	/// <summary>
	/// Actualiza el estado de un seguimiento existente (p. ej., Pendiente → Completado/Cancelado).
	/// </summary>
	/// <param name="idSeguimiento">Identificador del seguimiento.</param>
	/// <param name="estado">Nuevo estado (valor de <see cref="EstadoSeguimiento"/> como texto).</param>
	/// <param name="idSolicitud">Identificador de la solicitud a la que pertenece el seguimiento.</param>
	/// <returns>Redirección al detalle de la solicitud con mensaje de resultado.</returns>
	/// <remarks>
	/// POST: <c>/Adopcion/SeguimientoEstado</c>
	/// </remarks>
	[HttpPost]
	[ProtegidoConPermiso]
	public async Task<IActionResult> SeguimientoEstado(int idSeguimiento, string estado, int idSolicitud)
	{
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		if (user is null) return Unauthorized();

		if (!Enum.TryParse<EstadoSeguimiento>(estado, true, out var nuevo))
		{
			TempData["Error"] = "Estado inválido.";
			return RedirectToAction("Detalle", new { id = idSolicitud });
		}

		// Sugerencia: podrías validar autorización (refugio dueño/admin) si el repo no lo hace.
		await _repoAdop.ActualizarEstadoSeguimiento(idSeguimiento, nuevo, user.UsuarioSistema);
		TempData["Success"] = "Seguimiento actualizado.";
		return RedirectToAction("Detalle", new { id = idSolicitud });
	}

	/// <summary>
	/// Cancela una solicitud por parte del adoptante dueño, solo si la solicitud está en estado <see cref="EstadoSolicitud.Pendiente"/>.
	/// </summary>
	/// <param name="idSolicitud">Identificador de la solicitud a cancelar.</param>
	/// <returns>Redirección a la lista de solicitudes del adoptante con mensaje de resultado.</returns>
	/// <remarks>
	/// POST: <c>/Adopcion/Cancelar</c><br/>
	/// Autorización: únicamente el adoptante propietario de la solicitud.
	/// </remarks>
	[HttpPost]
	[ProtegidoConPermiso]
	public async Task<IActionResult> Cancelar(int idSolicitud)
	{
		var user = await _repoUsuario.ObtenerPorUsuario(User.Identity!.Name!);
		if (user is null) return Unauthorized();

		var sol = await _repoAdop.ObtenerSolicitud(idSolicitud);
		if (sol is null)
		{
			TempData["Error"] = "Solicitud no encontrada.";
			return RedirectToAction("MisSolicitudes");
		}

		// Solo el adoptante dueño puede cancelar y solo si está Pendiente
		if (sol.IdAdoptante != user.Id) return Forbid();

		var ok = await _repoAdop.ActualizarEstadoSolicitudSi(
			idSolicitud,
			EstadoSolicitud.Pendiente,
			EstadoSolicitud.Cancelada,
			user.UsuarioSistema
		);

		TempData[ok ? "Success" : "Error"] = ok ? "Solicitud cancelada." : "La solicitud ya no está pendiente.";
		return RedirectToAction("MisSolicitudes");
	}
}
