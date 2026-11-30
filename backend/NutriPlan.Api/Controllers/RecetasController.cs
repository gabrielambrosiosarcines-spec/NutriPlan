using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriPlan.Api.DTOs.Catalogo;
using NutriPlan.Api.Services;

namespace NutriPlan.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/recetas")]
public sealed class RecetasController(RecetaService recetaService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RecetaListaResponse>>> ObtenerTodas(
        [FromQuery] RecetasQuery query,
        CancellationToken cancellationToken)
    {
        var recetas = await recetaService.ObtenerTodasAsync(
            query,
            cancellationToken);

        return Ok(recetas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RecetaDetalleResponse>> ObtenerPorId(
        int id,
        CancellationToken cancellationToken)
    {
        var receta = await recetaService.ObtenerPorIdAsync(
            id,
            cancellationToken);

        return receta is null ? NotFound() : Ok(receta);
    }
}
