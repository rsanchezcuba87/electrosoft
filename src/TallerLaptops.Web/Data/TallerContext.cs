using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Models;

namespace TallerLaptops.Web.Data;

/// <summary>Base de datos del taller. Incluye las tablas de usuarios y roles de Identity (AspNetUsers, AspNetRoles...).</summary>
public class TallerContext(DbContextOptions<TallerContext> options) : IdentityDbContext<Usuario>(options)
{
    public DbSet<Laptop> Laptops => Set<Laptop>();
    public DbSet<Reparacion> Reparaciones => Set<Reparacion>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<ReclamoGarantia> ReclamosGarantia => Set<ReclamoGarantia>();
    public DbSet<ServicioReparacion> Servicios => Set<ServicioReparacion>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Pieza> Piezas => Set<Pieza>();
    public DbSet<PiezaServicio> PiezasServicio => Set<PiezaServicio>();
    public DbSet<FotoLaptop> FotosLaptop => Set<FotoLaptop>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // tablas de Identity

        // Piezas: los tipos se guardan como texto ("DDR4", "M2Nvme"...) para que la tabla sea legible.
        modelBuilder.Entity<Pieza>(e =>
        {
            e.Property(p => p.Categoria).HasConversion<string>().HasMaxLength(20);
            e.Property(p => p.TipoRam).HasConversion<string>().HasMaxLength(10);
            e.Property(p => p.TipoDisco).HasConversion<string>().HasMaxLength(10);
            e.Property(p => p.TipoPantalla).HasConversion<string>().HasMaxLength(12);
            e.HasIndex(p => p.Categoria);
        });

        // Si se elimina una pieza del inventario, las reparaciones que la usaron se conservan (sin enlace).
        modelBuilder.Entity<Reparacion>()
            .HasOne(r => r.Pieza).WithMany()
            .HasForeignKey(r => r.PiezaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<PiezaServicio>(e =>
        {
            e.HasOne(ps => ps.Servicio).WithMany(s => s.Piezas)
             .HasForeignKey(ps => ps.ServicioId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(ps => ps.Pieza).WithMany()
             .HasForeignKey(ps => ps.PiezaId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<FotoLaptop>(e =>
        {
            e.HasOne(f => f.Laptop).WithMany(l => l.Fotos)
             .HasForeignKey(f => f.LaptopId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(f => new { f.LaptopId, f.EsPrincipal });
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.HasIndex(c => c.Nombre);
            e.HasIndex(c => c.Telefono);

            // Un cliente con compras o servicios no se puede eliminar (se conserva el historial).
            e.HasMany(c => c.Ventas)
             .WithOne(v => v.Cliente)
             .HasForeignKey(v => v.ClienteId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(c => c.Servicios)
             .WithOne(s => s.Cliente)
             .HasForeignKey(s => s.ClienteId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Laptop>(e =>
        {
            e.Property(l => l.Estado).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(l => l.Estado);
            e.HasIndex(l => l.NumeroSerie);

            // Una laptop se vende como máximo una vez.
            e.HasOne(l => l.Venta)
             .WithOne(v => v.Laptop)
             .HasForeignKey<Venta>(v => v.LaptopId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(l => l.Reparaciones)
             .WithOne(r => r.Laptop)
             .HasForeignKey(r => r.LaptopId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Venta>()
            .HasMany(v => v.Reclamos)
            .WithOne(r => r.Venta)
            .HasForeignKey(r => r.VentaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ServicioReparacion>(e =>
        {
            e.Property(s => s.Estado).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(s => s.Estado);
        });
    }
}
