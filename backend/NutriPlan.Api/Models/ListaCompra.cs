namespace NutriPlan.Api.Models;

public sealed class ListaCompra
{
    public int Id { get; set; }

    public int MenuSemanalId { get; set; }

    public int VersionMenuGenerada { get; set; }

    public bool EsParcial { get; set; }

    public DateTime GeneradaEnUtc { get; set; }

    public DateTime ActualizadaEnUtc { get; set; }

    public int Version { get; set; }

    public MenuSemanal MenuSemanal { get; set; } = null!;

    public ICollection<ItemListaCompra> Items { get; set; } = [];
}
