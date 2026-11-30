namespace NutriPlan.Api.Services;

public enum EstadoOperacionListaCompra
{
    Creada,
    Exito,
    NoEncontrado,
    Validacion,
    Conflicto
}

public sealed record ListaCompraOperacionResultado<T>(
    EstadoOperacionListaCompra Estado,
    T? Datos = default,
    string? Mensaje = null);
