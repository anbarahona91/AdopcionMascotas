using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace AdopcionMascotas.Servicios.Seguridad
{
	/// <summary>
	/// Representa una ruta básica del sistema, compuesta por el nombre del controlador y la acción correspondiente.
	/// </summary>
	public class RutaControlador
	{
		/// <summary>
		/// Nombre del controlador al que pertenece la acción.
		/// </summary>
		public string Controlador { get; set; }

		/// <summary>
		/// Nombre de la acción dentro del controlador.
		/// </summary>
		public string Accion { get; set; }
	}

	/// <summary>
	/// Servicio que permite descubrir dinámicamente todos los controladores y acciones públicas del sistema.
	/// Esto es útil para generar listados de rutas que podrían protegerse con permisos.
	/// </summary>
	public interface IDescubridorRutasService
	{
		/// <summary>
		/// Obtiene una lista de todas las rutas públicas (controladores y acciones) disponibles en el sistema.
		/// Solo se consideran métodos que devuelven IActionResult o Task con IActionResult.
		/// </summary>
		/// <returns>Lista de rutas con controlador y acción identificadas.</returns>
		List<RutaControlador> ObtenerRutasPublicas();
	}

	/// <summary>
	/// Implementación del servicio <see cref="IDescubridorRutasService"/> que escanea dinámicamente
	/// el ensamblado actual para identificar controladores y sus acciones públicas.
	/// </summary>
	public class DescubridorRutasService : IDescubridorRutasService
	{
		/// <inheritdoc/>
		public List<RutaControlador> ObtenerRutasPublicas()
		{
			var rutas = new List<RutaControlador>();

			// Obtiene el ensamblado actual de la aplicación
			var assembly = Assembly.GetExecutingAssembly();

			// Filtra los controladores válidos (heredan de Controller, no son abstractos)
			var controladores = assembly.GetTypes()
				.Where(t => typeof(Controller).IsAssignableFrom(t) && !t.IsAbstract);

			foreach (var controlador in controladores)
			{
				// Elimina el sufijo "Controller" para obtener el nombre lógico del módulo
				var nombreControlador = controlador.Name.Replace("Controller", "");

				// Obtiene todos los métodos públicos que devuelvan IActionResult o Task<IActionResult>
				var acciones = controlador.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
					.Where(m => typeof(IActionResult).IsAssignableFrom(m.ReturnType)
							 || typeof(Task<IActionResult>).IsAssignableFrom(m.ReturnType));

				foreach (var accion in acciones)
				{
					rutas.Add(new RutaControlador
					{
						Controlador = nombreControlador,
						Accion = accion.Name
					});
				}
			}

			// Devolver la lista ordenada
			return rutas.OrderBy(r => r.Controlador).ThenBy(r => r.Accion).ToList();
		}
	}
}
