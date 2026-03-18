namespace ObraPublica.Web.Controllers;

using Microsoft.AspNetCore.Mvc;
using ObraPublica.Web.Models.ViewModels;

public abstract class PaginateController : Controller
{
    protected void AgregarHeadersPaginado(PaginadoViewModel paginado)
    {
        Response.Headers.Append("X-Pagina-Actual", paginado.PaginaActual.ToString());
        Response.Headers.Append("X-Total-Paginas", paginado.TotalPaginas.ToString());
        Response.Headers.Append("X-Total-Registros", paginado.TotalRegistros.ToString());
        Response.Headers.Append("X-Tamano-Pagina", paginado.TamanoPagina.ToString());
        Response.Headers.Append("X-Tiene-Anterior", paginado.TienePaginaAnterior.ToString());
        Response.Headers.Append("X-Tiene-Siguiente", paginado.TienePaginaSiguiente.ToString());
    }
}
