using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class MenuGeneracionResultado
{
    public decimal PresupuestoDiario { get; init; }

    public IReadOnlyList<ComidaGenerada> Comidas { get; init; } = [];

    public IReadOnlyList<string> Advertencias { get; init; } = [];
}

public sealed class ComidaGenerada
{
    public DateOnly Fecha { get; init; }

    public TipoComida TipoComida { get; init; }

    public EstadoComidaMenu Estado { get; init; }

    public int? RecetaId { get; init; }

    public string? NombreReceta { get; init; }

    public decimal? CostoPorPorcion { get; init; }

    public int? TiempoPreparacionMinutos { get; init; }

    public decimal? Puntaje { get; init; }

    public string? MotivoNoAsignacion { get; init; }

    public bool FueRegenerada { get; init; }

    public bool FueRepetidaPorFaltaDeAlternativas { get; init; }
}
