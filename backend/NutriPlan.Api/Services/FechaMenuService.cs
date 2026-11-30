namespace NutriPlan.Api.Services;

public sealed class FechaMenuService
{
    private const string ZonaHorariaWindows = "SA Pacific Standard Time";
    private const string ZonaHorariaIana = "America/Lima";

    public DateOnly ObtenerFechaInicio(DateOnly? fechaSolicitada)
    {
        var fecha = fechaSolicitada ?? ObtenerFechaLocalPeru();
        var diasDesdeLunes = ((int)fecha.DayOfWeek + 6) % 7;

        return fecha.AddDays(-diasDesdeLunes);
    }

    private static DateOnly ObtenerFechaLocalPeru()
    {
        var zonaHoraria = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows()
                ? ZonaHorariaWindows
                : ZonaHorariaIana);

        var fechaPeru = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.UtcNow,
            zonaHoraria);

        return DateOnly.FromDateTime(fechaPeru);
    }
}
