namespace NutriPlan.Api.Models;

public sealed class PreferenciaAlimentaria
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public ICollection<UsuarioPreferenciaAlimentaria> Usuarios { get; set; } = [];

    public ICollection<RecetaRestriccionAlimentaria> Recetas { get; set; } = [];
}
