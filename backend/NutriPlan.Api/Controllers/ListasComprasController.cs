using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriPlan.Api.DTOs.ListasCompras;
using NutriPlan.Api.Services;

namespace NutriPlan.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public sealed class ListasComprasController(
    ListaCompraService listaCompraService) : ControllerBase
{
    [HttpPost("menus-semanales/{menuId:int}/lista-compras")]
    public async Task<IActionResult> Generar(
        int menuId,
        CancellationToken cancellationToken)
    {
        var resultado = await listaCompraService.GenerarAsync(
            ObtenerUsuarioId(),
            menuId,
            cancellationToken);

        return resultado.Estado switch
        {
            EstadoOperacionListaCompra.Creada =>
                CreatedAtAction(
                    nameof(Obtener),
                    new { menuId },
                    resultado.Datos),
            EstadoOperacionListaCompra.Exito => Ok(resultado.Datos),
            EstadoOperacionListaCompra.NoEncontrado => NotFound(new
            {
                error = resultado.Mensaje
            }),
            EstadoOperacionListaCompra.Validacion =>
                UnprocessableEntity(new
                {
                    error = resultado.Mensaje
                }),
            EstadoOperacionListaCompra.Conflicto => Conflict(new
            {
                error = resultado.Mensaje
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpGet("menus-semanales/{menuId:int}/lista-compras")]
    public async Task<IActionResult> Obtener(
        int menuId,
        CancellationToken cancellationToken)
    {
        var resultado = await listaCompraService.ObtenerAsync(
            ObtenerUsuarioId(),
            menuId,
            cancellationToken);

        return resultado.Estado switch
        {
            EstadoOperacionListaCompra.Exito => Ok(resultado.Datos),
            EstadoOperacionListaCompra.NoEncontrado => NotFound(new
            {
                error = resultado.Mensaje
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpPatch("listas-compras/{listaId:int}/items/{itemId:int}")]
    public async Task<IActionResult> ActualizarEstado(
        int listaId,
        int itemId,
        ActualizarEstadoItemListaCompraRequest request,
        CancellationToken cancellationToken)
    {
        var resultado = await listaCompraService.ActualizarEstadoAsync(
            ObtenerUsuarioId(),
            listaId,
            itemId,
            request,
            cancellationToken);

        return resultado.Estado switch
        {
            EstadoOperacionListaCompra.Exito => Ok(resultado.Datos),
            EstadoOperacionListaCompra.NoEncontrado => NotFound(new
            {
                error = resultado.Mensaje
            }),
            EstadoOperacionListaCompra.Conflicto => Conflict(new
            {
                error = resultado.Mensaje
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    private string ObtenerUsuarioId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException(
                "El token autenticado no contiene UsuarioId.");
    }
}
