using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NutriPlan.Api.DTOs.Perfil;
using NutriPlan.Api.Services;

namespace NutriPlan.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/perfil")]
public sealed class PerfilController(PerfilService perfilService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Obtener(
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var perfil = await perfilService.ObtenerAsync(
            usuarioId,
            cancellationToken);

        return perfil is null ? NotFound() : Ok(perfil);
    }

    [HttpPut]
    public async Task<IActionResult> Actualizar(
        ActualizarPerfilRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var perfil = await perfilService.ActualizarAsync(
            usuarioId,
            request,
            cancellationToken);

        return perfil is null ? NotFound() : Ok(perfil);
    }

    [HttpPost("onboarding-completado")]
    public async Task<IActionResult> CompletarOnboarding(
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var perfil = await perfilService.CompletarOnboardingAsync(
            usuarioId,
            cancellationToken);

        return perfil is null ? NotFound() : Ok(perfil);
    }

    [HttpGet("foto")]
    public async Task<IActionResult> ObtenerFoto(
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var foto = await perfilService.ObtenerFotoAsync(
            usuarioId,
            cancellationToken);

        if (foto is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "private, no-store";
        return File(foto.Contenido, foto.TipoContenido);
    }

    [HttpPut("foto")]
    [RequestSizeLimit(5 * 1024 * 1024 + 64 * 1024)]
    public async Task<IActionResult> ActualizarFoto(
        [FromForm] IFormFile? foto,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        if (foto is null)
        {
            return BadRequest(new
            {
                error = "Selecciona una imagen."
            });
        }

        try
        {
            var perfil = await perfilService.GuardarFotoAsync(
                usuarioId,
                foto,
                cancellationToken);

            return perfil is null ? NotFound() : Ok(perfil);
        }
        catch (PerfilFotoValidationException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
    }

    [HttpDelete("foto")]
    public async Task<IActionResult> EliminarFoto(
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var perfil = await perfilService.EliminarFotoAsync(
            usuarioId,
            cancellationToken);

        return perfil is null ? NotFound() : Ok(perfil);
    }

    private string? ObtenerUsuarioId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
