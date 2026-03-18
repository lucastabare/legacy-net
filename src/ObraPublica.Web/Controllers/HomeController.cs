namespace ObraPublica.Web.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class HomeController : PaginateController
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Documento");
    }
}
