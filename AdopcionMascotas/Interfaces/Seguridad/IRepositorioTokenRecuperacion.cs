using AdopcionMascotas.Models.Seguridad;

namespace AdopcionMascotas.Interfaces.Seguridad
{
	/// <summary>
	/// Contrato del repositorio que gestiona tokens de recuperación de contraseña.
	/// </summary>
	public interface IRepositorioTokenRecuperacion
	{
		/// <summary>
		/// Crea un nuevo token de recuperación asociado a una solicitud.
		/// </summary>
		/// <param name="token">Objeto con los datos del token.</param>
		Task Crear(TokenRecuperacion token);

		/// <summary>
		/// Obtiene un token de recuperación por su valor textual.
		/// </summary>
		/// <param name="token">Valor del token a buscar.</param>
		/// <returns>Objeto <see cref="TokenRecuperacion"/> si existe; de lo contrario, null.</returns>
		Task<TokenRecuperacion> ObtenerPorToken(string token);

		/// <summary>
		/// Marca el token especificado como utilizado (USADO = 'S').
		/// </summary>
		/// <param name="token">Valor del token que será marcado como usado.</param>
		Task MarcarComoUsado(string token);
	}
}
