namespace NutriPlan.Api.Models;

public sealed class RecetaIngrediente
{
    public int RecetaId { get; set; }

    public int AlimentoId { get; set; }

    public decimal Cantidad { get; set; }

    public string UnidadMedida { get; set; } = string.Empty;

    public string? EstadoPreparacion { get; set; }

    public Receta Receta { get; set; } = null!;

    public Alimento Alimento { get; set; } = null!;
}
