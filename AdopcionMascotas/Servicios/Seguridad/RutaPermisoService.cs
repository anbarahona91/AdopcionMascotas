using AdopcionMascotas.Models.Seguridad;
using AdopcionMascotas.Interfaces.Seguridad;

namespace AdopcionMascotas.Servicios.Seguridad
{
	/// <summary>
	/// Servicio responsable de sincronizar dinámicamente las rutas (controladores y acciones) del sistema
	/// con la base de datos de rutas protegidas.
	/// </summary>
	public class RutaPermisoService
	{
		private readonly DescubridorRutasService descubridor;
		private readonly IRepositorioRutaPermiso repositorio;
		private readonly ILogger<RutaPermisoService> logger;

		/// <summary>
		/// Constructor del servicio <see cref="RutaPermisoService"/>.
		/// </summary>
		/// <param name="descubridor">
		/// Servicio que permite obtener de forma dinámica todas las rutas públicas del sistema usando reflexión.
		/// </param>
		/// <param name="repositorio">
		/// Repositorio encargado de gestionar el almacenamiento de rutas protegidas en la base de datos.
		/// </param>
		public RutaPermisoService(
			DescubridorRutasService descubridor,
			IRepositorioRutaPermiso repositorio,
			ILogger<RutaPermisoService> logger)
		{
			this.descubridor = descubridor;
			this.repositorio = repositorio;
			this.logger = logger;
		}

		/// <summary>
		/// Sincroniza las rutas públicas del sistema con la base de datos de rutas protegidas.
		/// </summary>
		/// <remarks>
		/// Este método recorre todas las rutas públicas detectadas mediante reflexión y las compara
		/// con las rutas ya registradas en la tabla <c>RUTA_PERMISO</c>.
		/// 
		/// Si se detectan rutas nuevas (no registradas), se insertan automáticamente con la propiedad
		/// <c>Protegida</c> en <c>false</c>, para que posteriormente puedan ser gestionadas por un administrador.
		/// </remarks>
		/// <returns>Una tarea que representa la operación de sincronización asincrónica.</returns>
		public async Task SincronizarRutasAsync()
		{
			var rutasSistema = descubridor.ObtenerRutasPublicas();

			// Eliminar duplicados por Controlador/Accion (normalizados)
			var rutasSistemaUnicas = rutasSistema
				.Select(r => new
				{
					Controlador = r.Controlador.Trim().ToUpperInvariant(),
					Accion = r.Accion.Trim().ToUpperInvariant()
				})
				.Distinct()
				.ToList();

			var rutasBD = await repositorio.Listar();

			var rutasBDNormalizadas = rutasBD
				.Select(r => (r.Controlador.Trim().ToUpperInvariant(), r.Accion.Trim().ToUpperInvariant()))
				.ToHashSet();

			var nuevasRutas = rutasSistemaUnicas
				.Where(r => !rutasBDNormalizadas.Contains((r.Controlador, r.Accion)))
				.ToList();

			foreach (var ruta in nuevasRutas)
			{
				var nueva = new RutaPermiso
				{
					Controlador = ruta.Controlador,
					Accion = ruta.Accion,
					PermisoRequerido = null,
					FechaRegistro = DateTime.Now,
					CreadoPor = "Automaticamente por Sistema"
				};

				logger.LogInformation($"Insertando nueva ruta: {ruta.Controlador}/{ruta.Accion}");

				await repositorio.Crear(nueva);
			}
		}
	}
}
