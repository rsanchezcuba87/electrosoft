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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // tablas de Identity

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
