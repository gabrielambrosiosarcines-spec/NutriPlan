using System.ComponentModel.DataAnnotations;

namespace NutriPlan.Api.DTOs.Auth;

public sealed class CambiarContrasenaRequest
{
    [Required]
    public string ContrasenaActual { get; set; } = string.Empty;

    [Required]
    public string NuevaContrasena { get; set; } = string.Empty;

    [Required]
    public string ConfirmacionNuevaContrasena { get; set; } = string.Empty;
}
