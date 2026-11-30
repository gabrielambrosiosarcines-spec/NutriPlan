using Microsoft.EntityFrameworkCore;
using NutriPlan.Api.Data;
using NutriPlan.Api.Models;

namespace NutriPlan.Api.Services;

public sealed class MenuGeneradorService(NutriPlanDbContext dbContext)
{
    public const string VersionAlgoritmo = "1.2";

    private const int PreferenciaAltaProteinasId = 5;
    private const decimal PesoPreferencias = 0.50m;
    private const decimal PesoVariedad = 0.30m;
    private const decimal PesoTiempo = 0.10m;
    private const decimal PesoPresupuesto = 0.10m;

    public async Task<MenuGeneracionResultado> GenerarAsync(
        string usuarioId,
        DateOnly fechaInicio,
        decimal presupuestoDiario,
        CancellationToken cancellationToken)
    {
        var contexto = await CargarContextoAsync(
            usuarioId,
            presupuestoDiario,
            cancellationToken);

        var comidas = new List<ComidaGenerada>();
        var advertencias = new HashSet<string>();
        var usos = new Dictionary<int, int>();
        var recetasDiaAnterior = new Dictionary<TipoComida, int?>();

        for (var dia = 0; dia < 7; dia++)
        {
            var fecha = fechaInicio.AddDays(dia);
            var seleccion = SeleccionarDia(
                contexto.Candidatos,
                fecha,
                presupuestoDiario,
                usos,
                recetasDiaAnterior);

            comidas.AddRange(seleccion.Comidas);

            if (seleccion.Comidas.Any(comida =>
                    comida.Estado == EstadoComidaMenu.Asignada &&
                    !comida.CostoPorPorcion.HasValue))
            {
                advertencias.Add(
                    "Una o más comidas tienen costo pendiente; el presupuesto no puede garantizarse.");
            }

            foreach (var comida in seleccion.Comidas.Where(item =>
                         item.RecetaId.HasValue))
            {
                var recetaId = comida.RecetaId!.Value;
                usos[recetaId] = usos.GetValueOrDefault(recetaId) + 1;
            }

            recetasDiaAnterior = seleccion.Comidas
                .ToDictionary(
                    comida => comida.TipoComida,
                    comida => comida.RecetaId);

            if (seleccion.RepitioPorFaltaDeAlternativas)
            {
                advertencias.Add(
                    "Se repitieron recetas por falta de alternativas válidas.");
            }

            if (seleccion.Comidas.Any(comida =>
                    comida.Estado == EstadoComidaMenu.NoAsignada))
            {
                advertencias.Add(
                    "Una o más comidas no pudieron asignarse.");
            }
        }

        return new MenuGeneracionResultado
        {
            PresupuestoDiario = presupuestoDiario,
            Comidas = comidas,
            Advertencias = advertencias.ToArray()
        };
    }

    public async Task<ComidaGenerada?> SeleccionarAlternativaAsync(
        string usuarioId,
        MenuSemanal menu,
        MenuComida comidaActual,
        decimal presupuestoDiario,
        CancellationToken cancellationToken)
    {
        var contexto = await CargarContextoAsync(
            usuarioId,
            presupuestoDiario,
            cancellationToken);

        var candidatos = contexto.Candidatos
            .Where(candidato =>
                candidato.Receta.TipoComida == comidaActual.TipoComida &&
                candidato.Receta.Id != comidaActual.RecetaId)
            .ToArray();

        var comidasOtras = menu.Comidas
            .Where(comida =>
                comida.Fecha == comidaActual.Fecha &&
                comida.Id != comidaActual.Id &&
                comida.Estado == EstadoComidaMenu.Asignada)
            .ToArray();
        var costoOtrasComidas = comidasOtras
            .Where(comida => comida.CostoPorPorcionSnapshot.HasValue)
            .Sum(comida => comida.CostoPorPorcionSnapshot!.Value);

        if (costoOtrasComidas > presupuestoDiario)
        {
            return null;
        }

        var candidatosDentroDelPresupuesto = candidatos
            .Where(candidato =>
                !candidato.CostoPorPorcion.HasValue ||
                costoOtrasComidas + candidato.CostoPorPorcion.Value <=
                presupuestoDiario)
            .ToArray();

        if (candidatosDentroDelPresupuesto.Length == 0)
        {
            return null;
        }

        var usados = menu.Comidas
            .Where(comida =>
                comida.Id != comidaActual.Id &&
                comida.RecetaId.HasValue)
            .GroupBy(comida => comida.RecetaId!.Value)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Count());

        var recetasAnteriorYSiguiente = menu.Comidas
            .Where(comida =>
                comida.TipoComida == comidaActual.TipoComida &&
                comida.RecetaId.HasValue &&
                Math.Abs(comida.Fecha.DayNumber - comidaActual.Fecha.DayNumber) == 1)
            .Select(comida => comida.RecetaId!.Value)
            .ToHashSet();

        var sinRepeticionConsecutiva = candidatosDentroDelPresupuesto
            .Where(candidato =>
                !recetasAnteriorYSiguiente.Contains(candidato.Receta.Id))
            .ToArray();

        var candidatosFinales = sinRepeticionConsecutiva.Length > 0
            ? sinRepeticionConsecutiva
            : candidatosDentroDelPresupuesto;

        var candidatoSeleccionado = candidatosFinales
            .OrderByDescending(candidato =>
                CalcularPuntaje(
                    candidato,
                    usados.GetValueOrDefault(candidato.Receta.Id),
                    SumarCostos(
                        costoOtrasComidas,
                        candidato.CostoPorPorcion),
                    presupuestoDiario))
            .ThenBy(candidato => candidato.Receta.Id)
            .First();

        var fueRepetida = sinRepeticionConsecutiva.Length == 0;
        var puntaje = CalcularPuntaje(
            candidatoSeleccionado,
            usados.GetValueOrDefault(candidatoSeleccionado.Receta.Id),
            SumarCostos(
                costoOtrasComidas,
                candidatoSeleccionado.CostoPorPorcion),
            presupuestoDiario);

        return CrearComidaGenerada(
            comidaActual.Fecha,
            comidaActual.TipoComida,
            candidatoSeleccionado,
            puntaje,
            fueRepetida,
            fueRegenerada: true);
    }

    private async Task<MenuGeneradorContexto> CargarContextoAsync(
        string usuarioId,
        decimal presupuestoDiario,
        CancellationToken cancellationToken)
    {
        var preferenciasIds = await dbContext.UsuariosPreferenciasAlimentos
            .AsNoTracking()
            .Where(relacion => relacion.UsuarioId == usuarioId)
            .Select(relacion => relacion.PreferenciaAlimentoId)
            .ToListAsync(cancellationToken);

        var alimentosExcluidosIds = await dbContext.UsuariosAlimentosExcluidos
            .AsNoTracking()
            .Where(relacion => relacion.UsuarioId == usuarioId)
            .Select(relacion => relacion.AlimentoId)
            .ToHashSetAsync(cancellationToken);

        var restricciones = await dbContext.UsuariosPreferenciasAlimentarias
            .AsNoTracking()
            .Where(relacion => relacion.UsuarioId == usuarioId)
            .Select(relacion => new RestriccionUsuario(
                relacion.PreferenciaAlimentariaId,
                relacion.PreferenciaAlimentaria.Nombre))
            .ToListAsync(cancellationToken);

        var priorizaProteinas = restricciones.Any(restriccion =>
            restriccion.Id == PreferenciaAltaProteinasId);

        var mapeosPreferencias = await dbContext.AlimentosPreferenciasAlimentos
            .AsNoTracking()
            .Where(relacion =>
                preferenciasIds.Contains(relacion.PreferenciaAlimentoId))
            .ToListAsync(cancellationToken);

        var recetas = await dbContext.Recetas
            .AsNoTracking()
            .AsSplitQuery()
            .Include(receta => receta.Ingredientes)
            .Include(receta => receta.RestriccionesAlimentarias)
            .Include(receta => receta.InformacionNutricional)
            .ToListAsync(cancellationToken);

        var candidatos = recetas
            .Where(receta => EsCompatible(
                receta,
                restricciones,
                alimentosExcluidosIds))
            .Select(receta => CrearCandidato(
                receta,
                preferenciasIds,
                mapeosPreferencias,
                priorizaProteinas))
            .ToList();

        if (priorizaProteinas && candidatos.Count > 0)
        {
            var proteinaMaxima = candidatos.Max(candidato =>
                candidato.Receta.InformacionNutricional
                    ?.ProteinaGramosPorPorcion ?? 0m);

            foreach (var candidato in candidatos)
            {
                candidato.PuntajeProteinas = proteinaMaxima <= 0
                    ? 0m
                    : Math.Clamp(
                        (candidato.Receta.InformacionNutricional
                            ?.ProteinaGramosPorPorcion ?? 0m) /
                        proteinaMaxima,
                        0m,
                        1m);
            }
        }

        var tiemposDisponibles = candidatos
            .Where(candidato => candidato.Receta.TiempoPreparacionMinutos.HasValue)
            .Select(candidato => candidato.Receta.TiempoPreparacionMinutos!.Value)
            .ToArray();
        var tiempoMinimo = tiemposDisponibles.Length == 0
            ? 0
            : tiemposDisponibles.Min();
        var tiempoMaximo = tiemposDisponibles.Length == 0
            ? 0
            : tiemposDisponibles.Max();

        foreach (var candidato in candidatos)
        {
            candidato.PuntajeTiempo =
                !candidato.Receta.TiempoPreparacionMinutos.HasValue
                    ? 0m
                    : tiempoMinimo == tiempoMaximo
                        ? 1m
                        : 1m -
                          ((candidato.Receta.TiempoPreparacionMinutos.Value -
                            tiempoMinimo) /
                           (decimal)(tiempoMaximo - tiempoMinimo));
        }

        return new MenuGeneradorContexto
        {
            PresupuestoDiario = presupuestoDiario,
            Candidatos = candidatos
        };
    }

    private static bool EsCompatible(
        Receta receta,
        IReadOnlyList<RestriccionUsuario> restricciones,
        IReadOnlySet<int> alimentosExcluidosIds)
    {
        if (receta.Ingredientes.Any(ingrediente =>
                alimentosExcluidosIds.Contains(ingrediente.AlimentoId)))
        {
            return false;
        }

        foreach (var restriccion in restricciones.Where(restriccion =>
                     restriccion.Id != PreferenciaAltaProteinasId))
        {
            var compatibilidad = receta.RestriccionesAlimentarias
                .SingleOrDefault(item =>
                    item.PreferenciaAlimentariaId == restriccion.Id);

            if (compatibilidad?.Estado != EstadoCompatibilidad.Compatible)
            {
                return false;
            }

        }

        return true;
    }

    private static MenuCandidato CrearCandidato(
        Receta receta,
        IReadOnlyCollection<int> preferenciasIds,
        IReadOnlyCollection<AlimentoPreferenciaAlimento> mapeos,
        bool priorizaProteinas)
    {
        var alimentosDePreferencias = mapeos
            .Where(mapeo => receta.Ingredientes.Any(ingrediente =>
                ingrediente.AlimentoId == mapeo.AlimentoId))
            .Select(mapeo => mapeo.PreferenciaAlimentoId)
            .Distinct()
            .Count();

        var puntajePreferencias = preferenciasIds.Count == 0
            ? 0m
            : alimentosDePreferencias / (decimal)preferenciasIds.Count;

        return new MenuCandidato
        {
            Receta = receta,
            CostoPorPorcion = receta.CostoEstimado.HasValue
                ? receta.CostoEstimado.Value / receta.Porciones
                : null,
            PuntajePreferencias = puntajePreferencias,
            PriorizaProteinas = priorizaProteinas
        };
    }

    private static SeleccionDia SeleccionarDia(
        IReadOnlyList<MenuCandidato> candidatos,
        DateOnly fecha,
        decimal presupuestoDiario,
        IReadOnlyDictionary<int, int> usos,
        IReadOnlyDictionary<TipoComida, int?> recetasDiaAnterior)
    {
        var desayuno = candidatos
            .Where(candidato => candidato.Receta.TipoComida == TipoComida.Desayuno)
            .ToArray();
        var almuerzo = candidatos
            .Where(candidato => candidato.Receta.TipoComida == TipoComida.Almuerzo)
            .ToArray();
        var cena = candidatos
            .Where(candidato => candidato.Receta.TipoComida == TipoComida.Cena)
            .ToArray();

        var combinaciones = new List<CombinacionDia>();

        foreach (var desayunoOpcion in Opciones(desayuno))
        foreach (var almuerzoOpcion in Opciones(almuerzo))
        foreach (var cenaOpcion in Opciones(cena))
        {
            var opciones = new[]
            {
                desayunoOpcion,
                almuerzoOpcion,
                cenaOpcion
            };

            var costos = opciones
                .Where(opcion => opcion is not null)
                .Select(opcion => opcion!.CostoPorPorcion)
                .ToArray();
            var costoConocido = costos
                .Where(item => item.HasValue)
                .Sum(item => item!.Value);
            var costo = costos.All(item => item.HasValue)
                ? costoConocido
                : (decimal?)null;

            var cantidadAsignada = opciones.Count(opcion => opcion is not null);

            if (cantidadAsignada == 0 ||
                costoConocido > presupuestoDiario)
            {
                continue;
            }

            var repeticionesConsecutivas = 0;

            if (EsRepeticion(desayunoOpcion, TipoComida.Desayuno))
            {
                repeticionesConsecutivas++;
            }

            if (EsRepeticion(almuerzoOpcion, TipoComida.Almuerzo))
            {
                repeticionesConsecutivas++;
            }

            if (EsRepeticion(cenaOpcion, TipoComida.Cena))
            {
                repeticionesConsecutivas++;
            }

            var puntaje = opciones
                .Where(opcion => opcion is not null)
                .Average(opcion => CalcularPuntaje(
                    opcion!,
                    usos.GetValueOrDefault(opcion!.Receta.Id),
                    costo,
                    presupuestoDiario));

            combinaciones.Add(new CombinacionDia
            {
                Desayuno = desayunoOpcion,
                Almuerzo = almuerzoOpcion,
                Cena = cenaOpcion,
                CantidadAsignada = cantidadAsignada,
                RepeticionesConsecutivas = repeticionesConsecutivas,
                Puntaje = puntaje
            });
        }

        var combinacionCompleta = combinaciones
            .Where(combinacion => combinacion.CantidadAsignada == 3)
            .ToList();

        var candidatas = combinacionCompleta.Count > 0
            ? combinacionCompleta
            : combinaciones
                .GroupBy(combinacion => combinacion.CantidadAsignada)
                .OrderByDescending(grupo => grupo.Key)
                .FirstOrDefault()
                ?.ToList() ?? [];

        if (combinacionCompleta.Any(combinacion =>
                combinacion.RepeticionesConsecutivas == 0))
        {
            candidatas = combinacionCompleta
                .Where(combinacion =>
                    combinacion.RepeticionesConsecutivas == 0)
                .ToList();
        }

        var elegida = candidatas
            .OrderBy(combinacion => combinacion.RepeticionesConsecutivas)
            .ThenByDescending(combinacion => combinacion.Puntaje)
            .ThenBy(combinacion => IdOrden(combinacion))
            .FirstOrDefault();

        var comidas = new[]
        {
            CrearComida(
                fecha,
                TipoComida.Desayuno,
                elegida?.Desayuno,
                desayuno.Length,
                EsRepeticion(elegida?.Desayuno, TipoComida.Desayuno),
                usos,
                presupuestoDiario),
            CrearComida(
                fecha,
                TipoComida.Almuerzo,
                elegida?.Almuerzo,
                almuerzo.Length,
                EsRepeticion(elegida?.Almuerzo, TipoComida.Almuerzo),
                usos,
                presupuestoDiario),
            CrearComida(
                fecha,
                TipoComida.Cena,
                elegida?.Cena,
                cena.Length,
                EsRepeticion(elegida?.Cena, TipoComida.Cena),
                usos,
                presupuestoDiario)
        };

        return new SeleccionDia
        {
            Comidas = comidas,
            RepitioPorFaltaDeAlternativas =
                elegida?.RepeticionesConsecutivas > 0 &&
                !combinacionCompleta.Any(combinacion =>
                    combinacion.RepeticionesConsecutivas == 0)
        };

        bool EsRepeticion(
            MenuCandidato? candidato,
            TipoComida tipoComida)
        {
            return candidato is not null &&
                   recetasDiaAnterior.GetValueOrDefault(tipoComida) ==
                   candidato.Receta.Id;
        }
    }

    private static IEnumerable<MenuCandidato?> Opciones(
        IReadOnlyList<MenuCandidato> candidatos)
    {
        if (candidatos.Count == 0)
        {
            yield return null;
            yield break;
        }

        foreach (var candidato in candidatos)
        {
            yield return candidato;
        }

        yield return null;
    }

    private static ComidaGenerada CrearComida(
        DateOnly fecha,
        TipoComida tipoComida,
        MenuCandidato? candidato,
        int cantidadCandidatos,
        bool fueRepetida,
        IReadOnlyDictionary<int, int> usos,
        decimal presupuestoDiario)
    {
        if (candidato is null)
        {
            return new ComidaGenerada
            {
                Fecha = fecha,
                TipoComida = tipoComida,
                Estado = EstadoComidaMenu.NoAsignada,
                MotivoNoAsignacion = cantidadCandidatos == 0
                    ? "SinRecetasCompatibles"
                    : "PresupuestoInsuficiente"
            };
        }

        var puntaje = CalcularPuntaje(
            candidato,
            usos.GetValueOrDefault(candidato.Receta.Id),
            candidato.CostoPorPorcion,
            presupuestoDiario);

        return CrearComidaGenerada(
            fecha,
            tipoComida,
            candidato,
            puntaje,
            fueRepetida,
            fueRegenerada: false);
    }

    private static ComidaGenerada CrearComidaGenerada(
        DateOnly fecha,
        TipoComida tipoComida,
        MenuCandidato candidato,
        decimal puntaje,
        bool fueRepetida,
        bool fueRegenerada)
    {
        return new ComidaGenerada
        {
            Fecha = fecha,
            TipoComida = tipoComida,
            Estado = EstadoComidaMenu.Asignada,
            RecetaId = candidato.Receta.Id,
            NombreReceta = candidato.Receta.Nombre,
            CostoPorPorcion = candidato.CostoPorPorcion,
            TiempoPreparacionMinutos =
                candidato.Receta.TiempoPreparacionMinutos,
            Puntaje = puntaje,
            FueRegenerada = fueRegenerada,
            FueRepetidaPorFaltaDeAlternativas = fueRepetida
        };
    }

    private static decimal CalcularPuntaje(
        MenuCandidato candidato,
        int usos,
        decimal? costoDia,
        decimal presupuestoDiario)
    {
        var puntajeVariedad = 1m / (1m + usos);
        var puntajePresupuesto = !costoDia.HasValue ||
                                presupuestoDiario <= 0
            ? 0m
            : Math.Clamp(
                (presupuestoDiario - costoDia.Value) / presupuestoDiario,
                0m,
                1m);

        var puntajePreferencias = candidato.PriorizaProteinas
            ? (candidato.PuntajePreferencias + candidato.PuntajeProteinas) / 2m
            : candidato.PuntajePreferencias;

        return puntajePreferencias * PesoPreferencias +
               puntajeVariedad * PesoVariedad +
               candidato.PuntajeTiempo * PesoTiempo +
               puntajePresupuesto * PesoPresupuesto;
    }

    private static decimal? SumarCostos(
        decimal costoConocido,
        decimal? costoAdicional)
    {
        return costoAdicional.HasValue
            ? costoConocido + costoAdicional.Value
            : null;
    }

    private static int IdOrden(CombinacionDia combinacion)
    {
        return combinacion.Desayuno?.Receta.Id ??
               combinacion.Almuerzo?.Receta.Id ??
               combinacion.Cena?.Receta.Id ??
               int.MaxValue;
    }

    private sealed class MenuGeneradorContexto
    {
        public decimal PresupuestoDiario { get; init; }

        public IReadOnlyList<MenuCandidato> Candidatos { get; init; } = [];
    }

    private sealed class MenuCandidato
    {
        public Receta Receta { get; init; } = null!;

        public decimal? CostoPorPorcion { get; init; }

        public decimal PuntajePreferencias { get; init; }

        public bool PriorizaProteinas { get; init; }

        public decimal PuntajeProteinas { get; set; }

        public decimal PuntajeTiempo { get; set; }
    }

    private sealed record RestriccionUsuario(int Id, string Nombre);

    private sealed class CombinacionDia
    {
        public MenuCandidato? Desayuno { get; init; }

        public MenuCandidato? Almuerzo { get; init; }

        public MenuCandidato? Cena { get; init; }

        public int CantidadAsignada { get; init; }

        public int RepeticionesConsecutivas { get; init; }

        public decimal Puntaje { get; init; }
    }

    private sealed class SeleccionDia
    {
        public IReadOnlyList<ComidaGenerada> Comidas { get; init; } = [];

        public bool RepitioPorFaltaDeAlternativas { get; init; }
    }
}
