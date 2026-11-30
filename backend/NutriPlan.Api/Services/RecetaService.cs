using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.Catalogo;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class RecetaService(NutriPlanDbContext dbContext)
{
    public async Task<IReadOnlyList<RecetaListaResponse>> ObtenerTodasAsync(
        RecetasQuery query,
        CancellationToken cancellationToken)
    {
        var recetas = AplicarFiltros(
            dbContext.Recetas.AsNoTracking(),
            query);

        return await recetas
            .OrderBy(receta => receta.Nombre)
            .Select(receta => new RecetaListaResponse
            {
                Id = receta.Id,
                Nombre = receta.Nombre,
                Descripcion = receta.Descripcion,
                TiempoPreparacionMinutos = receta.TiempoPreparacionMinutos,
                Porciones = receta.Porciones,
                CostoEstimado = receta.CostoEstimado,
                TipoComida = receta.TipoComida
            })
            .ToListAsync(cancellationToken);
    }

    public Task<RecetaDetalleResponse?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return dbContext.Recetas
            .AsNoTracking()
            .Where(receta => receta.Id == id)
            .Select(receta => new RecetaDetalleResponse
            {
                Id = receta.Id,
                Nombre = receta.Nombre,
                Descripcion = receta.Descripcion,
                Instrucciones = receta.Instrucciones,
                TiempoPreparacionMinutos = receta.TiempoPreparacionMinutos,
                Porciones = receta.Porciones,
                CostoEstimado = receta.CostoEstimado,
                TipoComida = receta.TipoComida,
                Ingredientes = receta.Ingredientes
                    .OrderBy(ingrediente => ingrediente.Alimento.Nombre)
                    .Select(ingrediente => new RecetaIngredienteResponse
                    {
                        AlimentoId = ingrediente.AlimentoId,
                        AlimentoNombre = ingrediente.Alimento.Nombre,
                         Cantidad = ingrediente.Cantidad,
                         UnidadMedida = ingrediente.UnidadMedida,
                         EstadoPreparacion = ingrediente.EstadoPreparacion
                    })
                    .ToList()
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    private static IQueryable<Receta> AplicarFiltros(
        IQueryable<Receta> recetas,
        RecetasQuery query)
    {
        var busqueda = query.Busqueda?.Trim();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            recetas = recetas.Where(receta =>
                receta.Nombre.Contains(busqueda) ||
                receta.Descripcion.Contains(busqueda));
        }

        if (query.TipoComida.HasValue)
        {
            recetas = recetas.Where(receta =>
                receta.TipoComida == query.TipoComida.Value);
        }

        if (query.TiempoMaximoMinutos.HasValue)
        {
            recetas = recetas.Where(receta =>
                receta.TiempoPreparacionMinutos <= query.TiempoMaximoMinutos.Value);
        }

        if (query.CostoMaximo.HasValue)
        {
            recetas = recetas.Where(receta =>
                receta.CostoEstimado.HasValue &&
                receta.CostoEstimado <= query.CostoMaximo.Value);
        }

        return recetas;
    }
}
