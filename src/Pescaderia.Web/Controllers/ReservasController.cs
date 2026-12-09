using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Application.Productos;
using Pescaderia.Application.Reservas;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Common;
using Pescaderia.Domain.Entities;
using Pescaderia.Web.Models;

namespace Pescaderia.Web.Controllers;

/// <summary>Reservas de producto (HU-21) y cancelación con motivo (HU-22). Acceso por permisos (HU-10).</summary>
[Authorize(Policy = Permisos.ReservasVer)]
public class ReservasController : Controller
{
    private readonly ReservaService _reservas;
    private readonly ProductoService _productos;
    private readonly VentaService _ventas;

    public ReservasController(ReservaService reservas, ProductoService productos, VentaService ventas)
    {
        _reservas = reservas;
        _productos = productos;
        _ventas = ventas;
    }

    public async Task<IActionResult> Index(string? estado)
    {
        EstadoReserva? filtro = Enum.TryParse<EstadoReserva>(estado, true, out var e) && Enum.IsDefined(e) ? e : null;
        return View(new ReservasListadoViewModel
        {
            Reservas = await _reservas.ListarAsync(filtro),
            Estado = filtro?.ToString()
        });
    }

    [HttpGet]
    [Authorize(Policy = Permisos.ReservasCrear)]
    public async Task<IActionResult> Nueva()
        => View(await Cargar(new ReservaFormViewModel { FechaRetiro = ReservaReglas.ProximoHorarioValido(DateTime.Now) }));

    [HttpPost]
    [Authorize(Policy = Permisos.ReservasCrear)]
    public async Task<IActionResult> Nueva(ReservaFormViewModel model)
    {
        if (!ModelState.IsValid) return View(await Cargar(model));

        try
        {
            var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var usuario = User.Identity?.Name ?? "Usuario";
            var reserva = await _reservas.CrearAsync(usuarioId, usuario, model.ProductoId!.Value, model.Cliente, model.Telefono,
                model.PesoLb!.Value, ReservaService.AUtc(model.FechaRetiro!.Value));
            TempData["Ok"] = $"Reserva {reserva.Numero} registrada para {reserva.Cliente}.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is DomainException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await Cargar(model));
        }
    }

    /// <summary>
    /// Completa una reserva activa: el cliente retiró su producto. Se registra la venta a su nombre (ticket), el peso sale
    /// del inventario y la reserva queda en estado "Completada".
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Permisos.VentasCrear)]
    public async Task<IActionResult> Completar(int id)
    {
        try
        {
            var cajeroId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var cajero = User.Identity?.Name ?? "Cajero";
            var ticket = await _ventas.CompletarReservaAsync(id, cajeroId, cajero);
            TempData["Ok"] = $"Reserva completada. Se registró el ticket {ticket.Numero} a nombre de {ticket.Cliente}.";
            return RedirectToAction("Ticket", "Ventas", new { id = ticket.Id });
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Cancela una reserva activa con motivo; el peso reservado vuelve a estar disponible (HU-22).</summary>
    [HttpPost]
    [Authorize(Policy = Permisos.ReservasCancelar)]
    public async Task<IActionResult> Cancelar(int id, string? motivo)
    {
        try
        {
            var reserva = await _reservas.CancelarAsync(id, motivo ?? string.Empty);
            TempData["Ok"] = $"Reserva {reserva.Numero} cancelada.";
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DomainException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    private async Task<ReservaFormViewModel> Cargar(ReservaFormViewModel model)
    {
        var productos = await _productos.ListarActivosAsync();
        var disponibilidad = new List<DisponibilidadDto>();
        foreach (var p in productos) disponibilidad.Add(await _reservas.DisponibilidadAsync(p.Id));
        model.Disponibilidad = disponibilidad;
        return model;
    }
}
