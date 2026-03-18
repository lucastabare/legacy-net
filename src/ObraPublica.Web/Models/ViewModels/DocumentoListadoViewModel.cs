namespace ObraPublica.Web.Models.ViewModels;

using Microsoft.AspNetCore.Mvc.Rendering;
using ObraPublica.Web.Models.Entidades;

public class DocumentoListadoViewModel
{
    public IEnumerable<Documento> Documentos { get; set; } = Enumerable.Empty<Documento>();
    public PaginadoViewModel Paginado { get; set; } = new();
    public int? ObraIdFiltro { get; set; }
    public List<SelectListItem> Obras { get; set; } = new();
}
