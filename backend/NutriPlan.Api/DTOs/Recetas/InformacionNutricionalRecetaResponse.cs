using NutriPlan.Api.Models;

namespace NutriPlan.Api.DTOs.Recetas;

public sealed class InformacionNutricionalRecetaResponse
{
    public int RecetaId { get; init; }

    public decimal? ProteinaGramosPorPorcion { get; init; }

    public decimal? CaloriasPorPorcion { get; init; }

    public decimal? CarbohidratosGramosPorPorcion { get; init; }

    public decimal? GrasasGramosPorPorcion { get; init; }

    public EstadoVerificacionNutricional EstadoVerificacion { get; init; }

    public string? FuenteVerificacion { get; init; }

    public string? Observacion { get; init; }
}
