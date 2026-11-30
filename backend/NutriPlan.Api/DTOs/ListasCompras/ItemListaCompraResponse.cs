namespace NutriPlan.Api.DTOs.ListasCompras;

public sealed class ItemListaCompraResponse
{
    public int Id { get; init; }

    public int AlimentoId { get; init; }

    public string AlimentoNombre { get; init; } = string.Empty;

    public decimal Cantidad { get; init; }

    public string UnidadMedida { get; init; } = string.Empty;

    public bool Comprado { get; init; }
}
