using System.ComponentModel.DataAnnotations;

namespace NutriPlan.Api.DTOs.Catalogo;

public sealed class AlimentosQuery
{
    [StringLength(100)]
    public string? Busqueda { get; init; }
}
