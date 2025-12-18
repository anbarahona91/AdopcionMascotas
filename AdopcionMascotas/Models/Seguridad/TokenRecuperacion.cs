namespace AdopcionMascotas.Models.Seguridad
{
	/// <summary>
	/// Representa un token de recuperación de contraseña asociado a una solicitud previa.
	/// </summary>
	public class TokenRecuperacion
	{
		/// <summary>
		/// Identificador único del token de recuperación.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Identificador de la solicitud de recuperación asociada.
		/// </summary>
		public int IdSolicitud { get; set; }

		/// <summary>
		/// Cadena única que representa el token de recuperación.
		/// </summary>
		public string Token { get; set; }

		/// <summary>
		/// Fecha y hora de expiración del token.
		/// </summary>
		public DateTime Expira { get; set; }

		/// <summary>
		/// Indica si el token ya fue utilizado.
		/// </summary>
		public string Usado { get; set; }
	}

}
