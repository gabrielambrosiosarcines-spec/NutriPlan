using NutriPlan.Api.Models;

namespace NutriPlan.Api.DTOs.Menus;

public sealed class MenuSemanalResponse
{
    public int Id { get; init; }

    public DateOnly FechaInicio { get; init; }

    public DateOnly FechaFin { get; init; }

    public EstadoMenuSemanal Estado { get; init; }

    public decimal PresupuestoDiario { get; init; }

    public decimal CostoTotal { get; init; }

    public bool EsCostoParcial { get; init; }

    public int ComidasNoAsignadas { get; init; }

    public DateTime GeneradoEnUtc { get; init; }

    public IReadOnlyList<DiaMenuResponse> Dias { get; init; } = [];

    public IReadOnlyList<string> Advertencias { get; init; } = [];
}
