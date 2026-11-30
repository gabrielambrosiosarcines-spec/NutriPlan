using System.ComponentModel.DataAnnotations;

namespace NutriPlan.Api.DTOs.PreferenciasAlimentos;

public sealed class AgregarPreferenciaAlimentoRequest
{
    [Range(1, int.MaxValue)]
    public int PreferenciaAlimentoId { get; set; }
}
