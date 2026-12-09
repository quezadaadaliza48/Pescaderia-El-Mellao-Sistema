using Pescaderia.Domain.Common;

namespace Pescaderia.Application.Reservas;

/// <summary>
/// Reglas de negocio de las reservas que comparten la web y la API: el teléfono del cliente lleva exactamente
/// 10 dígitos (sin guiones) y la hora de retiro cae dentro del horario de atención (8:00 a. m. a 6:00 p. m.).
/// </summary>
public static class ReservaReglas
{
    public static readonly TimeOnly Apertura = new(8, 0);
    public static readonly TimeOnly Cierre = new(18, 0);

    public const int DigitosTelefono = 10;

    public const string MensajeTelefono =
        "El teléfono debe tener exactamente 10 dígitos y se escribe sin guiones (ejemplo: 8095551234).";

    public const string MensajeHorario =
        "Las reservas solo se pueden hacer en el horario de 8:00 a. m. a 6:00 p. m.";

    /// <summary>Exactamente 10 dígitos: sin guiones, espacios, paréntesis ni otros símbolos.</summary>
    public static bool TelefonoValido(string? telefono)
        => telefono is { Length: DigitosTelefono } && telefono.All(char.IsAsciiDigit);

    public static void ValidarTelefono(string? telefono)
    {
        if (!TelefonoValido(telefono?.Trim())) throw new DomainException(MensajeTelefono);
    }

    /// <summary>Hora local dentro del horario de reservas, de 8:00 a. m. a 6:00 p. m. (ambos incluidos).</summary>
    public static bool HorarioValido(DateTime fechaLocal)
    {
        var hora = TimeOnly.FromDateTime(fechaLocal);
        return hora >= Apertura && hora <= Cierre;
    }

    /// <summary>Valida la hora de retiro (recibida en UTC) contra el horario, usando la hora local del servidor.</summary>
    public static void ValidarHorario(DateTime fechaRetiroUtc)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(fechaRetiroUtc, DateTimeKind.Utc), TimeZoneInfo.Local);
        if (!HorarioValido(local)) throw new DomainException(MensajeHorario);
    }

    /// <summary>Primer momento dentro del horario a partir de dos horas después de <paramref name="ahoraLocal"/> (sin segundos).</summary>
    public static DateTime ProximoHorarioValido(DateTime ahoraLocal)
    {
        var candidato = ahoraLocal.AddHours(2);
        candidato = new DateTime(candidato.Year, candidato.Month, candidato.Day, candidato.Hour, candidato.Minute, 0, candidato.Kind);

        var hora = TimeOnly.FromDateTime(candidato);
        if (hora > Cierre) return candidato.Date.AddDays(1).Add(Apertura.ToTimeSpan());
        if (hora < Apertura) return candidato.Date.Add(Apertura.ToTimeSpan());
        return candidato;
    }
}
