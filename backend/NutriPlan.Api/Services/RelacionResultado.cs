namespace NutriPlan.Api.Services;

public enum EstadoRelacion
{
    Exito,
    NoEncontrada,
    Duplicada
}

public sealed record RelacionResultado<T>(
    EstadoRelacion Estado,
    T? Datos = default);
