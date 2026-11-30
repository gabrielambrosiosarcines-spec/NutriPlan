namespace NutriPlan.Api.Models;

public sealed class UsuarioPreferenciaAlimentaria
{
    public string UsuarioId { get; set; } = null!;

    public int PreferenciaAlimentariaId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public PreferenciaAlimentaria PreferenciaAlimentaria { get; set; } = null!;
}
