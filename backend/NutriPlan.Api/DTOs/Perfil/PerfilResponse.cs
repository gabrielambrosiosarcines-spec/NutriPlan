namespace NutriPlan.Api.DTOs.Perfil;

public sealed class PerfilResponse
{
    public string UsuarioId { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    public decimal? PresupuestoDiario { get; init; }

    public bool OnboardingCompletado { get; init; }

    public bool TieneFotoPerfil { get; init; }

    public DateTime? FotoPerfilActualizadaEnUtc { get; init; }
}
