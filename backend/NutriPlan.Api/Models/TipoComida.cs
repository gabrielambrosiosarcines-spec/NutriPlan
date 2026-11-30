using System.Text.Json.Serialization;

namespace NutriPlan.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TipoComida
{
    Desayuno,
    Almuerzo,
    Cena,
    Merienda
}
