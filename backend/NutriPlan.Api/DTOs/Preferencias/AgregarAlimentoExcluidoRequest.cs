using System.ComponentModel.DataAnnotations;

namespace NutriPlan.Api.DTOs.Preferencias;

public sealed class AgregarAlimentoExcluidoRequest
{
    [Range(1, int.MaxValue)]
    public int AlimentoId { get; set; }
}
