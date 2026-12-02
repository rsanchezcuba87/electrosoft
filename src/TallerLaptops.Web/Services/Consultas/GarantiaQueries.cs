using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.ReglasNegocio;
using TallerLaptops.Web.ViewModels;

namespace TallerLaptops.Web.Services.Consultas;

public static class GarantiaQueries
{
    /// <summary>Todas las garantías (ventas + servicios entregados) con su estado calculado a la fecha indicada.</summary>
    public static async Task<List<GarantiaFila>> ObtenerTodasAsync(TallerContext db, DateTime hoy)
    {
        var ventas = await db.Ventas
            .AsNoTracking()
            .Include(v => v.Laptop)
            .Include(v => v.Reclamos)
            .ToListAsync();

        var servicios = await db.Servicios
            .AsNoTracking()
            .Where(s => s.Estado == EstadoServicio.Entregado && s.FechaEntrega != null && s.GarantiaDias > 0)
            .ToListAsync();

        var filas = ventas
            .Where(v => v.GarantiaDias > 0)
            .Select(v => new GarantiaFila
            {
                Tipo = "Venta",
                Id = v.Id,
                Cliente = v.ClienteNombre,
                Telefono = v.ClienteTelefono,
                Equipo = v.Laptop.Descripcion,
                Inicio = v.Fecha,
                Dias = v.GarantiaDias,
                Fin = GarantiaHelper.FechaFin(v.Fecha, v.GarantiaDias),
                Estado = GarantiaHelper.Estado(v.Fecha, v.GarantiaDias, hoy),
                DiasRestantes = GarantiaHelper.DiasRestantes(v.Fecha, v.GarantiaDias, hoy),
                Reclamos = v.Reclamos.Count
            })
            .Concat(servicios.Select(s => new GarantiaFila
            {
                Tipo = "Servicio",
                Id = s.Id,
                Cliente = s.ClienteNombre,
                Telefono = s.ClienteTelefono,
                Equipo = s.Equipo,
                Inicio = s.FechaEntrega!.Value,
                Dias = s.GarantiaDias,
                Fin = GarantiaHelper.FechaFin(s.FechaEntrega.Value, s.GarantiaDias),
                Estado = GarantiaHelper.Estado(s.FechaEntrega.Value, s.GarantiaDias, hoy),
                DiasRestantes = GarantiaHelper.DiasRestantes(s.FechaEntrega.Value, s.GarantiaDias, hoy)
            }))
            .OrderBy(f => f.Fin)
            .ToList();

        return filas;
    }
}
