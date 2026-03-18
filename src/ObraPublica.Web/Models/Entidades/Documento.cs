namespace ObraPublica.Web.Models.Entidades;

public class Documento
{
    public int Id { get; set; }
    public int ObraId { get; set; }
    public Obra Obra { get; set; } = null!;
    public int TipoDocumentoId { get; set; }
    public TipoDocumento TipoDocumento { get; set; } = null!;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaCarga { get; set; }
    public DateTime? FechaVencimiento { get; set; }
    public int UsuarioCargaId { get; set; }
    public Usuario UsuarioCarga { get; set; } = null!;

    public bool EstaVencido =>
        FechaVencimiento.HasValue && FechaVencimiento.Value.Date < DateTime.Today;
}
