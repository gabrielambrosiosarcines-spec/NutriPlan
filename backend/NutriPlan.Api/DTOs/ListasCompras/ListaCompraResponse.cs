namespace NutriPlan.Api.DTOs.ListasCompras;

public sealed class ListaCompraResponse
{
    public int Id { get; init; }

    public int MenuSemanalId { get; init; }

    public int VersionMenuGenerada { get; init; }

    public bool EsParcial { get; init; }

    public bool MenuIncompleto { get; init; }

    public bool EstaDesactualizada { get; init; }

    public DateTime GeneradaEnUtc { get; init; }

    public DateTime ActualizadaEnUtc { get; init; }

    public IReadOnlyList<ItemListaCompraResponse> Items { get; init; } = [];
}
