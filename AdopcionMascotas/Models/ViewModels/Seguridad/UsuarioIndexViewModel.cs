using AdopcionMascotas.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdopcionMascotas.Models.ViewModels.Seguridad
{
	/// <summary>
	/// ViewModel utilizado para representar la vista de índice de usuarios, incluyendo filtros de búsqueda y paginación.
	/// </summary>
	public class UsuarioIndexViewModel
	{
		/// <summary>
		/// Lista de usuarios a mostrar en la vista.
		/// </summary>
		public IEnumerable<UsuarioListadoViewModel> Usuarios { get; set; }

		/// <summary>
		/// Texto ingresado para filtrar por nombre de usuario.
		/// </summary>
		public string FiltroNombre { get; set; }

		/// <summary>
		/// Estado seleccionado para filtrar usuarios (Ej. Activo, Inactivo).
		/// </summary>
		public EstadoUsuario? FiltroEstado { get; set; }

		/// <summary>
		/// Página actual del resultado paginado.
		/// </summary>
		public int PaginaActual { get; set; }

		/// <summary>
		/// Número total de páginas disponibles.
		/// </summary>
		public int TotalPaginas { get; set; }
	}

	/// <summary>
	/// ViewModel simplificado para mostrar los datos básicos de un usuario en una tabla o listado.
	/// </summary>
	public class UsuarioListadoViewModel
	{
		/// <summary>
		/// Identificador único del usuario.
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Nombre completo del usuario.
		/// </summary>
		public string Nombre { get; set; }

		/// <summary>
		/// Nombre de usuario utilizado para iniciar sesión en el sistema.
		/// </summary>
		public string UsuarioSistema { get; set; }

		/// <summary>
		/// Dirección de correo electrónico del usuario.
		/// </summary>
		public string Correo { get; set; }

		/// <summary>
		/// Estado actual del usuario (Ej. Activo, Inactivo, Bloqueado).
		/// </summary>
		public EstadoUsuario Estado { get; set; }
	}
}
