namespace NutriPlan.Api.DTOs.Menus;

public sealed class DiaMenuResponse
{
    public DateOnly Fecha { get; init; }

    public decimal CostoTotalDia { get; init; }

    public bool EsCostoParcial { get; init; }

    public IReadOnlyList<MenuComidaResponse> Comidas { get; init; } = [];
}
