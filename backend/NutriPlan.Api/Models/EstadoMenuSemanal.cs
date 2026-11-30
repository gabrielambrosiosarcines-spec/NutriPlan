using System.Text.Json.Serialization;

namespace NutriPlan.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EstadoMenuSemanal
{
    Activo,
    Incompleto,
    Historico
}
