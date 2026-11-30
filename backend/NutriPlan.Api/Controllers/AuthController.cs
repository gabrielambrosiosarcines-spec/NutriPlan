using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NutriPlan.Api.Auth;
using NutriPlan.Api.DTOs.Auth;
using NutriPlan.Api.Services;

namespace NutriPlan.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    AuthService authService,
    IOptions<GoogleAuthenticationOptions> googleAuthenticationOptions) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Registrar(
        RegistroUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        var resultado = await authService.RegistrarAsync(
            request,
            cancellationToken);

        if (resultado.Succeeded)
        {
            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "Usuario registrado correctamente."
            });
        }

        var errores = resultado.Errors
            .Select(error => error.Description)
            .ToArray();

        return resultado.Errors.Any(error =>
                error.Code.StartsWith("Duplicate", StringComparison.Ordinal))
            ? Conflict(new { errors = errores })
            : BadRequest(new { errors = errores });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> IniciarSesion(
        InicioSesionRequest request,
        CancellationToken cancellationToken)
    {
        var respuesta = await authService.IniciarSesionAsync(
            request,
            cancellationToken);

        return respuesta is null
            ? Unauthorized(new
            {
                error = "Las credenciales proporcionadas no son válidas."
            })
            : Ok(respuesta);
    }

    [AllowAnonymous]
    [HttpGet("google")]
    public IActionResult IniciarSesionConGoogle([FromQuery] string? returnUrl)
    {
        if (!googleAuthenticationOptions.Value.IsConfigured)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                error =
                    "El inicio de sesión con Google no está configurado en este entorno."
            });
        }

        var properties = new AuthenticationProperties
        {
            RedirectUri = "/api/auth/google-callback"
        };
        properties.Items["returnUrl"] = NormalizarReturnUrl(returnUrl);

        return Challenge(
            properties,
            GoogleAuthenticationOptions.Scheme);
    }

    [AllowAnonymous]
    [HttpGet("google-callback")]
    public async Task<IActionResult> GoogleCallback(
        CancellationToken cancellationToken)
    {
        var resultadoAutenticacion = await HttpContext.AuthenticateAsync(
            GoogleAuthenticationOptions.ExternalCookieScheme);
        var returnUrl = "/login";

        if (resultadoAutenticacion.Properties?.Items.TryGetValue(
                "returnUrl",
                out var storedReturnUrl) == true)
        {
            returnUrl = NormalizarReturnUrl(storedReturnUrl);
        }

        await HttpContext.SignOutAsync(
            GoogleAuthenticationOptions.ExternalCookieScheme);

        if (!resultadoAutenticacion.Succeeded ||
            resultadoAutenticacion.Principal is null)
        {
            return RedirectFrontendConError(
                returnUrl,
                "No pudimos validar tu identidad con Google.");
        }

        var principal = resultadoAutenticacion.Principal;
        var providerKey = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = principal.FindFirstValue(ClaimTypes.Email);
        var emailVerificado = principal.FindFirstValue("urn:google:email_verified");

        if (string.IsNullOrWhiteSpace(providerKey) ||
            string.IsNullOrWhiteSpace(email) ||
            !string.Equals(emailVerificado, "true", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectFrontendConError(
                returnUrl,
                "Google no devolvió una cuenta de correo verificada.");
        }

        var nombre = principal.FindFirstValue(ClaimTypes.Name);
        var resultado = await authService.IniciarSesionConGoogleAsync(
            providerKey,
            email,
            nombre,
            cancellationToken);

        return resultado.Respuesta is null
            ? RedirectFrontendConError(
                returnUrl,
                resultado.Mensaje ??
                "No pudimos completar el inicio de sesión con Google.")
            : RedirectFrontendConSesion(returnUrl, resultado.Respuesta);
    }

    [Authorize]
    [HttpPost("cambiar-contrasena")]
    public async Task<IActionResult> CambiarContrasena(
        CambiarContrasenaRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (usuarioId is null)
        {
            return Unauthorized();
        }

        var resultado = await authService.CambiarContrasenaAsync(
            usuarioId,
            request,
            cancellationToken);

        if (resultado.Succeeded)
        {
            return Ok(new
            {
                message = "La contraseña se actualizó correctamente."
            });
        }

        return BadRequest(new
        {
            errors = resultado.Errors
                .Select(error => error.Description)
            .ToArray()
        });
    }

    private string NormalizarReturnUrl(string? returnUrl)
    {
        return returnUrl is "/registro" ? "/registro" : "/login";
    }

    private IActionResult RedirectFrontendConError(
        string returnUrl,
        string mensaje)
    {
        var frontendUrl = googleAuthenticationOptions.Value.FrontendUrl.TrimEnd('/');

        if (string.IsNullOrWhiteSpace(frontendUrl))
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                error = mensaje
            });
        }

        return Redirect(
            $"{frontendUrl}{returnUrl}#google_error={Uri.EscapeDataString(mensaje)}");
    }

    private IActionResult RedirectFrontendConSesion(
        string returnUrl,
        InicioSesionResponse respuesta)
    {
        var frontendUrl = googleAuthenticationOptions.Value.FrontendUrl.TrimEnd('/');
        var fragment = string.Join(
            "&",
            $"google_token={Uri.EscapeDataString(respuesta.Token)}",
            $"google_expires={Uri.EscapeDataString(respuesta.ExpiraEnUtc.ToString("O", CultureInfo.InvariantCulture))}",
            $"google_user_id={Uri.EscapeDataString(respuesta.Usuario.Id)}",
            $"google_email={Uri.EscapeDataString(respuesta.Usuario.Email)}");

        return Redirect($"{frontendUrl}{returnUrl}#{fragment}");
    }
}
