namespace NutriPlan.Api.Models;

public sealed class AlimentoPreferenciaAlimento
{
    public int AlimentoId { get; set; }

    public int PreferenciaAlimentoId { get; set; }

    public Alimento Alimento { get; set; } = null!;

    public PreferenciaAlimento PreferenciaAlimento { get; set; } = null!;
}
