using AdopcionMascotas.Interfaces.Seguridad;

namespace AdopcionMascotas.Servicios.Seguridad
{
	public interface IAutorizacionService
	{
		Task<bool> TienePermiso(string codigoPermiso);
		Task<List<string>> ObtenerPermisosUsuarioActual();
	}

	public class AutorizacionService : IAutorizacionService
	{
		private readonly IHttpContextAccessor httpContextAccessor;
		private readonly IRepositorioUsuario repositorioUsuario;

		public AutorizacionService(IHttpContextAccessor accessor, IRepositorioUsuario repo)
		{
			httpContextAccessor = accessor;
			repositorioUsuario = repo;
		}

		public async Task<List<string>> ObtenerPermisosUsuarioActual()
		{
			var nombreUsuario = httpContextAccessor.HttpContext?.User?.Identity?.Name;

			if (string.IsNullOrWhiteSpace(nombreUsuario) || !httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
				return new List<string>();

			return (await repositorioUsuario.ObtenerPermisosPorUsuario(nombreUsuario)).ToList();
		}

		public async Task<bool> TienePermiso(string nombrePermiso)
		{
			var nombreUsuario = httpContextAccessor.HttpContext?.User?.Identity?.Name;

			if (string.IsNullOrWhiteSpace(nombreUsuario) || !httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
			{
				// Log opcional
				Console.WriteLine("[WARN] Usuario no autenticado al intentar validar permiso.");
				return false;
			}

			var permisos = await repositorioUsuario.ObtenerPermisosPorUsuario(nombreUsuario);
			return permisos.Contains(nombrePermiso, StringComparer.OrdinalIgnoreCase);
		}

	}
}
