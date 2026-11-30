using System.Data;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.Menus;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class MenuSemanalService(
    NutriPlanDbContext dbContext,
    MenuGeneradorService menuGeneradorService,
    MenuConcurrenciaService menuConcurrenciaService,
    FechaMenuService fechaMenuService)
{
    public async Task<MenuOperacionResultado<MenuSemanalResponse>> GenerarAsync(
        string usuarioId,
        GenerarMenuSemanalRequest request,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken);

        await menuConcurrenciaService.BloquearUsuarioAsync(
            usuarioId,
            cancellationToken);

        var perfil = await dbContext.PerfilesUsuarios
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.UsuarioId == usuarioId,
                cancellationToken);

        if (perfil is null)
        {
            return new MenuOperacionResultado<MenuSemanalResponse>(
                EstadoOperacionMenu.NoEncontrado,
                Mensaje: "El perfil del usuario no existe.");
        }

        if (!perfil.PresupuestoDiario.HasValue)
        {
            return new MenuOperacionResultado<MenuSemanalResponse>(
                EstadoOperacionMenu.Imposible,
                Mensaje: "Completa tu presupuesto diario antes de generar un menú.");
        }

        var fechaInicio = fechaMenuService.ObtenerFechaInicio(
            request.FechaInicio);
        var ahoraUtc = DateTime.UtcNow;

        var plan = await menuGeneradorService.GenerarAsync(
            usuarioId,
            fechaInicio,
            perfil.PresupuestoDiario.Value,
            cancellationToken);

        var menusVigentes = await dbContext.MenusSemanales
            .Where(
                menu =>
                    menu.UsuarioId == usuarioId &&
                    (menu.Estado == EstadoMenuSemanal.Activo ||
                     menu.Estado == EstadoMenuSemanal.Incompleto))
            .ToListAsync(cancellationToken);

        if (menusVigentes.Count > 0)
        {
            foreach (var menuVigente in menusVigentes)
            {
                menuVigente.Estado = EstadoMenuSemanal.Historico;
                menuVigente.EsActual = null;
                menuVigente.ActualizadoEnUtc = ahoraUtc;
                menuVigente.Version++;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var menu = new MenuSemanal
        {
            UsuarioId = usuarioId,
            FechaInicio = fechaInicio,
            FechaFin = fechaInicio.AddDays(6),
            Estado = plan.Comidas.All(comida =>
                    comida.Estado == EstadoComidaMenu.Asignada)
                ? EstadoMenuSemanal.Activo
                : EstadoMenuSemanal.Incompleto,
            EsActual = true,
            PresupuestoDiarioAplicado = plan.PresupuestoDiario,
            GeneradoEnUtc = ahoraUtc,
            ActualizadoEnUtc = ahoraUtc,
            AlgoritmoVersion = MenuGeneradorService.VersionAlgoritmo,
            Version = 1
        };

        menu.Comidas = plan.Comidas
            .Select(comida => new MenuComida
            {
                Fecha = comida.Fecha,
                TipoComida = comida.TipoComida,
                Estado = comida.Estado,
                RecetaId = comida.RecetaId,
                MotivoNoAsignacion = comida.MotivoNoAsignacion,
                NombreRecetaSnapshot = comida.NombreReceta,
                CostoPorPorcionSnapshot = comida.CostoPorPorcion,
                TiempoPreparacionSnapshot =
                    comida.TiempoPreparacionMinutos,
                PuntajeSeleccion = comida.Puntaje,
                FueRegenerada = comida.FueRegenerada,
                FueRepetidaPorFaltaDeAlternativas =
                    comida.FueRepetidaPorFaltaDeAlternativas,
                ActualizadoEnUtc = ahoraUtc
            })
            .ToList();

        dbContext.MenusSemanales.Add(menu);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new MenuOperacionResultado<MenuSemanalResponse>(
            EstadoOperacionMenu.Exito,
            MapearMenu(menu, plan.Advertencias));
    }

    public async Task<MenuSemanalResponse?> ObtenerActualAsync(
        string usuarioId,
        CancellationToken cancellationToken)
    {
        var menu = await ObtenerMenuPropioAsync(
            usuarioId,
            menu => menu.EsActual == true,
            cancellationToken);

        return menu is null ? null : MapearMenu(menu);
    }

    public async Task<MenuSemanalResponse?> ObtenerPorIdAsync(
        string usuarioId,
        int menuId,
        CancellationToken cancellationToken)
    {
        var menu = await ObtenerMenuPropioAsync(
            usuarioId,
            menu => menu.Id == menuId,
            cancellationToken);

        return menu is null ? null : MapearMenu(menu);
    }

    public async Task<IReadOnlyList<MenuSemanalResumenResponse>> ObtenerHistorialAsync(
        string usuarioId,
        CancellationToken cancellationToken)
    {
        var menus = await dbContext.MenusSemanales
            .AsNoTracking()
            .Where(menu =>
                menu.UsuarioId == usuarioId &&
                menu.Estado == EstadoMenuSemanal.Historico)
            .Include(menu => menu.Comidas)
            .OrderByDescending(menu => menu.GeneradoEnUtc)
            .ToListAsync(cancellationToken);

        return menus
            .Select(menu => new MenuSemanalResumenResponse
            {
                Id = menu.Id,
                FechaInicio = menu.FechaInicio,
                FechaFin = menu.FechaFin,
                Estado = menu.Estado,
                CostoTotal = CalcularCostoTotal(menu),
                EsCostoParcial = EsCostoParcial(menu),
                ComidasNoAsignadas = menu.Comidas.Count(comida =>
                    comida.Estado == EstadoComidaMenu.NoAsignada),
                GeneradoEnUtc = menu.GeneradoEnUtc
            })
            .ToArray();
    }

    public async Task<MenuOperacionResultado<MenuComidaResponse>> RegenerarComidaAsync(
        string usuarioId,
        int menuId,
        int comidaId,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken);

        await menuConcurrenciaService.BloquearUsuarioAsync(
            usuarioId,
            cancellationToken);

        var menu = await dbContext.MenusSemanales
            .Include(item => item.Comidas)
            .SingleOrDefaultAsync(
                item =>
                    item.Id == menuId &&
                    item.UsuarioId == usuarioId &&
                    item.EsActual == true,
                cancellationToken);

        if (menu is null)
        {
            return new MenuOperacionResultado<MenuComidaResponse>(
                EstadoOperacionMenu.NoEncontrado,
                Mensaje: "El menú actual no existe.");
        }

        var comida = menu.Comidas.SingleOrDefault(item => item.Id == comidaId);

        if (comida is null)
        {
            return new MenuOperacionResultado<MenuComidaResponse>(
                EstadoOperacionMenu.NoEncontrado,
                Mensaje: "La comida no pertenece al menú.");
        }

        var perfil = await dbContext.PerfilesUsuarios
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.UsuarioId == usuarioId,
                cancellationToken);

        if (perfil is null)
        {
            return new MenuOperacionResultado<MenuComidaResponse>(
                EstadoOperacionMenu.NoEncontrado,
                Mensaje: "El perfil del usuario no existe.");
        }

        if (!perfil.PresupuestoDiario.HasValue)
        {
            return new MenuOperacionResultado<MenuComidaResponse>(
                EstadoOperacionMenu.Imposible,
                Mensaje: "Completa tu presupuesto diario antes de regenerar una comida.");
        }

        var alternativa = await menuGeneradorService.SeleccionarAlternativaAsync(
            usuarioId,
            menu,
            comida,
            perfil.PresupuestoDiario.Value,
            cancellationToken);

        if (alternativa is null)
        {
            return new MenuOperacionResultado<MenuComidaResponse>(
                EstadoOperacionMenu.Imposible,
                Mensaje:
                    "No existe una alternativa válida para regenerar esta comida.");
        }

        comida.Estado = alternativa.Estado;
        comida.RecetaId = alternativa.RecetaId;
        comida.MotivoNoAsignacion = alternativa.MotivoNoAsignacion;
        comida.NombreRecetaSnapshot = alternativa.NombreReceta;
        comida.CostoPorPorcionSnapshot = alternativa.CostoPorPorcion;
        comida.TiempoPreparacionSnapshot =
            alternativa.TiempoPreparacionMinutos;
        comida.PuntajeSeleccion = alternativa.Puntaje;
        comida.FueRegenerada = true;
        comida.FueRepetidaPorFaltaDeAlternativas =
            alternativa.FueRepetidaPorFaltaDeAlternativas;
        comida.ActualizadoEnUtc = DateTime.UtcNow;

        menu.Estado = menu.Comidas.All(item =>
                item.Estado == EstadoComidaMenu.Asignada)
            ? EstadoMenuSemanal.Activo
            : EstadoMenuSemanal.Incompleto;
        menu.ActualizadoEnUtc = DateTime.UtcNow;
        menu.Version++;

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new MenuOperacionResultado<MenuComidaResponse>(
                EstadoOperacionMenu.Conflicto,
                Mensaje:
                    "El menú fue modificado simultáneamente. Intenta nuevamente.");
        }

        return new MenuOperacionResultado<MenuComidaResponse>(
            EstadoOperacionMenu.Exito,
            MapearComida(comida));
    }

    private Task<MenuSemanal?> ObtenerMenuPropioAsync(
        string usuarioId,
        Expression<Func<MenuSemanal, bool>> filtro,
        CancellationToken cancellationToken)
    {
        return dbContext.MenusSemanales
            .AsNoTracking()
            .Where(menu => menu.UsuarioId == usuarioId)
            .Where(filtro)
            .Include(menu => menu.Comidas)
            .SingleOrDefaultAsync(cancellationToken);
    }

    private static MenuSemanalResponse MapearMenu(
        MenuSemanal menu,
        IReadOnlyList<string>? advertencias = null)
    {
        var comidas = menu.Comidas
            .OrderBy(comida => comida.Fecha)
            .ThenBy(comida => comida.TipoComida)
            .ToArray();

        var dias = comidas
            .GroupBy(comida => comida.Fecha)
            .OrderBy(grupo => grupo.Key)
            .Select(grupo => new DiaMenuResponse
            {
                Fecha = grupo.Key,
                CostoTotalDia = grupo
                    .Where(comida =>
                        comida.Estado == EstadoComidaMenu.Asignada &&
                        comida.CostoPorPorcionSnapshot.HasValue)
                    .Sum(comida => comida.CostoPorPorcionSnapshot!.Value),
                EsCostoParcial = grupo.Any(comida =>
                    comida.Estado == EstadoComidaMenu.NoAsignada ||
                    (comida.Estado == EstadoComidaMenu.Asignada &&
                     !comida.CostoPorPorcionSnapshot.HasValue)),
                Comidas = grupo
                    .OrderBy(comida => comida.TipoComida)
                    .Select(MapearComida)
                    .ToArray()
            })
            .ToArray();

        var comidasNoAsignadas = comidas.Count(comida =>
            comida.Estado == EstadoComidaMenu.NoAsignada);
        var estadoIncompleto = menu.Estado == EstadoMenuSemanal.Incompleto;
        var advertenciasFinales = (advertencias ?? [])
            .Concat(
                comidas.Any(comida =>
                    comida.FueRepetidaPorFaltaDeAlternativas)
                    ? ["Se repitieron recetas por falta de alternativas válidas."]
                    : [])
            .Concat(
                estadoIncompleto
                    ? ["El menú está incompleto; los costos son parciales."]
                    : [])
            .Concat(
                comidas.Any(comida =>
                    comida.Estado == EstadoComidaMenu.Asignada &&
                    !comida.CostoPorPorcionSnapshot.HasValue)
                    ? ["Una o más comidas tienen costo pendiente; el presupuesto no puede garantizarse."]
                    : [])
            .Distinct()
            .ToArray();

        return new MenuSemanalResponse
        {
            Id = menu.Id,
            FechaInicio = menu.FechaInicio,
            FechaFin = menu.FechaFin,
            Estado = menu.Estado,
            PresupuestoDiario = menu.PresupuestoDiarioAplicado,
            CostoTotal = CalcularCostoTotal(menu),
            EsCostoParcial = EsCostoParcial(menu),
            ComidasNoAsignadas = comidasNoAsignadas,
            GeneradoEnUtc = menu.GeneradoEnUtc,
            Dias = dias,
            Advertencias = advertenciasFinales
        };
    }

    private static MenuComidaResponse MapearComida(MenuComida comida)
    {
        return new MenuComidaResponse
        {
            Id = comida.Id,
            Fecha = comida.Fecha,
            TipoComida = comida.TipoComida,
            Estado = comida.Estado,
            RecetaId = comida.RecetaId,
            RecetaNombre = comida.NombreRecetaSnapshot,
            CostoPorPorcion = comida.CostoPorPorcionSnapshot,
            TiempoPreparacionMinutos = comida.TiempoPreparacionSnapshot,
            PuntajeSeleccion = comida.PuntajeSeleccion,
            MotivoNoAsignacion = comida.MotivoNoAsignacion,
            FueRegenerada = comida.FueRegenerada,
            FueRepetidaPorFaltaDeAlternativas =
                comida.FueRepetidaPorFaltaDeAlternativas
        };
    }

    private static decimal CalcularCostoTotal(MenuSemanal menu)
    {
        return menu.Comidas
            .Where(comida =>
                comida.Estado == EstadoComidaMenu.Asignada &&
                comida.CostoPorPorcionSnapshot.HasValue)
            .Sum(comida => comida.CostoPorPorcionSnapshot!.Value);
    }

    private static bool EsCostoParcial(MenuSemanal menu)
    {
        return menu.Estado == EstadoMenuSemanal.Incompleto ||
               menu.Comidas.Any(comida =>
                    comida.Estado == EstadoComidaMenu.NoAsignada ||
                    (comida.Estado == EstadoComidaMenu.Asignada &&
                     !comida.CostoPorPorcionSnapshot.HasValue));
    }
}
