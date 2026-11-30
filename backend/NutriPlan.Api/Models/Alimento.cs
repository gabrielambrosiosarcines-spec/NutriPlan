namespace NutriPlan.Api.Models;

public sealed class Alimento
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public ICollection<RecetaIngrediente> RecetaIngredientes { get; set; } = [];

    public ICollection<UsuarioAlimentoExcluido> UsuariosExcluyentes { get; set; } = [];

    public ICollection<AlimentoPreferenciaAlimento> Preferencias { get; set; } = [];

    public ICollection<ItemListaCompra> ItemsListasCompras { get; set; } = [];
}
