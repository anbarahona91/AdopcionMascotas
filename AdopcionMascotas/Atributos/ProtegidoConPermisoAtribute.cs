using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AdopcionMascotas.Atributos
{
	/// <summary>
	/// Filtro combinado que protege las acciones del controlador mediante:
	/// 1. Validación del token AntiForgery para solicitudes peligrosas (POST, PUT, DELETE).
	/// 2. Verificación de permisos asociados a la ruta.
	/// </summary>
	public class ProtegidoConPermisoAttribute : TypeFilterAttribute
	{
		public ProtegidoConPermisoAttribute() : base(typeof(ProtegidoConPermisoFilter)) { }

		private class ProtegidoConPermisoFilter : IAsyncAuthorizationFilter
		{
			private readonly FiltroPermisoRutaInterno _permisoRuta;
			private readonly ILogger<ProtegidoConPermisoFilter> _logger;

			public ProtegidoConPermisoFilter(FiltroPermisoRutaInterno permisoRuta, ILogger<ProtegidoConPermisoFilter> logger)
			{
				_permisoRuta = permisoRuta;
				_logger = logger;
			}

			public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
			{
				var httpContext = context.HttpContext;
				var request = httpContext.Request;
				var usuario = httpContext.User.Identity?.Name ?? "SIN USUARIO";

				_logger.LogWarning("ProtegidoConPermiso → Ruta: {Metodo} {Ruta} | Usuario: {Usuario}",
					request.Method, request.Path, usuario);

				var antiforgery = httpContext.RequestServices.GetRequiredService<IAntiforgery>();

				// Validar AntiForgery solo en métodos peligrosos
				if (HttpMethods.IsPost(request.Method) ||
					HttpMethods.IsPut(request.Method) ||
					HttpMethods.IsDelete(request.Method))
				{
					try
					{
						await antiforgery.ValidateRequestAsync(httpContext);
						_logger.LogInformation("Validación AntiForgery exitosa.");
					}
					catch (AntiforgeryValidationException ex)
					{
						_logger.LogError(ex, "Error en validación AntiForgery para {Ruta}", request.Path);
						context.Result = new ForbidResult();
						return;
					}
				}
				else
				{
					_logger.LogInformation("No se requiere AntiForgery para método {Metodo}", request.Method);
				}

				// Aplicar filtro de permisos
				_logger.LogInformation("Validando permisos mediante FiltroPermisoRutaInterno...");
				await _permisoRuta.OnAuthorizationAsync(context);

				// Si ya se estableció un resultado (acceso denegado), también lo registramos
				if (context.Result is RedirectToActionResult redirect)
				{
					_logger.LogWarning("Acceso denegado. Redirigiendo a {Action} ({Controller})",
						redirect.ActionName, redirect.ControllerName);
				}
			}
		}
	}


}
