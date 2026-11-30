using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.Recetas;

namespace NutriPlan.Api.Services;

public sealed class InformacionNutricionalRecetaService(NutriPlanDbContext dbContext)
{
    public Task<InformacionNutricionalRecetaResponse?> ObtenerAsync(
        int recetaId,
        CancellationToken cancellationToken)
    {
        return dbContext.InformacionNutricionalRecetas
            .AsNoTracking()
            .Where(informacion => informacion.RecetaId == recetaId)
            .Select(informacion => new InformacionNutricionalRecetaResponse
            {
                RecetaId = informacion.RecetaId,
                ProteinaGramosPorPorcion = informacion.ProteinaGramosPorPorcion,
                CaloriasPorPorcion = informacion.CaloriasPorPorcion,
                CarbohidratosGramosPorPorcion =
                    informacion.CarbohidratosGramosPorPorcion,
                GrasasGramosPorPorcion = informacion.GrasasGramosPorPorcion,
                EstadoVerificacion = informacion.EstadoVerificacion,
                FuenteVerificacion = informacion.FuenteVerificacion,
                Observacion = informacion.Observacion
            })
            .SingleOrDefaultAsync(cancellationToken);
    }
}
