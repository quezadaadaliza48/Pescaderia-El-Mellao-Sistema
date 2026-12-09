using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Seguridad;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;
using Pescaderia.Web.Models;

namespace Pescaderia.Web.Controllers;

/// <summary>Administración de usuarios: alta, edición, estado, contraseña y desbloqueo (HU-10).</summary>
[Authorize(Policy = Permisos.UsuariosVer)]
public class UsuariosController : Controller
{
    private readonly UsuarioAdminService _usuarios;
    private readonly AuthService _auth;

    public UsuariosController(UsuarioAdminService usuarios, AuthService auth)
    {
        _usuarios = usuarios;
        _auth = auth;
    }

    public async Task<IActionResult> Index() => View(await _usuarios.ListarAsync());

    [HttpGet]
    [Authorize(Policy = Permisos.UsuariosCrear)]
    public IActionResult Crear() => View(ConRoles(new UsuarioFormViewModel { Rol = nameof(Rol.Cajero) }));

    [HttpPost]
    [Authorize(Policy = Permisos.UsuariosCrear)]
    public async Task<IActionResult> Crear(UsuarioFormViewModel model)
    {
        if (string.IsNullOrEmpty(model.Password))
            ModelState.AddModelError(nameof(model.Password), "La contraseña es obligatoria.");
        if (!ModelState.IsValid) return View(ConRoles(model));

        try
        {
            await _auth.CrearUsuarioAsync(model.NombreUsuario, model.NombreCompleto, model.Password!, model.Rol);
            TempData["Ok"] = $"Usuario '{model.NombreUsuario.Trim().ToLowerInvariant()}' creado.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(ConRoles(model));
        }
    }

    [HttpGet]
    [Authorize(Policy = Permisos.UsuariosEditar)]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            var u = await _usuarios.ObtenerAsync(id);
            return View(ConRoles(new UsuarioFormViewModel
            {
                Id = u.Id,
                NombreUsuario = u.NombreUsuario,
                NombreCompleto = u.NombreCompleto,
                Rol = u.Rol
            }));
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost]
    [Authorize(Policy = Permisos.UsuariosEditar)]
    public async Task<IActionResult> Editar(int id, UsuarioFormViewModel model)
    {
        model.Id = id;
        // La contraseña no se cambia aquí (hay una pantalla aparte).
        ModelState.Remove(nameof(model.Password));
        ModelState.Remove(nameof(model.ConfirmarPassword));
        ModelState.Remove(nameof(model.NombreUsuario));
        if (!ModelState.IsValid) return View(ConRoles(model));

        try
        {
            var u = await _usuarios.ActualizarAsync(id, model.NombreCompleto, model.Rol);
            TempData["Ok"] = $"Usuario '{u.NombreUsuario}' actualizado.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(ConRoles(model));
        }
    }

    [HttpPost]
    [Authorize(Policy = Permisos.UsuariosEditar)]
    public async Task<IActionResult> CambiarEstado(int id, bool activo)
    {
        try
        {
            await _usuarios.CambiarEstadoAsync(id, activo, UsuarioActualId());
            TempData["Ok"] = activo ? "Usuario activado." : "Usuario desactivado.";
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Policy = Permisos.UsuariosEditar)]
    public async Task<IActionResult> Desbloquear(int id)
    {
        try
        {
            await _usuarios.DesbloquearAsync(id);
            TempData["Ok"] = "Cuenta desbloqueada.";
        }
        catch (KeyNotFoundException) { return NotFound(); }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = Permisos.UsuariosEditar)]
    public async Task<IActionResult> Password(int id)
    {
        try
        {
            var u = await _usuarios.ObtenerAsync(id);
            return View(new UsuarioPasswordViewModel { Id = u.Id, NombreUsuario = u.NombreUsuario });
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost]
    [Authorize(Policy = Permisos.UsuariosEditar)]
    public async Task<IActionResult> Password(int id, UsuarioPasswordViewModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _usuarios.RestablecerPasswordAsync(id, model.Password);
            TempData["Ok"] = "Contraseña actualizada y cuenta desbloqueada.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    private int UsuarioActualId()
        => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

    private static UsuarioFormViewModel ConRoles(UsuarioFormViewModel model)
    {
        model.RolesDisponibles = Enum.GetNames<Rol>();
        return model;
    }
}
