using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriPlan.Api.DTOs.Menus;
using NutriPlan.Api.Services;

namespace NutriPlan.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/menus-semanales")]
public sealed class MenusSemanalesController(
    MenuSemanalService menuSemanalService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Generar(
        GenerarMenuSemanalRequest request,
        CancellationToken cancellationToken)
    {
        var resultado = await menuSemanalService.GenerarAsync(
            ObtenerUsuarioId(),
            request,
            cancellationToken);

        return resultado.Estado switch
        {
            EstadoOperacionMenu.NoEncontrado => NotFound(new
            {
                error = resultado.Mensaje
            }),
            EstadoOperacionMenu.Conflicto => Conflict(new
            {
                error = resultado.Mensaje
            }),
            EstadoOperacionMenu.Imposible => UnprocessableEntity(new
            {
                error = resultado.Mensaje
            }),
            _ => StatusCode(StatusCodes.Status201Created, resultado.Datos)
        };
    }

    [HttpGet("actual")]
    public async Task<IActionResult> ObtenerActual(
        CancellationToken cancellationToken)
    {
        var menu = await menuSemanalService.ObtenerActualAsync(
            ObtenerUsuarioId(),
            cancellationToken);

        return menu is null ? NotFound() : Ok(menu);
    }

    [HttpGet("historial")]
    public async Task<ActionResult<IReadOnlyList<MenuSemanalResumenResponse>>> ObtenerHistorial(
        CancellationToken cancellationToken)
    {
        var menus = await menuSemanalService.ObtenerHistorialAsync(
            ObtenerUsuarioId(),
            cancellationToken);

        return Ok(menus);
    }

    [HttpGet("{menuId:int}")]
    public async Task<IActionResult> ObtenerPorId(
        int menuId,
        CancellationToken cancellationToken)
    {
        var menu = await menuSemanalService.ObtenerPorIdAsync(
            ObtenerUsuarioId(),
            menuId,
            cancellationToken);

        return menu is null ? NotFound() : Ok(menu);
    }

    [HttpPost("{menuId:int}/comidas/{comidaId:int}/regenerar")]
    public async Task<IActionResult> RegenerarComida(
        int menuId,
        int comidaId,
        CancellationToken cancellationToken)
    {
        var resultado = await menuSemanalService.RegenerarComidaAsync(
            ObtenerUsuarioId(),
            menuId,
            comidaId,
            cancellationToken);

        return resultado.Estado switch
        {
            EstadoOperacionMenu.NoEncontrado => NotFound(new
            {
                error = resultado.Mensaje
            }),
            EstadoOperacionMenu.Imposible => UnprocessableEntity(new
            {
                error = resultado.Mensaje
            }),
            EstadoOperacionMenu.Conflicto => Conflict(new
            {
                error = resultado.Mensaje
            }),
            _ => Ok(resultado.Datos)
        };
    }

    private string ObtenerUsuarioId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException(
                "El token autenticado no contiene UsuarioId.");
    }
}
