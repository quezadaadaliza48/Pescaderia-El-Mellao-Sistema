using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pescaderia.Api.Contracts;
using Pescaderia.Application.Reservas;
using Pescaderia.Application.Seguridad;
using Pescaderia.Application.Ventas;
using Pescaderia.Domain.Entities;

namespace Pescaderia.Api.Controllers;

/// <summary>Reservas de producto (HU-21) y su cancelación con motivo (HU-22).</summary>
[ApiController]
[Route("api/reservas")]
public class ReservasController : ControllerBase
{
    private readonly ReservaService _reservas;
    private readonly VentaService _ventas;

    public ReservasController(ReservaService reservas, VentaService ventas)
    {
        _reservas = reservas;
        _ventas = ventas;
    }

    /// <summary>Reservas más recientes primero; con ?estado=Activa|Cancelada|Completada solo las de ese estado.</summary>
    [HttpGet]
    [Authorize(Policy = Permisos.ReservasVer)]
    public async Task<ActionResult<IReadOnlyList<ReservaDto>>> Listar(EstadoReserva? estado, CancellationToken ct)
        => Ok(await _reservas.ListarAsync(estado, ct));

    [HttpGet("{id:int}")]
    [Authorize(Policy = Permisos.ReservasVer)]
    public async Task<ActionResult<ReservaDto>> Obtener(int id, CancellationToken ct)
        => Ok(await _reservas.ObtenerAsync(id, ct));

    /// <summary>Existencia, peso ya reservado y disponible para reservar de un producto (RF-02).</summary>
    [HttpGet("disponibilidad")]
    [Authorize(Policy = Permisos.ReservasVer)]
    public async Task<ActionResult<DisponibilidadDto>> Disponibilidad(int productoId, CancellationToken ct)
        => Ok(await _reservas.DisponibilidadAsync(productoId, ct));

    /// <summary>
    /// Registra una reserva. Falla (400) si pide más de lo disponible, la fecha de retiro ya pasó o cae fuera del horario
    /// de 8:00 a. m. a 6:00 p. m., o el teléfono no tiene exactamente 10 dígitos (sin guiones).
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Permisos.ReservasCrear)]
    public async Task<ActionResult<ReservaDto>> Crear(ReservaSolicitud solicitud, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId)) return Unauthorized();

        var usuario = User.Identity?.Name ?? "Usuario";
        var reserva = await _reservas.CrearAsync(usuarioId, usuario, solicitud.ProductoId, solicitud.Cliente,
            solicitud.Telefono, solicitud.PesoLb, ReservaService.AUtc(solicitud.FechaRetiro), ct);
        return CreatedAtAction(nameof(Obtener), new { id = reserva.Id }, reserva);
    }

    /// <summary>
    /// Completa una reserva activa (el cliente retiró su producto): registra la venta a su nombre, descuenta el inventario
    /// y deja la reserva en estado Completada. Devuelve el ticket.
    /// </summary>
    [HttpPost("{id:int}/completar")]
    [Authorize(Policy = Permisos.VentasCrear)]
    public async Task<ActionResult<TicketDto>> Completar(int id, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var cajeroId)) return Unauthorized();

        var cajero = User.Identity?.Name ?? "Cajero";
        return Ok(await _ventas.CompletarReservaAsync(id, cajeroId, cajero, ct));
    }

    /// <summary>Cancela una reserva activa indicando el motivo; el peso vuelve a estar disponible (HU-22).</summary>
    [HttpPost("{id:int}/cancelar")]
    [Authorize(Policy = Permisos.ReservasCancelar)]
    public async Task<ActionResult<ReservaDto>> Cancelar(int id, CancelacionReservaSolicitud solicitud, CancellationToken ct)
        => Ok(await _reservas.CancelarAsync(id, solicitud.Motivo, ct));
}
