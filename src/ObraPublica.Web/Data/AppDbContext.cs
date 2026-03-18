namespace ObraPublica.Web.Data;

using Microsoft.EntityFrameworkCore;
using ObraPublica.Web.Models.Entidades;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones) { }

    public DbSet<Obra> Obras => Set<Obra>();
    public DbSet<TipoDocumento> TiposDocumento => Set<TipoDocumento>();
    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Documento>(entidad =>
        {
            entidad.HasOne(d => d.Obra)
                .WithMany(o => o.Documentos)
                .HasForeignKey(d => d.ObraId);

            entidad.HasOne(d => d.TipoDocumento)
                .WithMany()
                .HasForeignKey(d => d.TipoDocumentoId);

            entidad.HasOne(d => d.UsuarioCarga)
                .WithMany()
                .HasForeignKey(d => d.UsuarioCargaId);
        });
    }
}
