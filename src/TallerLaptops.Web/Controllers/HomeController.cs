using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.Consultas;
using TallerLaptops.Web.Services.ReglasNegocio;
using TallerLaptops.Web.ViewModels;

namespace TallerLaptops.Web.Controllers;

public class HomeController(TallerContext db) : Controller
{
    public async Task<IActionResult> Index(int? anio, int? mes)
    {
        var hoy = DateTime.Today;
        var anioSel = anio ?? hoy.Year;
        var mesSel = mes is >= 1 and <= 12 ? mes.Value : hoy.Month;

        // SQLite no soporta SUM sobre decimal, así que los totales se calculan en memoria.
        // Para el volumen de un taller es más que suficiente.
        var ventas = await db.Ventas.AsNoTracking()
            .Include(v => v.Laptop).ThenInclude(l => l.Reparaciones)
            .Include(v => v.Reclamos)
            .ToListAsync();

        var servicios = await db.Servicios.AsNoTracking().ToListAsync();

        var enInventario = await db.Laptops.AsNoTracking()
            .Include(l => l.Reparaciones)
            .Where(l => l.Estado != EstadoLaptop.Vendida)
            .ToListAsync();

        var garantias = await GarantiaQueries.ObtenerTodasAsync(db, hoy);

        var modelo = new DashboardViewModel
        {
            Anio = anioSel,
            Mes = mesSel,
            ResumenMes = Reportes.ResumenDelMes(ventas, servicios, anioSel, mesSel),
            Historico = Reportes.UltimosMeses(ventas, servicios, new DateTime(anioSel, mesSel, 1), 6),
            LaptopsDisponibles = enInventario.Count(l => l.Estado == EstadoLaptop.Disponible),
            LaptopsEnReparacion = enInventario.Count(l => l.Estado == EstadoLaptop.EnReparacion),
            CapitalInvertido = enInventario.Sum(l => l.CostoTotal),
            GananciaPotencial = enInventario.Sum(l => l.GananciaEstimada),
            ServiciosPendientes = servicios.Count(s => s.Estado != EstadoServicio.Entregado),
            GarantiasPorVencer = garantias.Where(g => g.Estado == EstadoGarantia.PorVencer).ToList(),
            StockEstancado = enInventario
                .Where(l => l.Estado == EstadoLaptop.Disponible
                            && l.DiasEnInventario(hoy) > DashboardViewModel.DiasStockEstancado)
                .OrderBy(l => l.FechaCompra)
                .ToList()
        };

        return View(modelo);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
