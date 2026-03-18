namespace ObraPublica.Web.Models.Entidades;

public class TipoDocumento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool RequiereFechaVencimiento { get; set; }
}
