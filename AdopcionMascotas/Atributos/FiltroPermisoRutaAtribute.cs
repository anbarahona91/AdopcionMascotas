using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Servicios.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AdopcionMascotas.Atributos
{
	public class FiltroPermisoRutaAtribute : TypeFilterAttribute
	{
		public FiltroPermisoRutaAtribute() : base(typeof(FiltroPermisoRutaInterno)) { }
	}

	/// <summary>
	/// Filtro real que realiza la evaluación de permisos por ruta (controlador/acción).
	/// Respeta acciones/controladores con [AllowAnonymous] y hace whitelist de rutas públicas (Login, Public, Error y raíz "/").
	/// </summary>
	public class FiltroPermisoRutaInterno : IAsyncAuthorizationFilter
	{
		private readonly ILogger<FiltroPermisoRutaInterno> logger;
		private readonly IRepositorioRutaPermiso repositorioRuta;
		private readonly IAutorizacionService autorizacionService;

		public FiltroPermisoRutaInterno(
			ILogger<FiltroPermisoRutaInterno> logger,
			IRepositorioRutaPermiso repositorioRuta,
			IAutorizacionService autorizacionService)
		{
			this.logger = logger;
			this.repositorioRuta = repositorioRuta;
			this.autorizacionService = autorizacionService;
		}

		public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
		{
			// 1) Respeta [AllowAnonymous] en acción o controlador
			var hasAllowAnonymous = context.ActionDescriptor.EndpointMetadata
				.OfType<AllowAnonymousAttribute>()
				.Any();
			if (hasAllowAnonymous)
				return;

			// 2) Whitelist de rutas públicas (raíz, login, públicas y error)
			var path = context.HttpContext.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;
			if (string.IsNullOrEmpty(path) || path == "/" || path.StartsWith("/login") || path.StartsWith("/public") || path.StartsWith("/error"))
				return;

			var controlador = context.RouteData.Values["controller"]?.ToString();
			var accion = context.RouteData.Values["action"]?.ToString();

			if (string.IsNullOrWhiteSpace(controlador) || string.IsNullOrWhiteSpace(accion))
			{
				logger.LogWarning("No se pudo determinar el controlador o la acción.");
				return;
			}

			// Evita tocar explícitamente el controlador Login por cualquier razón
			if (string.Equals(controlador, "Login", StringComparison.OrdinalIgnoreCase))
				return;

			// 3) Requiere autenticación para el resto
			var user = context.HttpContext.User;
			if (user?.Identity?.IsAuthenticated != true || string.IsNullOrWhiteSpace(user.Identity?.Name))
			{
				logger.LogWarning("Usuario no autenticado en {Controlador}/{Accion}", controlador, accion);

				// Preserva returnUrl
				var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
				context.Result = new RedirectToActionResult("Index", "Login", new { returnUrl });
				return;
			}

			logger.LogInformation("Validando permiso para {Controlador}/{Accion}", controlador, accion);

			// 4) Revisión de permiso por ruta (si existe mapeo)
			var permisoRequerido = await repositorioRuta.ObtenerPermisoPara(controlador, accion);

			if (!string.IsNullOrEmpty(permisoRequerido))
			{
				var tienePermiso = await autorizacionService.TienePermiso(permisoRequerido);

				if (!tienePermiso)
				{
					logger.LogWarning(
						"Acceso denegado: falta permiso '{Permiso}' para {Controlador}/{Accion}.",
						permisoRequerido, controlador, accion);

					context.Result = new RedirectToActionResult("AccesoDenegado", "Login", null);
					return;
				}

				logger.LogInformation("Acceso permitido: usuario posee '{Permiso}'.", permisoRequerido);
			}
			else
			{
				logger.LogWarning(
					"No se encontró permiso asociado a {Controlador}/{Accion} en RUTA_PERMISO.",
					controlador, accion);
			}
		}
	}
}
