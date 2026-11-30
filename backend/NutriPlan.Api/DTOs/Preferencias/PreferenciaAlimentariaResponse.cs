namespace NutriPlan.Api.DTOs.Preferencias;

public sealed class PreferenciaAlimentariaResponse
{
    public int Id { get; init; }

    public string Nombre { get; init; } = string.Empty;

    public string? Descripcion { get; init; }
}
