namespace NutriPlan.Api.Services;

public sealed class UnidadMedidaService
{
    private static readonly IReadOnlyDictionary<string, string> AliasUnidades =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["g"] = "g",
            ["gr"] = "g",
            ["gramo"] = "g",
            ["gramos"] = "g",
            ["ml"] = "ml",
            ["mililitro"] = "ml",
            ["mililitros"] = "ml",
            ["unidad"] = "unidad",
            ["unidades"] = "unidad",
            ["kg"] = "kg",
            ["kilo"] = "kg",
            ["kilos"] = "kg",
            ["kilogramo"] = "kg",
            ["kilogramos"] = "kg",
            ["l"] = "l",
            ["litro"] = "l",
            ["litros"] = "l"
        };

    public string Normalizar(string unidadMedida)
    {
        var unidadNormalizada = string.Join(
            ' ',
            unidadMedida
                .Trim()
                .ToLowerInvariant()
                .Split(
                    (char[]?)null,
                    StringSplitOptions.RemoveEmptyEntries));

        return AliasUnidades.TryGetValue(
            unidadNormalizada,
            out var alias)
            ? alias
            : unidadNormalizada;
    }
}
