using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriPlan.Api.DTOs.Preferencias;
using NutriPlan.Api.Services;

namespace NutriPlan.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/alimentos-excluidos")]
public sealed class AlimentosExcluidosController(
    AlimentoExcluidoService alimentoExcluidoService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AlimentoExcluidoResponse>>> Obtener(
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var alimentos = await alimentoExcluidoService.ObtenerDelUsuarioAsync(
            usuarioId,
            cancellationToken);

        return Ok(alimentos);
    }

    [HttpPost]
    public async Task<IActionResult> Agregar(
        AgregarAlimentoExcluidoRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var resultado = await alimentoExcluidoService.AgregarAsync(
            usuarioId,
            request.AlimentoId,
            cancellationToken);

        return resultado.Estado switch
        {
            EstadoRelacion.NoEncontrada => NotFound(new
            {
                error = "El alimento no existe."
            }),
            EstadoRelacion.Duplicada => Conflict(new
            {
                error = "El alimento ya está excluido para el usuario."
            }),
            _ => StatusCode(StatusCodes.Status201Created, resultado.Datos)
        };
    }

    [HttpDelete("{alimentoId:int}")]
    public async Task<IActionResult> Eliminar(
        int alimentoId,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var resultado = await alimentoExcluidoService.EliminarAsync(
            usuarioId,
            alimentoId,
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
