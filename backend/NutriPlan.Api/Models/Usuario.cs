using Microsoft.AspNetCore.Identity;

namespace NutriPlan.Api.Models;

public sealed class Usuario : IdentityUser
{
    public PerfilUsuario Perfil { get; set; } = null!;

    public ICollection<UsuarioPreferenciaAlimentaria> PreferenciasAlimentarias { get; set; } = [];

    public ICollection<UsuarioAlimentoExcluido> AlimentosExcluidos { get; set; } = [];

    public ICollection<UsuarioPreferenciaAlimento> PreferenciasAlimentos { get; set; } = [];

    public ICollection<MenuSemanal> MenusSemanales { get; set; } = [];
}
