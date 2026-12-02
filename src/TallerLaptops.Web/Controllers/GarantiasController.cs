using Microsoft.AspNetCore.Mvc;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Services.Consultas;
using TallerLaptops.Web.Services.ReglasNegocio;

namespace TallerLaptops.Web.Controllers;

public class GarantiasController(TallerContext db) : Controller
{
    public async Task<IActionResult> Index(EstadoGarantia? estado)
    {
        var todas = await GarantiaQueries.ObtenerTodasAsync(db, DateTime.Today);

        ViewBag.Estado = estado;
        ViewBag.Conteos = todas.GroupBy(g => g.Estado).ToDictionary(g => g.Key, g => g.Count());

        var filas = estado.HasValue ? todas.Where(g => g.Estado == estado.Value).ToList() : todas;

        // Primero las que requieren atención: por vencer, vigentes y al final las vencidas (más recientes primero).
        filas = filas
            .OrderBy(g => g.Estado == EstadoGarantia.Vencida)
            .ThenBy(g => g.Estado == EstadoGarantia.Vencida ? -g.Fin.Ticks : g.Fin.Ticks)
            .ToList();

        return View(filas);
    }
}
