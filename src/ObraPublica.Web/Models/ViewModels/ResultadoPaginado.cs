namespace ObraPublica.Web.Models.ViewModels;

public class ResultadoPaginado<T>
{
    public IEnumerable<T> Resultado { get; set; } = Enumerable.Empty<T>();
    public PaginadoViewModel Paginado { get; set; } = new();
}
