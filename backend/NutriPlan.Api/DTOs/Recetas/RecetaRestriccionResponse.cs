using NutriPlan.Api.Models;

namespace NutriPlan.Api.DTOs.Recetas;

public sealed class RecetaRestriccionResponse
{
    public int PreferenciaAlimentariaId { get; init; }

    public string PreferenciaNombre { get; init; } = string.Empty;

    public EstadoCompatibilidad Estado { get; init; }

    public string? FuenteVerificacion { get; init; }

    public string? Observacion { get; init; }
}
