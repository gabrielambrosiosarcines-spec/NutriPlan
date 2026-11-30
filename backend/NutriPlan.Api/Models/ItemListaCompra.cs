namespace NutriPlan.Api.Models;

public sealed class ItemListaCompra
{
    public int Id { get; set; }

    public int ListaCompraId { get; set; }

    public int AlimentoId { get; set; }

    public string NombreAlimentoSnapshot { get; set; } = string.Empty;

    public decimal Cantidad { get; set; }

    public string UnidadMedida { get; set; } = string.Empty;

    public EstadoItemListaCompra Estado { get; set; }

    public DateTime ActualizadoEnUtc { get; set; }

    public int Version { get; set; }

    public ListaCompra ListaCompra { get; set; } = null!;

    public Alimento Alimento { get; set; } = null!;
}
