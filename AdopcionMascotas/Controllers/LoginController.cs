using AdopcionMascotas.Controllers;
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Interfaces.Seguridad;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Controlador para gestionar el inicio de sesión de los usuarios en el sistema.
/// </summary>
[AllowAnonymous]
public class LoginController : BaseController
{
	private readonly AutenticacionService autenticacionService;
	private readonly IRepositorioUsuario repositorioUsuario;
	private readonly ILogger<LoginController> logger;

	/// <summary>
	/// Constructor del controlador de Login.
	/// </summary>
	/// <param name="autenticacionService"></param>
	/// <param name="repositorioConfiguracion"></param>
	/// <param name="repositorioUsuario"></param>
	/// <param name="logger"></param>
	public LoginController(
		AutenticacionService autenticacionService,
		IRepositorioConfiguracion repositorioConfiguracion,
		IRepositorioUsuario repositorioUsuario,
		ILogger<LoginController> logger) : base(repositorioConfiguracion, repositorioUsuario)
	{
		this.autenticacionService = autenticacionService;
		this.repositorioUsuario = repositorioUsuario;
		this.logger = logger;
	}

	/// <summary>
	/// Muestra el formulario de inicio de sesión.
	/// Si el usuario ya está autenticado, se cierra su sesión actual para evitar conflictos.
	/// </summary>
	/// <returns>Vista del formulario de login.</returns>
	[HttpGet]
	[AllowAnonymous]
	public async Task<IActionResult> Index(string? returnUrl = null)
	{
		// Cierra sesión previa si existía
		if (User.Identity.IsAuthenticated)
			await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

		// Guardamos el returnUrl para la vista
		ViewBag.ReturnUrl = returnUrl;
		return View();
	}

	/// <summary>
	/// Procesa el formulario de inicio de sesión.
	/// Verifica las credenciales ingresadas y, si son válidas, crea la cookie de autenticación.
	/// </summary>
	/// <param name="usuario">Nombre de usuario del sistema.</param>
	/// <param name="clave">Contraseña del usuario.</param>
	/// <returns>Redirecciona al Home si es exitoso; de lo contrario, retorna al formulario con error.</returns>
	[HttpPost]
	[AllowAnonymous]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Index(string usuario, string clave, string? returnUrl = null)
	{
		if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
		{
			TempData["Error"] = "Debe completar todos los campos.";
			ViewBag.ReturnUrl = returnUrl;
			return View();
		}

		try
		{
			var usuarioInfo = await repositorioUsuario.ObtenerPorUsuario(usuario);

			if (usuarioInfo != null && await repositorioUsuario.EstaBloqueado(usuarioInfo.Id))
			{
				TempData["Bloqueado"] = "Tu cuenta ha sido bloqueada por seguridad. Contacta al administrador para restablecer tu acceso.";
				TempData["IntentoFallido"] = true;
				logger.LogWarning("Intento de acceso con usuario bloqueado: {Usuario}", usuario);
				ViewBag.ReturnUrl = returnUrl;
				return View();
			}

			bool acceso = await autenticacionService.Login(usuario, clave);

			if (!acceso)
			{
				TempData["Error"] = "Usuario o contraseña incorrecta, o cuenta inactiva.";
				logger.LogWarning("Intento fallido de inicio de sesión para: {Usuario}", usuario);
				ViewBag.ReturnUrl = returnUrl;
				return View();
			}

			logger.LogInformation("Usuario autenticado correctamente: {Usuario}", usuario);

			// Si viene returnUrl y es local, redirigimos ahí.
			if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
				return Redirect(returnUrl);

			return RedirectToAction("Index", "Home");
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Error en el proceso de inicio de sesión para: {Usuario}", usuario);
			TempData["Error"] = "Ocurrió un error al intentar iniciar sesión. Intente más tarde.";
			ViewBag.ReturnUrl = returnUrl;
			return View();
		}
	}

	/// <summary>
	/// Cierra la sesión actual del usuario, removiendo la cookie de autenticación.
	/// </summary>
	/// <returns>Redirige al formulario de inicio de sesión.</returns>
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> CerrarSesion()
	{
		await autenticacionService.Logout();
		return RedirectToAction("Index", "Login");
	}

	/// <summary>
	/// Muestra la vista de "Acceso Denegado" cuando el usuario no tiene permisos suficientes.
	/// </summary>
	/// <returns>Vista con mensaje de acceso denegado.</returns>
	[HttpGet]
	[AllowAnonymous]
	public IActionResult AccesoDenegado()
	{
		return View();
	}
}
