using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using ObraPublica.Web.Controllers;
using ObraPublica.Web.Data;
using ObraPublica.Web.Models.Entidades;
using ObraPublica.Web.Models.Enums;
using ObraPublica.Web.Models.ViewModels;
using System.Security.Claims;
using Xunit;

namespace ObraPublica.Tests;

public class DocumentoTests
{
    [Fact]
    public void Documento_ConFechaVencimientoPasada_EstaVencido()
    {
        var documento = new Documento { FechaVencimiento = DateTime.Today.AddDays(-1) };

        Assert.True(documento.EstaVencido);
    }

    [Fact]
    public void Documento_ConFechaVencimientoFutura_NoEstaVencido()
    {
        var documento = new Documento { FechaVencimiento = DateTime.Today.AddDays(30) };

        Assert.False(documento.EstaVencido);
    }

    [Fact]
    public void Documento_SinFechaVencimiento_NoEstaVencido()
    {
        var documento = new Documento { FechaVencimiento = null };

        Assert.False(documento.EstaVencido);
    }

    [Fact]
    public void Documento_ConFechaVencimientoHoy_NoEstaVencido()
    {
        var documento = new Documento { FechaVencimiento = DateTime.Today };

        Assert.False(documento.EstaVencido);
    }

    [Fact]
    public async Task Crear_TipoRequiereVencimientoSinFecha_RetornaVistaConError()
    {
        var contexto = CrearContextoEnMemoria();
        var tipo = new TipoDocumento { Nombre = "Póliza", RequiereFechaVencimiento = true };
        var obra = new Obra { Nombre = "Test", Ubicacion = "Test" };
        var usuario = new Usuario
        {
            NombreUsuario = "admin",
            Clave = "admin",
            NombreCompleto = "Admin",
            Rol = RolUsuario.Administrador
        };

        contexto.TiposDocumento.Add(tipo);
        contexto.Obras.Add(obra);
        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();

        var controlador = CrearControladorConUsuario(contexto, usuario);
        var modelo = new DocumentoFormViewModel
        {
            ObraId = obra.Id,
            TipoDocumentoId = tipo.Id,
            Nombre = "Doc Test",
            FechaVencimiento = null
        };

        var resultado = await controlador.Crear(modelo);

        Assert.IsType<ViewResult>(resultado);
        Assert.False(controlador.ModelState.IsValid);
    }

    [Fact]
    public async Task Crear_TipoNoRequiereVencimientoSinFecha_CreaDocumento()
    {
        var contexto = CrearContextoEnMemoria();
        var tipo = new TipoDocumento { Nombre = "Plano", RequiereFechaVencimiento = false };
        var obra = new Obra { Nombre = "Test", Ubicacion = "Test" };
        var usuario = new Usuario
        {
            NombreUsuario = "admin",
            Clave = "admin",
            NombreCompleto = "Admin",
            Rol = RolUsuario.Administrador
        };

        contexto.TiposDocumento.Add(tipo);
        contexto.Obras.Add(obra);
        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();

        var controlador = CrearControladorConUsuario(contexto, usuario);
        var modelo = new DocumentoFormViewModel
        {
            ObraId = obra.Id,
            TipoDocumentoId = tipo.Id,
            Nombre = "Plano General",
            FechaVencimiento = null
        };

        var resultado = await controlador.Crear(modelo);

        Assert.IsType<RedirectToActionResult>(resultado);
        Assert.Single(contexto.Documentos);
    }

    [Fact]
    public async Task Crear_TipoRequiereVencimientoConFecha_CreaDocumento()
    {
        var contexto = CrearContextoEnMemoria();
        var tipo = new TipoDocumento { Nombre = "Póliza", RequiereFechaVencimiento = true };
        var obra = new Obra { Nombre = "Test", Ubicacion = "Test" };
        var usuario = new Usuario
        {
            NombreUsuario = "operador",
            Clave = "oper",
            NombreCompleto = "Operador",
            Rol = RolUsuario.Operador
        };

        contexto.TiposDocumento.Add(tipo);
        contexto.Obras.Add(obra);
        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();

        var controlador = CrearControladorConUsuario(contexto, usuario);
        var modelo = new DocumentoFormViewModel
        {
            ObraId = obra.Id,
            TipoDocumentoId = tipo.Id,
            Nombre = "Póliza Todo Riesgo",
            FechaVencimiento = DateTime.Today.AddMonths(6)
        };

        var resultado = await controlador.Crear(modelo);

        Assert.IsType<RedirectToActionResult>(resultado);
        var docCreado = contexto.Documentos.Single();
        Assert.Equal(DateTime.Today.AddMonths(6), docCreado.FechaVencimiento);
    }

    private static AppDbContext CrearContextoEnMemoria()
    {
        var opciones = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(opciones);
    }

    private static DocumentoController CrearControladorConUsuario(AppDbContext contexto, Usuario usuario)
    {
        var controlador = new DocumentoController(contexto);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.NombreCompleto),
            new(ClaimTypes.Role, usuario.Rol.ToString())
        };
        var identidad = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identidad);
        var httpContext = new DefaultHttpContext { User = principal };
        controlador.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
        controlador.TempData = new TempDataDictionary(httpContext, new TempDataProviderTest());
        return controlador;
    }

    private class TempDataProviderTest : ITempDataProvider
    {
        private Dictionary<string, object?> _datos = new();

        public IDictionary<string, object?> LoadTempData(HttpContext contexto) => _datos;

        public void SaveTempData(HttpContext contexto, IDictionary<string, object?> valores)
        {
            _datos = new Dictionary<string, object?>(valores);
        }
    }
}
