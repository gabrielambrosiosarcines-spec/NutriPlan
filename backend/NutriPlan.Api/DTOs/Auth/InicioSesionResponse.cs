namespace NutriPlan.Api.DTOs.Auth;

public sealed class InicioSesionResponse
{
    public string Token { get; init; } = string.Empty;

    public DateTime ExpiraEnUtc { get; init; }

    public UsuarioResponse Usuario { get; init; } = null!;
}
