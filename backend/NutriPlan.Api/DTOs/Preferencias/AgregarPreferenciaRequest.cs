using System.ComponentModel.DataAnnotations;

namespace NutriPlan.Api.DTOs.Preferencias;

public sealed class AgregarPreferenciaRequest
{
    [Range(1, int.MaxValue)]
    public int PreferenciaAlimentariaId { get; set; }
}
