using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.Recetas;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class CompatibilidadRecetaService(NutriPlanDbContext dbContext)
{
    public async Task<IReadOnlyList<RecetaRestriccionResponse>> ObtenerPorRecetaAsync(
        int recetaId,
        CancellationToken cancellationToken)
    {
        return await dbContext.RecetasRestriccionesAlimentarias
            .AsNoTracking()
            .Where(relacion => relacion.RecetaId == recetaId)
            .OrderBy(relacion => relacion.PreferenciaAlimentaria.Nombre)
            .Select(relacion => new RecetaRestriccionResponse
            {
                PreferenciaAlimentariaId = relacion.PreferenciaAlimentariaId,
                PreferenciaNombre = relacion.PreferenciaAlimentaria.Nombre,
                Estado = relacion.Estado,
                FuenteVerificacion = relacion.FuenteVerificacion,
                Observacion = relacion.Observacion
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<EstadoCompatibilidad> ObtenerEstadoAsync(
        int recetaId,
        int preferenciaAlimentariaId,
        CancellationToken cancellationToken)
    {
        var relacion = await dbContext.RecetasRestriccionesAlimentarias
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item =>
                    item.RecetaId == recetaId &&
                    item.PreferenciaAlimentariaId == preferenciaAlimentariaId,
                cancellationToken);

        return relacion?.Estado ?? EstadoCompatibilidad.NoVerificada;
    }
}
