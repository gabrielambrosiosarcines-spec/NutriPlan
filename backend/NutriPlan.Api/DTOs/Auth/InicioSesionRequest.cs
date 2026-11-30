using System.ComponentModel.DataAnnotations;

namespace NutriPlan.Api.DTOs.Auth;

public sealed class InicioSesionRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
