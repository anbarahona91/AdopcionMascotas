using System.Security.Claims;

namespace AdopcionMascotas.Helpers
{
	/// <summary>
	/// Métodos de extensión para obtener información del usuario autenticado desde ClaimsPrincipal.
	/// </summary>
	public static class ClaimsPrincipalExtensions
	{
		/// <summary>
		/// Obtiene el identificador numérico del usuario autenticado desde los claims.
		/// </summary>
		/// <param name="user">Instancia de <see cref="ClaimsPrincipal"/> del usuario autenticado.</param>
		/// <returns>ID del usuario si está presente y es válido; de lo contrario, 0.</returns>
		public static int ObtenerIdUsuario(this ClaimsPrincipal user)
		{
			var claim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (int.TryParse(claim, out int id))
				return id;

			// Si se prefiere lanzar excepción en lugar de devolver 0:
			// throw new UnauthorizedAccessException("Usuario no autenticado o claim inválido.");

			return 0;
		}
	}
}
