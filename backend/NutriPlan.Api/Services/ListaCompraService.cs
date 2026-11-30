using System.Data;
using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.DTOs.ListasCompras;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class ListaCompraService(
    NutriPlanDbContext dbContext,
    MenuConcurrenciaService menuConcurrenciaService,
    UnidadMedidaService unidadMedidaService)
{
    public async Task<ListaCompraOperacionResultado<ListaCompraResponse>> GenerarAsync(
        string usuarioId,
        int menuId,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken);

        await menuConcurrenciaService.BloquearUsuarioAsync(
            usuarioId,
            cancellationToken);

        var menu = await dbContext.MenusSemanales
            .SingleOrDefaultAsync(
                item => item.Id == menuId && item.UsuarioId == usuarioId,
                cancellationToken);

        if (menu is null)
        {
            return new ListaCompraOperacionResultado<ListaCompraResponse>(
                EstadoOperacionListaCompra.NoEncontrado,
                Mensaje: "El menú semanal no existe.");
        }

        var lista = await dbContext.ListasCompras
            .Include(item => item.Items)
            .SingleOrDefaultAsync(
                item => item.MenuSemanalId == menuId,
                cancellationToken);

        if (lista is not null &&
            lista.VersionMenuGenerada == menu.Version)
        {
            await transaction.CommitAsync(cancellationToken);

            return new ListaCompraOperacionResultado<ListaCompraResponse>(
                EstadoOperacionListaCompra.Exito,
                MapearLista(lista, menu));
        }

        var ingredientes = await ObtenerIngredientesAsync(
            menuId,
            cancellationToken);

        var validacion = ValidarIngredientes(ingredientes);

        if (validacion is not null)
        {
            return new ListaCompraOperacionResultado<ListaCompraResponse>(
                EstadoOperacionListaCompra.Validacion,
                Mensaje: validacion);
        }

        var ingredientesAgrupados = AgruparIngredientes(ingredientes);
        var ahoraUtc = DateTime.UtcNow;

        if (lista is null)
        {
            lista = new ListaCompra
            {
                MenuSemanalId = menu.Id,
                VersionMenuGenerada = menu.Version,
                EsParcial = menu.Estado == EstadoMenuSemanal.Incompleto,
                GeneradaEnUtc = ahoraUtc,
                ActualizadaEnUtc = ahoraUtc,
                Version = 1,
                Items = ingredientesAgrupados
                    .Select(ingrediente => CrearItem(
                        ingrediente,
                        ahoraUtc))
                    .ToList()
            };

            dbContext.ListasCompras.Add(lista);
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new ListaCompraOperacionResultado<ListaCompraResponse>(
                EstadoOperacionListaCompra.Creada,
                MapearLista(lista, menu));
        }

        SincronizarItems(lista, ingredientesAgrupados, ahoraUtc);

        lista.VersionMenuGenerada = menu.Version;
        lista.EsParcial = menu.Estado == EstadoMenuSemanal.Incompleto;
        lista.ActualizadaEnUtc = ahoraUtc;
        lista.Version++;

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new ListaCompraOperacionResultado<ListaCompraResponse>(
                EstadoOperacionListaCompra.Conflicto,
                Mensaje:
                    "La lista de compras fue modificada simultáneamente. Intenta nuevamente.");
        }

        return new ListaCompraOperacionResultado<ListaCompraResponse>(
            EstadoOperacionListaCompra.Exito,
            MapearLista(lista, menu));
    }

    public async Task<ListaCompraOperacionResultado<ListaCompraResponse>> ObtenerAsync(
        string usuarioId,
        int menuId,
        CancellationToken cancellationToken)
    {
        var menu = await dbContext.MenusSemanales
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.Id == menuId && item.UsuarioId == usuarioId,
                cancellationToken);

        if (menu is null)
        {
            return new ListaCompraOperacionResultado<ListaCompraResponse>(
                EstadoOperacionListaCompra.NoEncontrado,
                Mensaje: "El menú semanal no existe.");
        }

        var lista = await dbContext.ListasCompras
            .AsNoTracking()
            .Include(item => item.Items)
            .SingleOrDefaultAsync(
                item => item.MenuSemanalId == menuId,
                cancellationToken);

        return lista is null
            ? new ListaCompraOperacionResultado<ListaCompraResponse>(
                EstadoOperacionListaCompra.NoEncontrado,
                Mensaje: "La lista de compras no existe.")
            : new ListaCompraOperacionResultado<ListaCompraResponse>(
                EstadoOperacionListaCompra.Exito,
                MapearLista(lista, menu));
    }

    public async Task<ListaCompraOperacionResultado<ItemListaCompraResponse>> ActualizarEstadoAsync(
        string usuarioId,
        int listaId,
        int itemId,
        ActualizarEstadoItemListaCompraRequest request,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken);

        await menuConcurrenciaService.BloquearUsuarioAsync(
            usuarioId,
            cancellationToken);

        var item = await dbContext.ItemsListasCompras
            .Include(elemento => elemento.ListaCompra)
                .ThenInclude(lista => lista.MenuSemanal)
            .SingleOrDefaultAsync(
                elemento =>
                    elemento.Id == itemId &&
                    elemento.ListaCompraId == listaId &&
                    elemento.ListaCompra.MenuSemanal.UsuarioId == usuarioId,
                cancellationToken);

        if (item is null)
        {
            return new ListaCompraOperacionResultado<ItemListaCompraResponse>(
                EstadoOperacionListaCompra.NoEncontrado,
                Mensaje: "El elemento de la lista de compras no existe.");
        }

        var nuevoEstado = request.Comprado
            ? EstadoItemListaCompra.Comprado
            : EstadoItemListaCompra.Pendiente;

        if (item.Estado != nuevoEstado)
        {
            item.Estado = nuevoEstado;
            item.Version++;
        }

        item.ActualizadoEnUtc = DateTime.UtcNow;
        item.ListaCompra.ActualizadaEnUtc = item.ActualizadoEnUtc;
        item.ListaCompra.Version++;

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new ListaCompraOperacionResultado<ItemListaCompraResponse>(
                EstadoOperacionListaCompra.Conflicto,
                Mensaje:
                    "El elemento de la lista fue modificado simultáneamente. Intenta nuevamente.");
        }

        return new ListaCompraOperacionResultado<ItemListaCompraResponse>(
            EstadoOperacionListaCompra.Exito,
            MapearItem(item));
    }

    private async Task<IReadOnlyList<IngredienteOrigen>> ObtenerIngredientesAsync(
        int menuId,
        CancellationToken cancellationToken)
    {
        var comidasAsignadasSinReceta = await dbContext.MenuComidas
            .AsNoTracking()
            .AnyAsync(
                comida =>
                    comida.MenuSemanalId == menuId &&
                    comida.Estado == EstadoComidaMenu.Asignada &&
                    !comida.RecetaId.HasValue,
                cancellationToken);

        if (comidasAsignadasSinReceta)
        {
            return
            [
                new IngredienteOrigen
                {
                    MotivoError =
                        "Una comida asignada no tiene una receta asociada."
                }
            ];
        }

        return await dbContext.MenuComidas
            .AsNoTracking()
            .Where(comida =>
                comida.MenuSemanalId == menuId &&
                comida.Estado == EstadoComidaMenu.Asignada &&
                comida.RecetaId.HasValue)
            .SelectMany(comida =>
                comida.Receta!.Ingredientes.Select(ingrediente =>
                    new IngredienteOrigen
                    {
                        AlimentoId = ingrediente.AlimentoId,
                        NombreAlimento = ingrediente.Alimento.Nombre,
                        Cantidad = ingrediente.Cantidad,
                        UnidadMedida = ingrediente.UnidadMedida
                    }))
            .ToListAsync(cancellationToken);
    }

    private string? ValidarIngredientes(
        IReadOnlyList<IngredienteOrigen> ingredientes)
    {
        var motivoError = ingredientes
            .FirstOrDefault(ingrediente => ingrediente.MotivoError is not null)
            ?.MotivoError;

        if (motivoError is not null)
        {
            return $"No se puede generar la lista: {motivoError}";
        }

        if (ingredientes.Any(ingrediente => ingrediente.Cantidad <= 0m))
        {
            return
                "No se puede generar la lista: todos los ingredientes deben tener cantidades positivas.";
        }

        if (ingredientes.Any(ingrediente =>
                string.IsNullOrWhiteSpace(ingrediente.UnidadMedida)))
        {
            return
                "No se puede generar la lista: todos los ingredientes deben tener una unidad válida.";
        }

        return null;
    }

    private IReadOnlyList<IngredienteAgrupado> AgruparIngredientes(
        IReadOnlyList<IngredienteOrigen> ingredientes)
    {
        return ingredientes
            .Select(ingrediente => new
            {
                Ingrediente = ingrediente,
                UnidadNormalizada = unidadMedidaService.Normalizar(
                    ingrediente.UnidadMedida)
            })
            .GroupBy(item => new
            {
                item.Ingrediente.AlimentoId,
                item.UnidadNormalizada
            })
            .Select(grupo => new IngredienteAgrupado
            {
                AlimentoId = grupo.Key.AlimentoId,
                NombreAlimento = grupo
                    .Select(item => item.Ingrediente.NombreAlimento)
                    .First(),
                Cantidad = grupo.Sum(item => item.Ingrediente.Cantidad),
                UnidadMedida = grupo.Key.UnidadNormalizada
            })
            .OrderBy(item => item.NombreAlimento)
            .ThenBy(item => item.UnidadMedida)
            .ThenBy(item => item.AlimentoId)
            .ToArray();
    }

    private static ItemListaCompra CrearItem(
        IngredienteAgrupado ingrediente,
        DateTime ahoraUtc)
    {
        return new ItemListaCompra
        {
            AlimentoId = ingrediente.AlimentoId,
            NombreAlimentoSnapshot = ingrediente.NombreAlimento,
            Cantidad = ingrediente.Cantidad,
            UnidadMedida = ingrediente.UnidadMedida,
            Estado = EstadoItemListaCompra.Pendiente,
            ActualizadoEnUtc = ahoraUtc,
            Version = 1
        };
    }

    private static void SincronizarItems(
        ListaCompra lista,
        IReadOnlyList<IngredienteAgrupado> ingredientesAgrupados,
        DateTime ahoraUtc)
    {
        var existentes = lista.Items.ToDictionary(
            item => CrearClave(item.AlimentoId, item.UnidadMedida),
            StringComparer.Ordinal);
        var clavesConservadas = new HashSet<string>(StringComparer.Ordinal);

        foreach (var ingrediente in ingredientesAgrupados)
        {
            var clave = CrearClave(
                ingrediente.AlimentoId,
                ingrediente.UnidadMedida);
            clavesConservadas.Add(clave);

            if (existentes.TryGetValue(clave, out var itemExistente))
            {
                if (itemExistente.Cantidad != ingrediente.Cantidad ||
                    itemExistente.NombreAlimentoSnapshot !=
                    ingrediente.NombreAlimento)
                {
                    itemExistente.Cantidad = ingrediente.Cantidad;
                    itemExistente.NombreAlimentoSnapshot =
                        ingrediente.NombreAlimento;
                    itemExistente.ActualizadoEnUtc = ahoraUtc;
                    itemExistente.Version++;
                }

                continue;
            }

            lista.Items.Add(CrearItem(ingrediente, ahoraUtc));
        }

        foreach (var itemObsoleto in lista.Items
                     .Where(item =>
                         !clavesConservadas.Contains(
                             CrearClave(
                                 item.AlimentoId,
                                 item.UnidadMedida)))
                     .ToArray())
        {
            lista.Items.Remove(itemObsoleto);
        }
    }

    private static string CrearClave(
        int alimentoId,
        string unidadMedida)
    {
        return $"{alimentoId}:{unidadMedida}";
    }

    private static ListaCompraResponse MapearLista(
        ListaCompra lista,
        MenuSemanal menu)
    {
        return new ListaCompraResponse
        {
            Id = lista.Id,
            MenuSemanalId = lista.MenuSemanalId,
            VersionMenuGenerada = lista.VersionMenuGenerada,
            EsParcial = lista.EsParcial,
            MenuIncompleto = menu.Estado == EstadoMenuSemanal.Incompleto,
            EstaDesactualizada =
                lista.VersionMenuGenerada != menu.Version,
            GeneradaEnUtc = lista.GeneradaEnUtc,
            ActualizadaEnUtc = lista.ActualizadaEnUtc,
            Items = lista.Items
                .OrderBy(item => item.NombreAlimentoSnapshot)
                .ThenBy(item => item.UnidadMedida)
                .ThenBy(item => item.Id)
                .Select(MapearItem)
                .ToArray()
        };
    }

    private static ItemListaCompraResponse MapearItem(
        ItemListaCompra item)
    {
        return new ItemListaCompraResponse
        {
            Id = item.Id,
            AlimentoId = item.AlimentoId,
            AlimentoNombre = item.NombreAlimentoSnapshot,
            Cantidad = item.Cantidad,
            UnidadMedida = item.UnidadMedida,
            Comprado = item.Estado == EstadoItemListaCompra.Comprado
        };
    }

    private sealed class IngredienteOrigen
    {
        public int AlimentoId { get; init; }

        public string NombreAlimento { get; init; } = string.Empty;

        public decimal Cantidad { get; init; }

        public string UnidadMedida { get; init; } = string.Empty;

        public string? MotivoError { get; init; }
    }

    private sealed class IngredienteAgrupado
    {
        public int AlimentoId { get; init; }

        public string NombreAlimento { get; init; } = string.Empty;

        public decimal Cantidad { get; init; }

        public string UnidadMedida { get; init; } = string.Empty;
    }
}
