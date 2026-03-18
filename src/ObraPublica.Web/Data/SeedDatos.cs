namespace ObraPublica.Web.Data;

using ObraPublica.Web.Models.Entidades;
using ObraPublica.Web.Models.Enums;

public static class SeedDatos
{
    public static void Inicializar(AppDbContext contexto)
    {
        if (contexto.Usuarios.Any()) return;

        var usuarios = new[]
        {
            new Usuario
            {
                NombreUsuario = "admin",
                Clave = "admin123",
                NombreCompleto = "Administrador General",
                Rol = RolUsuario.Administrador
            },
            new Usuario
            {
                NombreUsuario = "operador",
                Clave = "oper123",
                NombreCompleto = "Juan Operador",
                Rol = RolUsuario.Operador
            },
            new Usuario
            {
                NombreUsuario = "consultor",
                Clave = "cons123",
                NombreCompleto = "María Consultora",
                Rol = RolUsuario.Consultor
            }
        };
        contexto.Usuarios.AddRange(usuarios);

        var tiposDocumento = new[]
        {
            new TipoDocumento { Nombre = "Certificado de obra", RequiereFechaVencimiento = true },
            new TipoDocumento { Nombre = "Póliza de seguro", RequiereFechaVencimiento = true },
            new TipoDocumento { Nombre = "Plano de obra", RequiereFechaVencimiento = false },
            new TipoDocumento { Nombre = "Acta de inicio", RequiereFechaVencimiento = false },
            new TipoDocumento { Nombre = "Habilitación municipal", RequiereFechaVencimiento = true }
        };
        contexto.TiposDocumento.AddRange(tiposDocumento);

        var obras = new[]
        {
            new Obra { Nombre = "Autopista Norte Tramo II", Ubicacion = "Buenos Aires" },
            new Obra { Nombre = "Puente Río Colorado", Ubicacion = "Mendoza" },
            new Obra { Nombre = "Escuela Técnica N°5", Ubicacion = "Córdoba" }
        };
        contexto.Obras.AddRange(obras);
        contexto.SaveChanges();

        var documentos = new[]
        {
            new Documento
            {
                ObraId = obras[0].Id,
                TipoDocumentoId = tiposDocumento[0].Id,
                Nombre = "Certificado Etapa 1",
                FechaCarga = DateTime.Today.AddMonths(-6),
                FechaVencimiento = DateTime.Today.AddMonths(-1),
                UsuarioCargaId = usuarios[0].Id
            },
            new Documento
            {
                ObraId = obras[0].Id,
                TipoDocumentoId = tiposDocumento[2].Id,
                Nombre = "Plano General",
                FechaCarga = DateTime.Today.AddMonths(-3),
                UsuarioCargaId = usuarios[1].Id
            },
            new Documento
            {
                ObraId = obras[1].Id,
                TipoDocumentoId = tiposDocumento[1].Id,
                Nombre = "Póliza Todo Riesgo",
                FechaCarga = DateTime.Today.AddMonths(-2),
                FechaVencimiento = DateTime.Today.AddMonths(6),
                UsuarioCargaId = usuarios[0].Id
            },
            new Documento
            {
                ObraId = obras[2].Id,
                TipoDocumentoId = tiposDocumento[3].Id,
                Nombre = "Acta de Inicio Escuela",
                FechaCarga = DateTime.Today.AddMonths(-1),
                UsuarioCargaId = usuarios[1].Id
            }
        };
        contexto.Documentos.AddRange(documentos);
        contexto.SaveChanges();
    }
}
