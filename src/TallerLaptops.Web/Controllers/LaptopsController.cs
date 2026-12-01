using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Helpers;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services;

namespace TallerLaptops.Web.Controllers;

/// <summary>Inventario: laptops compradas, sus reparaciones y su estado.</summary>
public class LaptopsController(TallerContext db, Auditoria auditoria) : Controller
{
    private const string CamposEditables =
        "Marca,Modelo,NumeroSerie,Procesador,RamGb,Almacenamiento,FechaCompra,PrecioCompra,PrecioVentaSugerido,Proveedor,Estado,Notas";

    public async Task<IActionResult> Index(EstadoLaptop? estado, string? buscar)
    {
        var consulta = db.Laptops.AsNoTracking().Include(l => l.Reparaciones).AsQueryable();

        if (estado.HasValue)
            consulta = consulta.Where(l => l.Estado == estado.Value);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim().ToLower();
            consulta = consulta.Where(l =>
                l.Marca.ToLower().Contains(texto) ||
                l.Modelo.ToLower().Contains(texto) ||
                (l.NumeroSerie != null && l.NumeroSerie.ToLower().Contains(texto)) ||
                (l.Procesador != null && l.Procesador.ToLower().Contains(texto)));
        }

        ViewBag.Estado = estado;
        ViewBag.Buscar = buscar;
        return View(await consulta.OrderByDescending(l => l.FechaCompra).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var laptop = await db.Laptops.AsNoTracking()
            .Include(l => l.Reparaciones)
            .Include(l => l.Venta).ThenInclude(v => v!.Reclamos)
            .FirstOrDefaultAsync(l => l.Id == id);

        return laptop is null ? NotFound() : View(laptop);
    }

    public IActionResult Create() => View(new Laptop());

    [HttpPost]
    public async Task<IActionResult> Create([Bind(CamposEditables)] Laptop laptop)
    {
        await ValidarAsync(laptop, idActual: null);
        if (!ModelState.IsValid) return View(laptop);

        db.Laptops.Add(laptop);
        await db.SaveChangesAsync();
        TempData["Exito"] = $"Laptop {laptop.Descripcion} agregada al inventario.";
        return RedirectToAction(nameof(Details), new { id = laptop.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var laptop = await db.Laptops.FindAsync(id);
        return laptop is null ? NotFound() : View(laptop);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind(CamposEditables)] Laptop datos)
    {
        var laptop = await db.Laptops.FindAsync(id);
        if (laptop is null) return NotFound();

        // El estado "Vendida" solo lo controla el módulo de ventas.
        if (laptop.Estado == EstadoLaptop.Vendida)
        {
            datos.Estado = EstadoLaptop.Vendida;
            ModelState.Remove(nameof(Laptop.Estado));
        }

        datos.Id = id;
        await ValidarAsync(datos, idActual: id, estadoOriginal: laptop.Estado);
        if (!ModelState.IsValid) return View(datos);

        laptop.Marca = datos.Marca;
        laptop.Modelo = datos.Modelo;
        laptop.NumeroSerie = datos.NumeroSerie;
        laptop.Procesador = datos.Procesador;
        laptop.RamGb = datos.RamGb;
        laptop.Almacenamiento = datos.Almacenamiento;
        laptop.FechaCompra = datos.FechaCompra;
        laptop.PrecioCompra = datos.PrecioCompra;
        laptop.PrecioVentaSugerido = datos.PrecioVentaSugerido;
        laptop.Proveedor = datos.Proveedor;
        laptop.Estado = datos.Estado;
        laptop.Notas = datos.Notas;

        await db.SaveChangesAsync();
        TempData["Exito"] = "Cambios guardados.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> Delete(int id)
    {
        var laptop = await db.Laptops.AsNoTracking()
            .Include(l => l.Reparaciones)
            .Include(l => l.Venta)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (laptop is null) return NotFound();
        if (laptop.Venta is not null)
        {
            TempData["Error"] = "No se puede eliminar una laptop vendida. Anule primero la venta.";
            return RedirectToAction(nameof(Details), new { id });
        }
        return View(laptop);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var laptop = await db.Laptops.Include(l => l.Venta).FirstOrDefaultAsync(l => l.Id == id);
        if (laptop is null) return NotFound();
        if (laptop.Venta is not null)
        {
            TempData["Error"] = "No se puede eliminar una laptop vendida.";
            return RedirectToAction(nameof(Details), new { id });
        }

        db.Laptops.Remove(laptop);
        auditoria.Registrar("Laptop eliminada", $"#{laptop.Id} {laptop.Descripcion} · serie {laptop.NumeroSerie ?? "-"}");
        await db.SaveChangesAsync();
        TempData["Exito"] = $"Laptop {laptop.Descripcion} eliminada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AgregarReparacion(int laptopId, string descripcion, decimal costo, DateTime? fecha)
    {
        var laptop = await db.Laptops.FindAsync(laptopId);
        if (laptop is null) return NotFound();

        if (string.IsNullOrWhiteSpace(descripcion) || costo < 0)
        {
            TempData["Error"] = "Indique una descripción y un costo válido para la reparación.";
            return RedirectToAction(nameof(Details), new { id = laptopId });
        }

        db.Reparaciones.Add(new Reparacion
        {
            LaptopId = laptopId,
            Descripcion = descripcion.Trim(),
            Costo = costo,
            Fecha = fecha ?? DateTime.Today
        });
        await db.SaveChangesAsync();
        TempData["Exito"] = "Reparación registrada.";
        return RedirectToAction(nameof(Details), new { id = laptopId });
    }

    [HttpPost]
    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> EliminarReparacion(int id)
    {
        var reparacion = await db.Reparaciones.FindAsync(id);
        if (reparacion is null) return NotFound();

        db.Reparaciones.Remove(reparacion);
        auditoria.Registrar("Reparación eliminada", $"Laptop #{reparacion.LaptopId}: {reparacion.Descripcion} ({reparacion.Costo:0.00})");
        await db.SaveChangesAsync();
        TempData["Exito"] = "Reparación eliminada.";
        return RedirectToAction(nameof(Details), new { id = reparacion.LaptopId });
    }

    [HttpPost]
    public async Task<IActionResult> MarcarDisponible(int id)
    {
        var laptop = await db.Laptops.FindAsync(id);
        if (laptop is null) return NotFound();

        if (laptop.Estado == EstadoLaptop.EnReparacion)
        {
            laptop.Estado = EstadoLaptop.Disponible;
            await db.SaveChangesAsync();
            TempData["Exito"] = "La laptop está lista para la venta.";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task ValidarAsync(Laptop laptop, int? idActual, EstadoLaptop? estadoOriginal = null)
    {
        if (laptop.Estado == EstadoLaptop.Vendida && estadoOriginal != EstadoLaptop.Vendida)
            ModelState.AddModelError(nameof(Laptop.Estado), "Para vender una laptop use el módulo de Ventas.");

        if (laptop.FechaCompra.Date > DateTime.Today)
            ModelState.AddModelError(nameof(Laptop.FechaCompra), "La fecha de compra no puede ser futura.");

        if (!string.IsNullOrWhiteSpace(laptop.NumeroSerie))
        {
            laptop.NumeroSerie = laptop.NumeroSerie.Trim().ToUpperInvariant();
            var duplicada = await db.Laptops.AnyAsync(l => l.NumeroSerie == laptop.NumeroSerie && l.Id != idActual);
            if (duplicada)
                ModelState.AddModelError(nameof(Laptop.NumeroSerie), "Ya existe una laptop con ese número de serie.");
        }
    }
}
