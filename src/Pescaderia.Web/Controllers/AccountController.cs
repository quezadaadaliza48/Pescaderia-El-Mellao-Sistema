using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Seguridad;
using Pescaderia.Domain.Common;
using Pescaderia.Web.Models;

namespace Pescaderia.Web.Controllers;

/// <summary>Inicio y cierre de sesión (HU-10). Cada intento queda en la bitácora; 5 fallos bloquean la cuenta 15 minutos.</summary>
public class AccountController : Controller
{
    private readonly AuthService _auth;
    private readonly AuditoriaService _auditoria;
    private readonly ILogger<AccountController> _logger;

    public AccountController(AuthService auth, AuditoriaService auditoria, ILogger<AccountController> logger)
    {
        _auth = auth;
        _auditoria = auditoria;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        // Limpia una cookie vencida o inválida antes de mostrar el formulario.
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        UsuarioDto? usuario;
        try
        {
            usuario = await _auth.AutenticarAsync(model.NombreUsuario, model.Password);
        }
        catch (DomainException ex)
        {
            // Cuenta bloqueada temporalmente.
            await Auditar("Inicio de sesión bloqueado", $"Usuario: {model.NombreUsuario}", "Anónimo");
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }

        if (usuario is null)
        {
            await Auditar("Inicio de sesión fallido", $"Usuario: {model.NombreUsuario}", "Anónimo");
            // Mensaje genérico: no revela si el usuario existe.
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.NombreCompleto),
            new("usuario", usuario.NombreUsuario),
            new(ClaimTypes.Role, usuario.Rol)
        };
        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var propiedades = new AuthenticationProperties { IsPersistent = model.RecordarSesion };
        if (model.RecordarSesion) propiedades.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad), propiedades);
        await Auditar("Inicio de sesión", $"Usuario: {usuario.NombreUsuario}", usuario.NombreCompleto, usuario.Id);

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await Auditar("Cierre de sesión", null);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    /// <summary>Mensaje de restricción cuando un rol intenta una función no permitida (HU-10, Escenario 1).</summary>
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    /// <summary>La bitácora nunca debe impedir iniciar o cerrar sesión.</summary>
    private async Task Auditar(string accion, string? detalle, string? nombre = null, int? id = null)
    {
        try
        {
            await _auditoria.RegistrarAsync(accion, "Sesión", id?.ToString(), detalle, nombre, id);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo registrar el evento de auditoría '{Accion}'.", accion);
        }
    }
}
