using System.ComponentModel.DataAnnotations;

namespace NutriPlan.Api.DTOs.Perfil;

public sealed class ActualizarPerfilRequest
{
    private string nombre = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nombre
    {
        get => nombre;
        set => nombre = value?.Trim() ?? string.Empty;
    }

    [Range(typeof(decimal), "0.01", "99999999.99")]
    public decimal PresupuestoDiario { get; set; }
}
