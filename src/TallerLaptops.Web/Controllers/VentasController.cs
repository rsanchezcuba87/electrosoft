using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Helpers;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.Consultas;
using TallerLaptops.Web.Services.Seguridad;

namespace TallerLaptops.Web.Controllers;

public class VentasController(TallerContext db, Auditoria auditoria) : Controller
{
    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta)
    {
        var consulta = db.Ventas.AsNoTracking()
            .Include(v => v.Laptop).ThenInclude(l => l.Reparaciones)
            .Include(v => v.Reclamos)
            .AsQueryable();

        if (desde.HasValue) consulta = consulta.Where(v => v.Fecha >= desde.Value.Date);
        if (hasta.HasValue) consulta = consulta.Where(v => v.Fecha <= hasta.Value.Date);

        ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
        ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");
        return View(await consulta.OrderByDescending(v => v.Fecha).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var venta = await db.Ventas.AsNoTracking()
            .Include(v => v.Laptop).ThenInclude(l => l.Reparaciones)
            .Include(v => v.Reclamos)
            .FirstOrDefaultAsync(v => v.Id == id);

        return venta is null ? NotFound() : View(venta);
    }

    public async Task<IActionResult> Create(int? laptopId, int? clienteId)
    {
        var venta = new Venta();
        if (clienteId.HasValue && await db.Clientes.FindAsync(clienteId.Value) is { } cliente)
        {
            venta.ClienteId = cliente.Id;
            venta.ClienteNombre = cliente.Nombre;
            venta.ClienteTelefono = cliente.Telefono;
        }
        if (laptopId.HasValue)
        {
            var laptop = await db.Laptops.FindAsync(laptopId.Value);
            if (laptop is { Estado: EstadoLaptop.Disponible })
            {
                venta.LaptopId = laptop.Id;
                venta.PrecioVenta = laptop.PrecioVentaSugerido;
            }
        }

        await CargarLaptopsDisponiblesAsync(venta.LaptopId);
        return View(venta);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [Bind("LaptopId,Fecha,ClienteId,ClienteNombre,ClienteTelefono,PrecioVenta,GarantiaDias,MetodoPago,Notas")] Venta venta)
    {
        var laptop = await db.Laptops.FindAsync(venta.LaptopId);
        if (laptop is null)
            ModelState.AddModelError(nameof(Venta.LaptopId), "Seleccione una laptop.");
        else if (laptop.Estado != EstadoLaptop.Disponible)
            ModelState.AddModelError(nameof(Venta.LaptopId), "Solo se pueden vender laptops en estado Disponible.");

        if (venta.Fecha.Date > DateTime.Today)
            ModelState.AddModelError(nameof(Venta.Fecha), "La fecha de venta no puede ser futura.");

        if (!ModelState.IsValid)
        {
            await CargarLaptopsDisponiblesAsync(venta.LaptopId);
            return View(venta);
        }

        // Alta automÃ¡tica del cliente (o se reutiliza si ya existe).
        var clienteVenta = await ClientesService.ObtenerOCrearAsync(db, venta.ClienteId, venta.ClienteNombre, venta.ClienteTelefono);
        venta.Cliente = clienteVenta;
        venta.ClienteId = clienteVenta.Id == 0 ? null : clienteVenta.Id;
        venta.ClienteNombre = clienteVenta.Nombre;
        venta.ClienteTelefono ??= clienteVenta.Telefono;

        laptop!.Estado = EstadoLaptop.Vendida;
        db.Ventas.Add(venta);
        await db.SaveChangesAsync();

        auditoria.Registrar("Venta registrada", $"Venta #{venta.Id} · {laptop.Descripcion} · {venta.ClienteNombre} · {venta.PrecioVenta:0.00}");
        TempData["Exito"] = $"Venta registrada: {laptop.Descripcion} a {venta.ClienteNombre}.";
        return RedirectToAction(nameof(Details), new { id = venta.Id });
    }

    /// <summary>Anula una venta (devolución): la laptop vuelve al inventario como disponible.</summary>
    [HttpPost]
    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> Anular(int id)
    {
        var venta = await db.Ventas.Include(v => v.Laptop).FirstOrDefaultAsync(v => v.Id == id);
        if (venta is null) return NotFound();

        venta.Laptop.Estado = EstadoLaptop.Disponible;
        db.Ventas.Remove(venta);
        auditoria.Registrar("Venta anulada", $"Venta #{venta.Id} · {venta.Laptop.Descripcion} · {venta.ClienteNombre} · {venta.PrecioVenta:0.00}");
        await db.SaveChangesAsync();

        TempData["Exito"] = $"Venta anulada. {venta.Laptop.Descripcion} volvió al inventario.";
        return RedirectToAction("Details", "Laptops", new { id = venta.LaptopId });
    }

    [HttpPost]
    public async Task<IActionResult> AgregarReclamo(int ventaId, string descripcion, decimal costoAtencion)
    {
        if (!await db.Ventas.AnyAsync(v => v.Id == ventaId)) return NotFound();

        if (string.IsNullOrWhiteSpace(descripcion) || costoAtencion < 0)
        {
            TempData["Error"] = "Indique la descripción del reclamo y un costo válido.";
            return RedirectToAction(nameof(Details), new { id = ventaId });
        }

        db.ReclamosGarantia.Add(new ReclamoGarantia
        {
            VentaId = ventaId,
            Descripcion = descripcion.Trim(),
            CostoAtencion = costoAtencion,
            Fecha = DateTime.Today
        });
        await db.SaveChangesAsync();
        TempData["Exito"] = "Reclamo de garantía registrado.";
        return RedirectToAction(nameof(Details), new { id = ventaId });
    }

    [HttpPost]
    public async Task<IActionResult> ResolverReclamo(int id)
    {
        var reclamo = await db.ReclamosGarantia.FindAsync(id);
        if (reclamo is null) return NotFound();

        reclamo.Resuelto = true;
        await db.SaveChangesAsync();
        TempData["Exito"] = "Reclamo marcado como resuelto.";
        return RedirectToAction(nameof(Details), new { id = reclamo.VentaId });
    }

    private async Task CargarLaptopsDisponiblesAsync(int seleccionada)
    {
        ViewBag.Clientes = await ClientesService.ListaParaSelectorAsync(db);

        var disponibles = await db.Laptops.AsNoTracking()
            .Where(l => l.Estado == EstadoLaptop.Disponible)
            .OrderBy(l => l.Marca).ThenBy(l => l.Modelo)
            .ToListAsync();

        ViewBag.Laptops = new SelectList(
            disponibles.Select(l => new
            {
                l.Id,
                Texto = $"{l.Descripcion} · {l.NumeroSerie ?? "sin serie"} · sugerido {Ui.Moneda(l.PrecioVentaSugerido)}"
            }),
            "Id", "Texto", seleccionada);

        // Precios sugeridos para autocompletar el precio en el formulario.
        ViewBag.PreciosSugeridos = disponibles.ToDictionary(l => l.Id, l => l.PrecioVentaSugerido);
    }
}
