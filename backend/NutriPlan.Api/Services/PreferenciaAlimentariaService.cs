using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.Preferencias;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class PreferenciaAlimentariaService(NutriPlanDbContext dbContext)
{
    public async Task<IReadOnlyList<PreferenciaAlimentariaResponse>> ObtenerDisponiblesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.PreferenciasAlimentarias
            .AsNoTracking()
            .OrderBy(preferencia => preferencia.Nombre)
            .Select(preferencia => new PreferenciaAlimentariaResponse
            {
                Id = preferencia.Id,
                Nombre = preferencia.Nombre,
                Descripcion = preferencia.Descripcion
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PreferenciaAlimentariaResponse>> ObtenerDelUsuarioAsync(
        string usuarioId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UsuariosPreferenciasAlimentarias
            .AsNoTracking()
            .Where(relacion => relacion.UsuarioId == usuarioId)
            .OrderBy(relacion => relacion.PreferenciaAlimentaria.Nombre)
            .Select(relacion => new PreferenciaAlimentariaResponse
            {
                Id = relacion.PreferenciaAlimentaria.Id,
                Nombre = relacion.PreferenciaAlimentaria.Nombre,
                Descripcion = relacion.PreferenciaAlimentaria.Descripcion
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<RelacionResultado<PreferenciaAlimentariaResponse>> AgregarAsync(
        string usuarioId,
        int preferenciaId,
        CancellationToken cancellationToken)
    {
        var preferencia = await dbContext.PreferenciasAlimentarias
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.Id == preferenciaId,
                cancellationToken);

        if (preferencia is null)
        {
            return new RelacionResultado<PreferenciaAlimentariaResponse>(
                EstadoRelacion.NoEncontrada);
        }

        var yaExiste = await dbContext.UsuariosPreferenciasAlimentarias
            .AnyAsync(
                relacion =>
                    relacion.UsuarioId == usuarioId &&
                    relacion.PreferenciaAlimentariaId == preferenciaId,
                cancellationToken);

        if (yaExiste)
        {
            return new RelacionResultado<PreferenciaAlimentariaResponse>(
                EstadoRelacion.Duplicada);
        }

        var relacionNueva = new UsuarioPreferenciaAlimentaria
        {
            UsuarioId = usuarioId,
            PreferenciaAlimentariaId = preferenciaId
        };

        dbContext.UsuariosPreferenciasAlimentarias.Add(relacionNueva);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            dbContext.Entry(relacionNueva).State = EntityState.Detached;

            var fueDuplicada = await dbContext.UsuariosPreferenciasAlimentarias
                .AsNoTracking()
                .AnyAsync(
                    relacion =>
                        relacion.UsuarioId == usuarioId &&
                        relacion.PreferenciaAlimentariaId == preferenciaId,
                    cancellationToken);

            if (!fueDuplicada)
            {
                throw;
            }

            return new RelacionResultado<PreferenciaAlimentariaResponse>(
                EstadoRelacion.Duplicada);
        }

        return new RelacionResultado<PreferenciaAlimentariaResponse>(
            EstadoRelacion.Exito,
            new PreferenciaAlimentariaResponse
            {
                Id = preferencia.Id,
                Nombre = preferencia.Nombre,
                Descripcion = preferencia.Descripcion
            });
    }

    public async Task<RelacionResultado<object>> EliminarAsync(
        string usuarioId,
        int preferenciaId,
        CancellationToken cancellationToken)
    {
        var relacion = await dbContext.UsuariosPreferenciasAlimentarias
            .SingleOrDefaultAsync(
                item =>
                    item.UsuarioId == usuarioId &&
                    item.PreferenciaAlimentariaId == preferenciaId,
                cancellationToken);

        if (relacion is null)
        {
            return new RelacionResultado<object>(EstadoRelacion.NoEncontrada);
        }

        dbContext.UsuariosPreferenciasAlimentarias.Remove(relacion);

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
