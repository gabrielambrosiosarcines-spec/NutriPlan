using NutriPlan.Api.Models;

namespace NutriPlan.Api.DTOs.Catalogo;

public sealed class RecetaListaResponse
{
    public int Id { get; init; }

    public string Nombre { get; init; } = string.Empty;

    public string Descripcion { get; init; } = string.Empty;

    public int? TiempoPreparacionMinutos { get; init; }

    public int Porciones { get; init; }

    public decimal? CostoEstimado { get; init; }

    public TipoComida TipoComida { get; init; }
}
