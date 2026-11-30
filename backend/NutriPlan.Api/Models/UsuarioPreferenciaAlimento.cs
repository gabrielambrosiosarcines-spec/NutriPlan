namespace NutriPlan.Api.Models;

public sealed class UsuarioPreferenciaAlimento
{
    public string UsuarioId { get; set; } = null!;

    public int PreferenciaAlimentoId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public PreferenciaAlimento PreferenciaAlimento { get; set; } = null!;
}
