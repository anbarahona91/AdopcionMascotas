namespace AdopcionMascotas.Models.ViewModels
{
	/// <summary>
	/// Modelo de vista para la página de inicio pública.
	/// </summary>
	/// <remarks>
	/// Contiene el conjunto de mascotas destacadas que se muestran en la portada.
	/// Este modelo es ligero y está orientado a renderizado de UI.
	/// </remarks>
	public class PublicHomeViewModel
	{
		/// <summary>
		/// Colección de mascotas destacadas para la portada del sitio.
		/// </summary>
		/// <remarks>
		/// Usualmente se limita a un número pequeño de elementos (por ejemplo, 4)
		/// para optimizar tiempos de carga y mantener un diseño limpio.
		/// </remarks>
		public List<MascotaDestacadaDto> MascotasDestacadas { get; set; } = new();
	}
}
