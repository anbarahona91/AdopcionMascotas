using AdopcionMascotas.Helpers;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using AdopcionMascotas.Models.Enums;
using AdopcionMascotas.Servicios;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

/// <summary>
/// Servicio responsable de gestionar la autenticación y cierre de sesión de los usuarios en el sistema.
/// Utiliza cookies para establecer la identidad del usuario autenticado y asignar sus roles y permisos.
/// </summary>
public class AutenticacionService
{
	private readonly IRepositorioUsuario repositorioUsuario;
	private readonly IHttpContextAccessor httpContextAccessor;
	private readonly IRepositorioConfiguracion repositorioConfiguracion;
	private readonly ICorreoService correoService;
	private readonly ILogger logger;

	/// <summary>
	/// Constructor del servicio de autenticación.
	/// </summary>
	/// <param name="repositorioUsuario">Repositorio de usuarios utilizado para obtener credenciales y roles.</param>
	/// <param name="httpContextAccessor">Acceso al contexto HTTP actual, necesario para autenticación basada en cookies.</param>
	/// <param name="repositorioConfiguracion">Accede a configuraciones del sistema</param>
	/// <param name="correoService">Permite el envio de correos electronicos para notificar acciones del usuario.</param>
	/// <param name="logger">Registra log del sistema</param>
	public AutenticacionService(
		IRepositorioUsuario repositorioUsuario,
		IHttpContextAccessor httpContextAccessor,
		IRepositorioConfiguracion repositorioConfiguracion,
		ICorreoService correoService,
		ILogger<AutenticacionService> logger)
	{
		this.repositorioUsuario = repositorioUsuario;
		this.httpContextAccessor = httpContextAccessor;
		this.repositorioConfiguracion = repositorioConfiguracion;
		this.correoService = correoService;
		this.logger = logger;
	}

	/// <summary>
	/// Realiza el proceso de autenticación de un usuario en el sistema.
	/// Valida credenciales, verifica estado de cuenta, bloquea tras múltiples intentos fallidos,
	/// y genera los <see cref="ClaimsPrincipal"/> necesarios para el inicio de sesión.
	/// </summary>
	/// <param name="usuarioSistema">Nombre de usuario proporcionado.</param>
	/// <param name="claveIngresada">Contraseña en texto plano ingresada por el usuario.</param>
	/// <returns><c>true</c> si las credenciales son válidas y el usuario fue autenticado correctamente; <c>false</c> en caso contrario.</returns>
	public async Task<bool> Login(string usuarioSistema, string claveIngresada)
	{
		var usuario = await repositorioUsuario.ObtenerPorUsuario(usuarioSistema);

		if (usuario == null)
		{
			logger.LogWarning("Intento de inicio de sesión fallido: usuario inexistente ({Usuario})", usuarioSistema);
			return false;
		}

		if (usuario.Bloqueado)
		{
			logger.LogWarning("Intento de login bloqueado para usuario {Usuario} (estado: BLOQUEADO)", usuario.UsuarioSistema);
			return false;
		}

		if (usuario.Estado != EstadoUsuario.Activo)
		{
			logger.LogWarning("Intento de login con cuenta inactiva: {Usuario}", usuario.UsuarioSistema);
			return false;
		}

		bool claveCorrecta = BCrypt.Net.BCrypt.Verify(claveIngresada, usuario.Clave);
		if (!claveCorrecta)
		{
			await repositorioUsuario.RegistrarIntentoFallido(usuario.Id);

			// Reconsultar usuario actualizado con contador actualizado
			usuario = await repositorioUsuario.ObtenerPorUsuario(usuarioSistema);
			logger.LogWarning("Contraseña incorrecta para usuario {Usuario}", usuario.UsuarioSistema);

			if (usuario.IntentosFallidos >= 3 && !usuario.Bloqueado)
			{
				await repositorioUsuario.Bloquear(usuario.Id);
				logger.LogWarning("Usuario bloqueado automáticamente por intentos fallidos: {Usuario}", usuario.UsuarioSistema);

				// ASUNTO Y CUERPO CON NOMBRE DEL SISTEMA
				var asunto = await CorreoBrandingHelper.PrefijarAsuntoAsync(repositorioConfiguracion, "🚨 Usuario bloqueado en el sistema");

				var contenido = $@"
					<p>Se ha detectado un intento reiterado de acceso con credenciales incorrectas.</p>
					<table style='width:100%;border-collapse:collapse;margin-top:10px;'>
					  <tr>
						<td style='padding:8px;border-bottom:1px solid #eee;font-weight:bold;'>👤 Usuario:</td>
						<td style='padding:8px;border-bottom:1px solid #eee;'>{usuario.UsuarioSistema}</td>
					  </tr>
					  <tr>
						<td style='padding:8px;border-bottom:1px solid #eee;font-weight:bold;'>📛 Nombre:</td>
						<td style='padding:8px;border-bottom:1px solid #eee;'>{usuario.Nombre}</td>
					  </tr>
					  <tr>
						<td style='padding:8px;border-bottom:1px solid #eee;font-weight:bold;'>⏱️ Fecha:</td>
						<td style='padding:8px;border-bottom:1px solid #eee;'>{DateTime.Now:dd/MM/yyyy HH:mm}</td>
					  </tr>
					  <tr>
						<td style='padding:8px;border-bottom:1px solid #eee;font-weight:bold;'>🔐 Estado:</td>
						<td style='padding:8px;border-bottom:1px solid #eee;color:#d32f2f;font-weight:bold;'>Bloqueado por seguridad</td>
					  </tr>
					  <tr>
						<td style='padding:8px;border-bottom:1px solid #eee;font-weight:bold;'>❌ Intentos Fallidos:</td>
						<td style='padding:8px;border-bottom:1px solid #eee;'>{usuario.IntentosFallidos}</td>
					  </tr>
					</table>
					<p style='margin-top:16px;'>Revisar la actividad reciente y, si es necesario, restablecer el acceso desde el panel de administración.</p>";

				var cuerpoHtml = await CorreoBrandingHelper.EnvolverCuerpoHtmlAsync(
					repositorioConfiguracion,
					titulo: "Alerta de seguridad",
					contenidoHtml: contenido
				);

				var config = await repositorioConfiguracion.ObtenerConfiguracion();
				await correoService.EnviarCorreoAsync(
					para: config!.CorreoSistema,
					asunto: asunto,
					cuerpoHtml: cuerpoHtml
				);
			}

			return false;
		}

		// Login exitoso: reiniciar intentos fallidos
		await repositorioUsuario.ReiniciarIntentos(usuario.Id);
		logger.LogInformation("Inicio de sesión exitoso para usuario: {Usuario}", usuario.UsuarioSistema);

		// Generar claims
		var claims = new List<Claim>
	{
		new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
		new Claim("Id", usuario.Id.ToString()),
		new Claim(ClaimTypes.Name, usuario.UsuarioSistema),
		new Claim("Nombre", usuario.Nombre),
	};

		var roles = await repositorioUsuario.ObtenerRoles(usuario.Id);
		var permisos = await repositorioUsuario.ObtenerPermisos(usuario.Id);

		foreach (var rol in roles)
			claims.Add(new Claim(ClaimTypes.Role, rol.Nombre));

		foreach (var permiso in permisos)
			claims.Add(new Claim("Permiso", permiso.Nombre));

		var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
		var principal = new ClaimsPrincipal(identidad);

		await httpContextAccessor.HttpContext.SignInAsync(
			CookieAuthenticationDefaults.AuthenticationScheme,
			principal,
			new AuthenticationProperties
			{
				IsPersistent = true,
				ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
			});

		return true;
	}


	/// <summary>
	/// Cierra la sesión actual del usuario autenticado.
	/// </summary>
	/// <returns>Una tarea asincrónica que representa la operación de cierre de sesión.</returns>
	public async Task Logout()
	{
		await httpContextAccessor.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
	}
}