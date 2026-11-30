namespace NutriPlan.Api.Models;

public sealed class InformacionNutricionalReceta
{
    public int RecetaId { get; set; }

    public decimal? ProteinaGramosPorPorcion { get; set; }

    public decimal? CaloriasPorPorcion { get; set; }

    public decimal? CarbohidratosGramosPorPorcion { get; set; }

    public decimal? GrasasGramosPorPorcion { get; set; }

    public EstadoVerificacionNutricional EstadoVerificacion { get; set; }

    public string? FuenteVerificacion { get; set; }

    public string? Observacion { get; set; }

    public Receta Receta { get; set; } = null!;
}
