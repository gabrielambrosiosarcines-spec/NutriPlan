namespace NutriPlan.Api.Models;

public sealed class PerfilUsuario
{
    public string UsuarioId { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public decimal? PresupuestoDiario { get; set; }

    public bool OnboardingCompletado { get; set; }

    public byte[]? FotoPerfil { get; set; }

    public string? FotoPerfilTipoContenido { get; set; }

    public DateTime? FotoPerfilActualizadaEnUtc { get; set; }

    public Usuario Usuario { get; set; } = null!;
}
