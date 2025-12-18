using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdopcionMascotas.Helpers
{
	public static class PermisosHelper
	{
		/// <summary>
		/// Verifica si el usuario tiene un permiso específico, consultando ViewBag.Permisos.
		/// </summary>
		public static bool TienePermiso(this IHtmlHelper htmlHelper, string permiso)
		{
			var permisos = htmlHelper.ViewContext.ViewBag.PermisosUsuario as List<string>;
			return permisos != null && permisos.Contains(permiso, StringComparer.OrdinalIgnoreCase);
		}
	}
}
