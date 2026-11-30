namespace NutriPlan.Api.Models;

public sealed class MenuComida
{
    public int Id { get; set; }

    public int MenuSemanalId { get; set; }

    public DateOnly Fecha { get; set; }

    public TipoComida TipoComida { get; set; }

    public int? RecetaId { get; set; }

    public EstadoComidaMenu Estado { get; set; }

    public string? MotivoNoAsignacion { get; set; }

    public string? NombreRecetaSnapshot { get; set; }

    public decimal? CostoPorPorcionSnapshot { get; set; }

    public int? TiempoPreparacionSnapshot { get; set; }

    public decimal? PuntajeSeleccion { get; set; }

    public bool FueRegenerada { get; set; }

    public bool FueRepetidaPorFaltaDeAlternativas { get; set; }

    public DateTime ActualizadoEnUtc { get; set; }

    public MenuSemanal MenuSemanal { get; set; } = null!;

    public Receta? Receta { get; set; }
}
