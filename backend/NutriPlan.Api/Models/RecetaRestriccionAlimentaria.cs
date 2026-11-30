namespace NutriPlan.Api.Models;

public sealed class RecetaRestriccionAlimentaria
{
    public int RecetaId { get; set; }

    public int PreferenciaAlimentariaId { get; set; }

    public EstadoCompatibilidad Estado { get; set; }

    public string? FuenteVerificacion { get; set; }

    public string? Observacion { get; set; }

    public Receta Receta { get; set; } = null!;

    public PreferenciaAlimentaria PreferenciaAlimentaria { get; set; } = null!;
}
