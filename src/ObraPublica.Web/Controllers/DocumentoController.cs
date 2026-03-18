namespace ObraPublica.Web.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ObraPublica.Web.Data;
using ObraPublica.Web.Filters;
using ObraPublica.Web.Models.Entidades;
using ObraPublica.Web.Models.Enums;
using ObraPublica.Web.Models.ViewModels;
using System.Security.Claims;

[Authorize]
public class DocumentoController : PaginateController
{
    private readonly AppDbContext _contexto;

    public DocumentoController(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    private const int TamanoPaginaPorDefecto = 5;

    public async Task<IActionResult> Index(int? obraId, int pagina = 1)
    {
        var consulta = _contexto.Documentos
            .Include(d => d.Obra)
            .Include(d => d.TipoDocumento)
            .Include(d => d.UsuarioCarga)
            .AsQueryable();

        if (obraId.HasValue)
            consulta = consulta.Where(d => d.ObraId == obraId.Value);

        var totalRegistros = await consulta.CountAsync();
        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)TamanoPaginaPorDefecto);

        if (pagina < 1) pagina = 1;
        if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

        var documentos = await consulta
            .OrderByDescending(d => d.FechaCarga)
            .Skip((pagina - 1) * TamanoPaginaPorDefecto)
            .Take(TamanoPaginaPorDefecto)
            .ToListAsync();

        var paginado = new PaginadoViewModel
        {
            PaginaActual = pagina,
            TotalPaginas = totalPaginas,
            TotalRegistros = totalRegistros,
            TamanoPagina = TamanoPaginaPorDefecto
        };

        AgregarHeadersPaginado(paginado);

        var modelo = new DocumentoListadoViewModel
        {
            Documentos = documentos,
            Paginado = paginado,
            ObraIdFiltro = obraId,
            Obras = await _contexto.Obras
                .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.Nombre })
                .ToListAsync()
        };

        return View(modelo);
    }

    [AutorizarRol(RolUsuario.Administrador, RolUsuario.Operador)]
    public async Task<IActionResult> Crear()
    {
        var modelo = new DocumentoFormViewModel();
        await CargarListasSeleccion(modelo);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AutorizarRol(RolUsuario.Administrador, RolUsuario.Operador)]
    public async Task<IActionResult> Crear(DocumentoFormViewModel modelo)
    {
        await ValidarFechaVencimiento(modelo);

        if (!ModelState.IsValid)
        {
            await CargarListasSeleccion(modelo);
            return View(modelo);
        }

        var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var documento = new Documento
        {
            ObraId = modelo.ObraId,
            TipoDocumentoId = modelo.TipoDocumentoId,
            Nombre = modelo.Nombre,
            Descripcion = modelo.Descripcion,
            FechaVencimiento = modelo.FechaVencimiento,
            FechaCarga = DateTime.Now,
            UsuarioCargaId = usuarioId
        };

        _contexto.Documentos.Add(documento);
        await _contexto.SaveChangesAsync();

        TempData["Mensaje"] = "Documento creado exitosamente";
        return RedirectToAction(nameof(Index));
    }

    [AutorizarRol(RolUsuario.Administrador, RolUsuario.Operador)]
    public async Task<IActionResult> Editar(int id)
    {
        var documento = await _contexto.Documentos.FindAsync(id);
        if (documento == null)
            return NotFound();

        var modelo = new DocumentoFormViewModel
        {
            Id = documento.Id,
            ObraId = documento.ObraId,
            TipoDocumentoId = documento.TipoDocumentoId,
            Nombre = documento.Nombre,
            Descripcion = documento.Descripcion,
            FechaVencimiento = documento.FechaVencimiento
        };

        await CargarListasSeleccion(modelo);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AutorizarRol(RolUsuario.Administrador, RolUsuario.Operador)]
    public async Task<IActionResult> Editar(DocumentoFormViewModel modelo)
    {
        await ValidarFechaVencimiento(modelo);

        if (!ModelState.IsValid)
        {
            await CargarListasSeleccion(modelo);
            return View(modelo);
        }

        var documento = await _contexto.Documentos.FindAsync(modelo.Id);
        if (documento == null)
            return NotFound();

        documento.ObraId = modelo.ObraId;
        documento.TipoDocumentoId = modelo.TipoDocumentoId;
        documento.Nombre = modelo.Nombre;
        documento.Descripcion = modelo.Descripcion;
        documento.FechaVencimiento = modelo.FechaVencimiento;

        await _contexto.SaveChangesAsync();

        TempData["Mensaje"] = "Documento actualizado exitosamente";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AutorizarRol(RolUsuario.Administrador)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var documento = await _contexto.Documentos.FindAsync(id);
        if (documento == null)
            return NotFound();

        _contexto.Documentos.Remove(documento);
        await _contexto.SaveChangesAsync();

        TempData["Mensaje"] = "Documento eliminado";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerRequiereVencimiento(int tipoDocumentoId)
    {
        var tipo = await _contexto.TiposDocumento.FindAsync(tipoDocumentoId);
        if (tipo == null)
            return NotFound();

        return Json(new { requiereVencimiento = tipo.RequiereFechaVencimiento });
    }

    private async Task CargarListasSeleccion(DocumentoFormViewModel modelo)
    {
        modelo.Obras = await _contexto.Obras
            .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.Nombre })
            .ToListAsync();

        var tiposDocumento = await _contexto.TiposDocumento.ToListAsync();

        modelo.TiposDocumento = tiposDocumento
            .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Nombre })
            .ToList();

        modelo.TiposConVencimiento = tiposDocumento
            .ToDictionary(t => t.Id, t => t.RequiereFechaVencimiento);
    }

    private async Task ValidarFechaVencimiento(DocumentoFormViewModel modelo)
    {
        var tipoDocumento = await _contexto.TiposDocumento.FindAsync(modelo.TipoDocumentoId);

        if (tipoDocumento != null &&
            tipoDocumento.RequiereFechaVencimiento &&
            !modelo.FechaVencimiento.HasValue)
        {
            ModelState.AddModelError(
                nameof(modelo.FechaVencimiento),
                "La fecha de vencimiento es obligatoria para este tipo de documento");
        }
    }
}
