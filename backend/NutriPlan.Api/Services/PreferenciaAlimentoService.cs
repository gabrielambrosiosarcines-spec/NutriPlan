using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.PreferenciasAlimentos;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class PreferenciaAlimentoService(NutriPlanDbContext dbContext)
{
    public async Task<IReadOnlyList<PreferenciaAlimentoResponse>> ObtenerDisponiblesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.PreferenciasAlimentos
            .AsNoTracking()
            .OrderBy(preferencia => preferencia.Nombre)
            .Select(preferencia => new PreferenciaAlimentoResponse
            {
                Id = preferencia.Id,
                Nombre = preferencia.Nombre
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PreferenciaAlimentoResponse>> ObtenerDelUsuarioAsync(
        string usuarioId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UsuariosPreferenciasAlimentos
            .AsNoTracking()
            .Where(relacion => relacion.UsuarioId == usuarioId)
            .OrderBy(relacion => relacion.PreferenciaAlimento.Nombre)
            .Select(relacion => new PreferenciaAlimentoResponse
            {
                Id = relacion.PreferenciaAlimento.Id,
                Nombre = relacion.PreferenciaAlimento.Nombre
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<RelacionResultado<PreferenciaAlimentoResponse>> AgregarAsync(
        string usuarioId,
        int preferenciaId,
        CancellationToken cancellationToken)
    {
        var preferencia = await dbContext.PreferenciasAlimentos
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.Id == preferenciaId,
                cancellationToken);

        if (preferencia is null)
        {
            return new RelacionResultado<PreferenciaAlimentoResponse>(
                EstadoRelacion.NoEncontrada);
        }

        var yaExiste = await dbContext.UsuariosPreferenciasAlimentos
            .AnyAsync(
                relacion =>
                    relacion.UsuarioId == usuarioId &&
                    relacion.PreferenciaAlimentoId == preferenciaId,
                cancellationToken);

        if (yaExiste)
        {
            return new RelacionResultado<PreferenciaAlimentoResponse>(
                EstadoRelacion.Duplicada);
        }

        var relacionNueva = new UsuarioPreferenciaAlimento
        {
            UsuarioId = usuarioId,
            PreferenciaAlimentoId = preferenciaId
        };

        dbContext.UsuariosPreferenciasAlimentos.Add(relacionNueva);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            dbContext.Entry(relacionNueva).State = EntityState.Detached;

            var fueDuplicada = await dbContext.UsuariosPreferenciasAlimentos
                .AsNoTracking()
                .AnyAsync(
                    relacion =>
                        relacion.UsuarioId == usuarioId &&
                        relacion.PreferenciaAlimentoId == preferenciaId,
                    cancellationToken);

            if (!fueDuplicada)
            {
                throw;
            }

            return new RelacionResultado<PreferenciaAlimentoResponse>(
                EstadoRelacion.Duplicada);
        }

        return new RelacionResultado<PreferenciaAlimentoResponse>(
            EstadoRelacion.Exito,
            new PreferenciaAlimentoResponse
            {
                Id = preferencia.Id,
                Nombre = preferencia.Nombre
            });
    }

    public async Task<RelacionResultado<object>> EliminarAsync(
        string usuarioId,
        int preferenciaId,
        CancellationToken cancellationToken)
    {
        var relacion = await dbContext.UsuariosPreferenciasAlimentos
            .SingleOrDefaultAsync(
                item =>
                    item.UsuarioId == usuarioId &&
                    item.PreferenciaAlimentoId == preferenciaId,
                cancellationToken);

        if (relacion is null)
        {
            return new RelacionResultado<object>(EstadoRelacion.NoEncontrada);
        }

        dbContext.UsuariosPreferenciasAlimentos.Remove(relacion);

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
