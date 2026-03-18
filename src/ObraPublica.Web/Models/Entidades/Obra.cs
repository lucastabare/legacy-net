namespace ObraPublica.Web.Models.Entidades;

public class Obra
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public ICollection<Documento> Documentos { get; set; } = new List<Documento>();
}
