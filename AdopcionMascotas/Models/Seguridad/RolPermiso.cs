namespace AdopcionMascotas.Models.Seguridad
{
	namespace AdopcionMascotas.Models
	{
		/// <summary>
		/// Representa la asignación de un permiso específico a un rol dentro del sistema.
		/// </summary>
		public class RolPermiso
		{
			#region Propiedades

			/// <summary>
			/// Identificador único del vínculo entre el rol y el permiso.
			/// </summary>
			public int Id { get; set; }

			/// <summary>
			/// Identificador del rol al que se asigna el permiso.
			/// </summary>
			public int IdRol { get; set; }

			/// <summary>
			/// Identificador del permiso asignado al rol.
			/// </summary>
			public int IdPermiso { get; set; }

			/// <summary>
			/// Fecha en que se asignó el permiso al rol.
			/// </summary>
			public DateTime? FechaAsignacion { get; set; }

			#endregion
		}
	}
}
