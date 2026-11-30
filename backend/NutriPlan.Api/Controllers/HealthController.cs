using Microsoft.AspNetCore.Mvc;
using NutriPlan.Api.Data;

namespace NutriPlan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController(
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var connectionString = configuration.GetConnectionString("MySql");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return Ok(new
            {
                status = "ok",
                database = "not-configured"
            });
        }

        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetService<NutriPlanDbContext>();

        if (dbContext is null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                status = "error",
                database = "not-registered"
            });
        }

        try
        {
            var canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);

            return canConnect
                ? Ok(new { status = "ok", database = "connected" })
                : StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    status = "degraded",
                    database = "unavailable"
                });
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                status = "degraded",
                database = "unavailable"
            });
        }
    }
}
