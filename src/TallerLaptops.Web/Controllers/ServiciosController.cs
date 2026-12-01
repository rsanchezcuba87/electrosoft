using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Models;

namespace TallerLaptops.Web.Controllers;

/// <summary>Reparaciones de equipos de clientes (no forman parte del inventario).</summary>
public class ServiciosController(TallerContext db) : Controller
{
    private const string CamposEditables =
        "FechaIngreso,ClienteNombre,ClienteTelefono,Equipo,Problema,Diagnostico,CostoRepuestos,PrecioCobrado,Estado,FechaEntrega,GarantiaDias";

    public async Task<IActionResult> Index(EstadoServicio? estado, bool pendientes = false)
    {
        var consulta = db.Servicios.AsNoTracking().AsQueryable();

        if (estado.HasValue)
            consulta = consulta.Where(s => s.Estado == estado.Value);
        else if (pendientes)
            consulta = consulta.Where(s => s.Estado != EstadoServicio.Entregado);

        ViewBag.Estado = estado;
        ViewBag.Pendientes = pendientes;
        return View(await consulta.OrderByDescending(s => s.FechaIngreso).ThenByDescending(s => s.Id).ToListAsync());
    }

    public IActionResult Create() => View(new ServicioReparacion());

    [HttpPost]
    public async Task<IActionResult> Create([Bind(CamposEditables)] ServicioReparacion servicio)
    {
        Normalizar(servicio);
        Validar(servicio);
        if (!ModelState.IsValid) return View(servicio);

        db.Servicios.Add(servicio);
        await db.SaveChangesAsync();
        TempData["Exito"] = $"Servicio #{servicio.Id} registrado para {servicio.ClienteNombre}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var servicio = await db.Servicios.FindAsync(id);
        return servicio is null ? NotFound() : View(servicio);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind(CamposEditables)] ServicioReparacion datos)
    {
        var servicio = await db.Servicios.FindAsync(id);
        if (servicio is null) return NotFound();

        datos.Id = id;
        Normalizar(datos);
        Validar(datos);
        if (!ModelState.IsValid) return View(datos);

        db.Entry(servicio).CurrentValues.SetValues(datos);
        await db.SaveChangesAsync();
        TempData["Exito"] = $"Servicio #{id} actualizado.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Pasa el servicio al siguiente estado: Recibido → En proceso → Listo → Entregado.</summary>
    [HttpPost]
    public async Task<IActionResult> Avanzar(int id)
    {
        var servicio = await db.Servicios.FindAsync(id);
        if (servicio is null) return NotFound();

        if (servicio.Estado != EstadoServicio.Entregado)
        {
            servicio.Estado += 1;
            Normalizar(servicio);
            await db.SaveChangesAsync();
            TempData["Exito"] = $"Servicio #{id}: estado actualizado.";
        }
        return RedirectToAction(nameof(Index), new { pendientes = true });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var servicio = await db.Servicios.FindAsync(id);
        return servicio is null ? NotFound() : View(servicio);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var servicio = await db.Servicios.FindAsync(id);
        if (servicio is null) return NotFound();

        db.Servicios.Remove(servicio);
        await db.SaveChangesAsync();
        TempData["Exito"] = $"Servicio #{id} eliminado.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Al entregar se registra la fecha de entrega (inicio de la garantía).</summary>
    private static void Normalizar(ServicioReparacion s)
    {
        if (s.Estado == EstadoServicio.Entregado)
            s.FechaEntrega ??= DateTime.Today;
        else
            s.FechaEntrega = null;
    }

    private void Validar(ServicioReparacion s)
    {
        if (s.FechaIngreso.Date > DateTime.Today)
            ModelState.AddModelError(nameof(s.FechaIngreso), "La fecha de ingreso no puede ser futura.");

        if (s.FechaEntrega is { } entrega && entrega.Date < s.FechaIngreso.Date)
            ModelState.AddModelError(nameof(s.FechaEntrega), "La entrega no puede ser anterior al ingreso.");
    }
}
