namespace NutriPlan.Api.Services;

public enum EstadoOperacionMenu
{
    Exito,
    NoEncontrado,
    Conflicto,
    Imposible
}

public sealed record MenuOperacionResultado<T>(
    EstadoOperacionMenu Estado,
    T? Datos = default,
    string? Mensaje = null);
