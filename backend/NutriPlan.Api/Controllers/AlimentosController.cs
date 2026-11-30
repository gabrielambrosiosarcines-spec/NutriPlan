using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriPlan.Api.DTOs.Catalogo;
using NutriPlan.Api.Services;

namespace NutriPlan.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/alimentos")]
public sealed class AlimentosController(AlimentoService alimentoService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AlimentoResponse>>> ObtenerTodos(
        [FromQuery] AlimentosQuery query,
        CancellationToken cancellationToken)
    {
        var alimentos = await alimentoService.ObtenerTodosAsync(
            query,
            cancellationToken);

        return Ok(alimentos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlimentoResponse>> ObtenerPorId(
        int id,
        CancellationToken cancellationToken)
    {
        var alimento = await alimentoService.ObtenerPorIdAsync(
            id,
            cancellationToken);

        return alimento is null ? NotFound() : Ok(alimento);
    }
}
