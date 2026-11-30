namespace NutriPlan.Api.DTOs.Catalogo;

public sealed class RecetaIngredienteResponse
{
    public int AlimentoId { get; init; }

    public string AlimentoNombre { get; init; } = string.Empty;

    public decimal Cantidad { get; init; }

    public string UnidadMedida { get; init; } = string.Empty;

    public string? EstadoPreparacion { get; init; }
}
