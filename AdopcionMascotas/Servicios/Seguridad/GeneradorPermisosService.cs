using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Seguridad.AdopcionMascotas.Models;
using Oracle.ManagedDataAccess.Client;

namespace AdopcionMascotas.Servicios.Seguridad
{
	/// <summary>
	/// Servicio responsable de generar permisos automáticamente
	/// basado en los controladores y acciones del sistema detectados por reflexión.
	/// </summary>
	public class GeneradorPermisosService
	{
		private readonly DescubridorRutasService descubridor;
		private readonly IRepositorioPermiso repositorio;
		private readonly ILogger<GeneradorPermisosService> logger;

		public GeneradorPermisosService(
			DescubridorRutasService descubridor,
			IRepositorioPermiso repositorio,
			ILogger<GeneradorPermisosService> logger)
		{
			this.descubridor = descubridor;
			this.repositorio = repositorio;
			this.logger = logger;
		}

		/// <summary>
		/// Genera permisos automáticamente según los controladores y acciones existentes,
		/// y los guarda en la base de datos si aún no existen.
		/// </summary>
		/// <returns>Una lista con los permisos que fueron creados.</returns>
		public async Task<List<Permiso>> GenerarPermisosAsync(string creadoPor = "Automaticamente por sistema")
		{
			var permisosExistentes = (await repositorio.Listar())
				.Select(p => p.Nombre.Trim().ToUpperInvariant())
				.ToHashSet();

			var rutas = descubridor.ObtenerRutasPublicas();

			var nuevosPermisos = new List<Permiso>();

			foreach (var ruta in rutas)
			{
				string nombrePermiso = $"{ruta.Controlador}.{ruta.Accion}".Trim().ToUpperInvariant();

				if (!permisosExistentes.Contains(nombrePermiso))
				{
					var permiso = new Permiso
					{
						Nombre = nombrePermiso,
						Descripcion = $"Permite acceder a {ruta.Accion} del módulo {ruta.Controlador}",
						FechaCreacion = DateTime.Now,
						CreadoPor = creadoPor,
						Estado = 1
					};

					try
					{
						await repositorio.Crear(permiso);
						nuevosPermisos.Add(permiso);
						logger.LogInformation("Permiso generado: {Nombre}", nombrePermiso);
					}
					catch (OracleException ex) when (ex.Number == 1)
					{
						logger.LogWarning("Permiso duplicado detectado (ya existente): {Nombre}", nombrePermiso);
						// Puedes ignorarlo o almacenarlo en una lista de duplicados si quieres informar
					}
				}
			}

			return nuevosPermisos;
		}

	}
}
