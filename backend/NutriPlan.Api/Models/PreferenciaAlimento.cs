namespace NutriPlan.Api.Models;

public sealed class PreferenciaAlimento
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public ICollection<UsuarioPreferenciaAlimento> Usuarios { get; set; } = [];

    public ICollection<AlimentoPreferenciaAlimento> Alimentos { get; set; } = [];
}
