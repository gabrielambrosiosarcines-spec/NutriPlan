using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriPlan.Api.DTOs.Preferencias;
using NutriPlan.Api.Services;

namespace NutriPlan.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/preferencias")]
public sealed class PreferenciasController(
    PreferenciaAlimentariaService preferenciaService) : ControllerBase
{
    [HttpGet("disponibles")]
    public async Task<ActionResult<IReadOnlyList<PreferenciaAlimentariaResponse>>> ObtenerDisponibles(
        CancellationToken cancellationToken)
    {
        var preferencias = await preferenciaService.ObtenerDisponiblesAsync(
            cancellationToken);

        return Ok(preferencias);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PreferenciaAlimentariaResponse>>> ObtenerDelUsuario(
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var preferencias = await preferenciaService.ObtenerDelUsuarioAsync(
            usuarioId,
            cancellationToken);

        return Ok(preferencias);
    }

    [HttpPost]
    public async Task<IActionResult> Agregar(
        AgregarPreferenciaRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var resultado = await preferenciaService.AgregarAsync(
            usuarioId,
            request.PreferenciaAlimentariaId,
            cancellationToken);

        return resultado.Estado switch
        {
            EstadoRelacion.NoEncontrada => NotFound(new
            {
                error = "La preferencia alimentaria no existe."
            }),
            EstadoRelacion.Duplicada => Conflict(new
            {
                error = "La preferencia ya está asociada al usuario."
            }),
            _ => StatusCode(StatusCodes.Status201Created, resultado.Datos)
        };
    }

    [HttpDelete("{preferenciaId:int}")]
    public async Task<IActionResult> Eliminar(
        int preferenciaId,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var resultado = await preferenciaService.EliminarAsync(
            usuarioId,
            preferenciaId,
            cancellationToken);

        return resultado.Estado == EstadoRelacion.NoEncontrada
            ? NotFound()
            : NoContent();
    }

    private string? ObtenerUsuarioId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
