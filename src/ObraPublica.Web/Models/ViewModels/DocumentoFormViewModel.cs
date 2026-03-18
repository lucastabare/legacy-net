namespace ObraPublica.Web.Models.ViewModels;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

public class DocumentoFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La obra es obligatoria")]
    [Display(Name = "Obra")]
    public int ObraId { get; set; }

    [Required(ErrorMessage = "El tipo de documento es obligatorio")]
    [Display(Name = "Tipo de documento")]
    public int TipoDocumentoId { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(200, ErrorMessage = "El nombre no puede superar los 200 caracteres")]
    [Display(Name = "Nombre del documento")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Display(Name = "Fecha de vencimiento")]
    [DataType(DataType.Date)]
    public DateTime? FechaVencimiento { get; set; }

    public List<SelectListItem> Obras { get; set; } = new();
    public List<SelectListItem> TiposDocumento { get; set; } = new();
    public Dictionary<int, bool> TiposConVencimiento { get; set; } = new();
}
