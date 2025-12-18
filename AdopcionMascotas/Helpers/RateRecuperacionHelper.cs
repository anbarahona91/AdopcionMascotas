using AdopcionMascotas.Interfaces.Seguridad;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace AdopcionMascotas.Helpers
{
	/// <summary>
	/// Helper de aplicación para validar y registrar solicitudes de recuperación de contraseña
	/// con base en límites por correo e IP dentro de una ventana de 24h.
	/// </summary>
	/// <remarks>
	/// Este componente delega el conteo y registro al repositorio subyacente
	/// <see cref="IRepositorioRateRecuperacion"/> y aplica umbrales configurables.
	/// Diseñado para usarse desde el flujo (Controller/Service) que expone
	/// "Olvidé mi contraseña".
	/// </remarks>
	public sealed class RateRecuperacionHelper
	{
		private readonly IRepositorioRateRecuperacion _repo;
		private readonly ILogger<RateRecuperacionHelper> _logger;

		/// <summary>
		/// Máximo de solicitudes permitidas por <b>correo</b> en una ventana de 24h.
		/// </summary>
		public int MaxPorCorreo24h { get; }

		/// <summary>
		/// Máximo de solicitudes permitidas por <b>IP</b> en una ventana de 24h.
		/// </summary>
		public int MaxPorIp24h { get; }

		/// <summary>
		/// Crea una nueva instancia del helper de rate limiting.
		/// </summary>
		/// <param name="repo">Repositorio de bitácora/consulta para rate limiting.</param>
		/// <param name="logger">Logger para trazabilidad y diagnóstico.</param>
		/// <param name="maxPorCorreo24h">Umbral máximo por correo en 24h (por defecto 5).</param>
		/// <param name="maxPorIp24h">Umbral máximo por IP en 24h (por defecto 20).</param>
		/// <exception cref="ArgumentOutOfRangeException">Si algún umbral es menor que 1.</exception>
		/// <exception cref="ArgumentNullException">Si repo o logger son nulos.</exception>
		public RateRecuperacionHelper(
			IRepositorioRateRecuperacion repo,
			ILogger<RateRecuperacionHelper> logger,
			int maxPorCorreo24h = 5,
			int maxPorIp24h = 20)
		{
			_repo = repo ?? throw new ArgumentNullException(nameof(repo));
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));

			if (maxPorCorreo24h < 1) throw new ArgumentOutOfRangeException(nameof(maxPorCorreo24h));
			if (maxPorIp24h < 1) throw new ArgumentOutOfRangeException(nameof(maxPorIp24h));

			MaxPorCorreo24h = maxPorCorreo24h;
			MaxPorIp24h = maxPorIp24h;
		}

		/// <summary>
		/// Evalúa si una nueva solicitud de recuperación puede proceder, considerando
		/// los límites por correo e IP en las últimas 24h.
		/// </summary>
		/// <param name="correo">Correo del solicitante (puede ser nulo o vacío).</param>
		/// <param name="ip">Dirección IP de origen (puede ser nulo o vacío).</param>
		/// <returns>
		/// Instancia de <see cref="RateCheckResult"/> con el veredicto (<see cref="RateCheckResult.Allowed"/>),
		/// contadores actuales y un mensaje para mostrar/registrar.
		/// </returns>
		/// <remarks>
		/// La ventana temporal es móvil (últimas 24h a partir del momento de la consulta).
		/// Si el repositorio falla, se aplica una política de <i>fail-safe</i> que
		/// permite la operación pero lo deja trazado en logs.
		/// </remarks>
		public async Task<RateCheckResult> EvaluarAsync(string correo, string ip)
		{
			// Normalización mínima: evita nulos al repositorio.
			var c = (correo ?? string.Empty).Trim();
			var i = (ip ?? string.Empty).Trim();

			try
			{
				var (porCorreo, porIp) = await _repo.ContarIntentos24hAsync(c, i);

				var excedeCorreo = !string.IsNullOrEmpty(c) && porCorreo >= MaxPorCorreo24h;
				var excedeIp = !string.IsNullOrEmpty(i) && porIp >= MaxPorIp24h;

				var allowed = !(excedeCorreo || excedeIp);

				var msg = allowed
					? ConstruirMensajePermitido(porCorreo, porIp)
					: ConstruirMensajeBloqueo(porCorreo, porIp, excedeCorreo, excedeIp);

				return new RateCheckResult
				{
					Allowed = allowed,
					AttemptsCorreo24h = porCorreo,
					AttemptsIp24h = porIp,
					MaxPorCorreo24h = MaxPorCorreo24h,
					MaxPorIp24h = MaxPorIp24h,
					BlockedBy = excedeCorreo && excedeIp
						? RateBlocker.Ambos
						: excedeCorreo
							? RateBlocker.Correo
							: excedeIp
								? RateBlocker.Ip
								: RateBlocker.Ninguno,
					Message = msg
				};
			}
			catch (Exception ex)
			{
				// Política fail-safe: no bloqueamos al usuario por un error de infraestructura, pero dejamos rastro.
				_logger.LogError(ex,
					"Fallo al evaluar rate limiting de recuperación. Correo={Correo}, IP={IP}", c, i);

				return new RateCheckResult
				{
					Allowed = true,
					AttemptsCorreo24h = 0,
					AttemptsIp24h = 0,
					MaxPorCorreo24h = MaxPorCorreo24h,
					MaxPorIp24h = MaxPorIp24h,
					BlockedBy = RateBlocker.Ninguno,
					Message = "No se pudo evaluar el límite de solicitudes en este momento. Continuando por política de fail-safe."
				};
			}
		}

		/// <summary>
		/// Registra la solicitud actual en la bitácora de rate limiting (si ya fue permitida).
		/// </summary>
		/// <param name="correo">Correo del solicitante.</param>
		/// <param name="ip">IP de origen.</param>
		/// <returns>Tarea asincrónica completada al persistir el registro.</returns>
		/// <remarks>
		/// Debe invocarse inmediatamente después de aprobar la solicitud
		/// (p. ej., al enviar el correo de recuperación) para que el conteo
		/// refleje la acción realizada.
		/// </remarks>
		public async Task RegistrarAsync(string correo, string ip)
		{
			try
			{
				await _repo.RegistrarIntentoAsync(correo, ip);
			}
			catch (Exception ex)
			{
				// Aquí preferimos no romper el flujo de usuario por un error de bitácora.
				_logger.LogError(ex, "Error al registrar intento de recuperación. Correo={Correo}, IP={IP}", correo, ip);
				// Decide si relanzar según política. Por defecto: no lanzamos.
			}
		}

		// -------------------------
		// Helpers de mensajes UI
		// -------------------------

		private string ConstruirMensajePermitido(int porCorreo, int porIp)
		{
			// Mensaje neutro/informativo: puedes personalizar o internacionalizar.
			return $"Solicitud permitida. Intentos en 24h → correo: {porCorreo}/{MaxPorCorreo24h}, IP: {porIp}/{MaxPorIp24h}.";
		}

		private string ConstruirMensajeBloqueo(int porCorreo, int porIp, bool excedeCorreo, bool excedeIp)
		{
			if (excedeCorreo && excedeIp)
			{
				return $"Se alcanzó el límite de solicitudes por correo ({porCorreo}/{MaxPorCorreo24h}) e IP ({porIp}/{MaxPorIp24h}) en las últimas 24 horas. Intenta más tarde.";
			}

			if (excedeCorreo)
			{
				return $"Se alcanzó el límite de solicitudes por correo ({porCorreo}/{MaxPorCorreo24h}) en las últimas 24 horas. Intenta más tarde.";
			}

			// excede IP
			return $"Se alcanzó el límite de solicitudes por IP ({porIp}/{MaxPorIp24h}) en las últimas 24 horas. Intenta más tarde.";
		}
	}

	/// <summary>
	/// Resultado de la evaluación de rate limiting para recuperación de contraseña.
	/// </summary>
	public sealed class RateCheckResult
	{
		/// <summary>
		/// Indica si la solicitud puede proceder (no supera los umbrales).
		/// </summary>
		public bool Allowed { get; set; }

		/// <summary>
		/// Cantidad de intentos por correo en la ventana de 24h (valor actual).
		/// </summary>
		public int AttemptsCorreo24h { get; set; }

		/// <summary>
		/// Cantidad de intentos por IP en la ventana de 24h (valor actual).
		/// </summary>
		public int AttemptsIp24h { get; set; }

		/// <summary>
		/// Umbral configurado para correo (24h).
		/// </summary>
		public int MaxPorCorreo24h { get; set; }

		/// <summary>
		/// Umbral configurado para IP (24h).
		/// </summary>
		public int MaxPorIp24h { get; set; }

		/// <summary>
		/// Identifica qué dimensión provocó el bloqueo (correo, IP, ambos o ninguno).
		/// </summary>
		public RateBlocker BlockedBy { get; set; }

		/// <summary>
		/// Mensaje listo para UI / logging, explicando el veredicto.
		/// </summary>
		public string Message { get; set; } = string.Empty;
	}

	/// <summary>
	/// Dimensión de rate limiting que ocasionó el bloqueo.
	/// </summary>
	public enum RateBlocker
	{
		/// <summary>
		/// No se produjo bloqueo (dentro de límites).
		/// </summary>
		Ninguno = 0,

		/// <summary>
		/// Bloqueo por exceso de solicitudes asociadas al correo.
		/// </summary>
		Correo = 1,

		/// <summary>
		/// Bloqueo por exceso de solicitudes asociadas a la IP.
		/// </summary>
		Ip = 2,

		/// <summary>
		/// Bloqueo por exceso tanto por correo como por IP.
		/// </summary>
		Ambos = 3
	}
}

/* ==========================================
   EJEMPLO DE USO (Controller o Service)
   ==========================================

public class CuentaController : Controller
{
    private readonly RateRecuperacionHelper _rateHelper;
    private readonly IEmailSender _emailSender;

    public CuentaController(RateRecuperacionHelper rateHelper, IEmailSender emailSender)
    {
        _rateHelper = rateHelper;
        _emailSender = emailSender;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Recuperar(RecuperarPasswordViewModel model)
    {
        var ip = HttpContext.Connection?.RemoteIpAddress?.ToString() ?? string.Empty;

        // 1) Evaluar límites
        var check = await _rateHelper.EvaluarAsync(model.Correo, ip);
        if (!check.Allowed)
        {
            TempData["Error"] = check.Message;
            return View(model);
        }

        // 2) Procesar recuperación (genera token, envía correo, etc.)
        // await _emailSender.SendAsync(...);

        // 3) Registrar el intento SOLO si se procesó exitosamente
        await _rateHelper.RegistrarAsync(model.Correo, ip);

        TempData["Success"] = "Si el correo existe, recibirás instrucciones para restablecer tu contraseña.";
        return RedirectToAction("Login");
    }
}

*/
