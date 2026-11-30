namespace NutriPlan.Api.Models;

public sealed class MenuSemanal
{
    public int Id { get; set; }

    public string UsuarioId { get; set; } = null!;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public EstadoMenuSemanal Estado { get; set; }

    public bool? EsActual { get; set; }

    public decimal PresupuestoDiarioAplicado { get; set; }

    public DateTime GeneradoEnUtc { get; set; }

    public DateTime ActualizadoEnUtc { get; set; }

    public string AlgoritmoVersion { get; set; } = string.Empty;

    public int Version { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public ICollection<MenuComida> Comidas { get; set; } = [];

    public ListaCompra? ListaCompra { get; set; }
}
