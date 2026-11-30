namespace NutriPlan.Api.Models;

public sealed class UsuarioAlimentoExcluido
{
    public string UsuarioId { get; set; } = null!;

    public int AlimentoId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public Alimento Alimento { get; set; } = null!;
}
