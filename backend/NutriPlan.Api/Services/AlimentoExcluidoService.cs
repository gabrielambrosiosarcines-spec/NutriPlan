using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.Preferencias;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class AlimentoExcluidoService(NutriPlanDbContext dbContext)
{
    public async Task<IReadOnlyList<AlimentoExcluidoResponse>> ObtenerDelUsuarioAsync(
        string usuarioId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UsuariosAlimentosExcluidos
            .AsNoTracking()
            .Where(relacion => relacion.UsuarioId == usuarioId)
            .OrderBy(relacion => relacion.Alimento.Nombre)
            .Select(relacion => new AlimentoExcluidoResponse
            {
                Id = relacion.Alimento.Id,
                Nombre = relacion.Alimento.Nombre
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<RelacionResultado<AlimentoExcluidoResponse>> AgregarAsync(
        string usuarioId,
        int alimentoId,
        CancellationToken cancellationToken)
    {
        var alimento = await dbContext.Alimentos
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.Id == alimentoId,
                cancellationToken);

        if (alimento is null)
        {
            return new RelacionResultado<AlimentoExcluidoResponse>(
                EstadoRelacion.NoEncontrada);
        }

        var yaExiste = await dbContext.UsuariosAlimentosExcluidos
            .AnyAsync(
                relacion =>
                    relacion.UsuarioId == usuarioId &&
                    relacion.AlimentoId == alimentoId,
                cancellationToken);

        if (yaExiste)
        {
            return new RelacionResultado<AlimentoExcluidoResponse>(
                EstadoRelacion.Duplicada);
        }

        var relacionNueva = new UsuarioAlimentoExcluido
        {
            UsuarioId = usuarioId,
            AlimentoId = alimentoId
        };

        dbContext.UsuariosAlimentosExcluidos.Add(relacionNueva);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            dbContext.Entry(relacionNueva).State = EntityState.Detached;

            var fueDuplicada = await dbContext.UsuariosAlimentosExcluidos
                .AsNoTracking()
                .AnyAsync(
                    relacion =>
                        relacion.UsuarioId == usuarioId &&
                        relacion.AlimentoId == alimentoId,
                    cancellationToken);

            if (!fueDuplicada)
            {
                throw;
            }

            return new RelacionResultado<AlimentoExcluidoResponse>(
                EstadoRelacion.Duplicada);
        }

        return new RelacionResultado<AlimentoExcluidoResponse>(
            EstadoRelacion.Exito,
            new AlimentoExcluidoResponse
            {
                Id = alimento.Id,
                Nombre = alimento.Nombre
            });
    }

    public async Task<RelacionResultado<object>> EliminarAsync(
        string usuarioId,
        int alimentoId,
        CancellationToken cancellationToken)
    {
        var relacion = await dbContext.UsuariosAlimentosExcluidos
            .SingleOrDefaultAsync(
                item =>
                    item.UsuarioId == usuarioId &&
                    item.AlimentoId == alimentoId,
                cancellationToken);

        if (relacion is null)
        {
            return new RelacionResultado<object>(EstadoRelacion.NoEncontrada);
        }

        dbContext.UsuariosAlimentosExcluidos.Remove(relacion);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new RelacionResultado<object>(EstadoRelacion.NoEncontrada);
        }

        return new RelacionResultado<object>(EstadoRelacion.Exito);
    }
}
