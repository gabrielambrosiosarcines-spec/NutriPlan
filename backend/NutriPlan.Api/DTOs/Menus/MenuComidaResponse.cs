using NutriPlan.Api.Models;

namespace NutriPlan.Api.DTOs.Menus;

public sealed class MenuComidaResponse
{
    public int Id { get; init; }

    public DateOnly Fecha { get; init; }

    public TipoComida TipoComida { get; init; }

    public EstadoComidaMenu Estado { get; init; }

    public int? RecetaId { get; init; }

    public string? RecetaNombre { get; init; }

    public decimal? CostoPorPorcion { get; init; }

    public int? TiempoPreparacionMinutos { get; init; }

    public decimal? PuntajeSeleccion { get; init; }

    public string? MotivoNoAsignacion { get; init; }

    public bool FueRegenerada { get; init; }

    public bool FueRepetidaPorFaltaDeAlternativas { get; init; }
}
