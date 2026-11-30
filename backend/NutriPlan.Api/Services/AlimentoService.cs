using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.Catalogo;

namespace NutriPlan.Api.Services;

public sealed class AlimentoService(NutriPlanDbContext dbContext)
{
    public async Task<IReadOnlyList<AlimentoResponse>> ObtenerTodosAsync(
        AlimentosQuery query,
        CancellationToken cancellationToken)
    {
        var alimentos = dbContext.Alimentos
            .AsNoTracking()
            .AsQueryable();

        var busqueda = query.Busqueda?.Trim();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            alimentos = alimentos.Where(alimento =>
                alimento.Nombre.Contains(busqueda));
        }

        return await alimentos
            .OrderBy(alimento => alimento.Nombre)
            .Select(alimento => new AlimentoResponse
            {
                Id = alimento.Id,
                Nombre = alimento.Nombre
            })
            .ToListAsync(cancellationToken);
    }

    public Task<AlimentoResponse?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return dbContext.Alimentos
            .AsNoTracking()
            .Where(alimento => alimento.Id == id)
            .Select(alimento => new AlimentoResponse
            {
                Id = alimento.Id,
                Nombre = alimento.Nombre
            })
            .SingleOrDefaultAsync(cancellationToken);
    }
}
