namespace NutriPlan.Api.Models;

public sealed class Receta
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string Instrucciones { get; set; } = string.Empty;

    public int? TiempoPreparacionMinutos { get; set; }

    public int Porciones { get; set; }

    public decimal? CostoEstimado { get; set; }

    public TipoComida TipoComida { get; set; }

    public ICollection<RecetaIngrediente> Ingredientes { get; set; } = [];

    public ICollection<RecetaRestriccionAlimentaria> RestriccionesAlimentarias { get; set; } = [];

    public InformacionNutricionalReceta? InformacionNutricional { get; set; }

    public ICollection<MenuComida> MenusComidas { get; set; } = [];
}
