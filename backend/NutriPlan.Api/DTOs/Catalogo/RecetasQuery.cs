using System.ComponentModel.DataAnnotations;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.DTOs.Catalogo;

public sealed class RecetasQuery
{
    [StringLength(150)]
    public string? Busqueda { get; init; }

    public TipoComida? TipoComida { get; init; }

    [Range(1, 1440)]
    public int? TiempoMaximoMinutos { get; init; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal? CostoMaximo { get; init; }
}
