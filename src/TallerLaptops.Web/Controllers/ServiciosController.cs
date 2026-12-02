using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Helpers;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.Consultas;
using TallerLaptops.Web.Services.Seguridad;

namespace TallerLaptops.Web.Controllers;

/// <summary>Reparaciones de equipos de clientes (no forman parte del inventario).</summary>
public class ServiciosController(TallerContext db, Auditoria auditoria) : Controller
{
    private const string CamposEditables =
        "FechaIngreso,ClienteId,ClienteNombre,ClienteTelefono,Equipo,Problema,Diagnostico,CostoRepuestos,PrecioCobrado,Estado,FechaEntrega,GarantiaDias";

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

    public async Task<IActionResult> Create(int? clienteId)
    {
        var servicio = new ServicioReparacion();
        if (clienteId.HasValue && await db.Clientes.FindAsync(clienteId.Value) is { } cliente)
        {
            servicio.ClienteId = cliente.Id;
            servicio.ClienteNombre = cliente.Nombre;
            servicio.ClienteTelefono = cliente.Telefono;
        }
        await CargarClientesAsync();
        return View(servicio);
    }

    [HttpPost]
    public async Task<IActionResult> Create([Bind(CamposEditables)] ServicioReparacion servicio)
    {
        Normalizar(servicio);
        Validar(servicio);
        if (!ModelState.IsValid)
        {
            await CargarClientesAsync();
            return View(servicio);
        }

        await AsignarClienteAsync(servicio);
        db.Servicios.Add(servicio);
        await db.SaveChangesAsync();
        auditoria.Registrar("Equipo recibido", $"Servicio #{servicio.Id} · {servicio.ClienteNombre} · {servicio.Equipo}");
        TempData["Exito"] = $"Servicio #{servicio.Id} registrado para {servicio.ClienteNombre}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var servicio = await db.Servicios.Include(s => s.Piezas).FirstOrDefaultAsync(s => s.Id == id);
        if (servicio is null) return NotFound();
        await CargarClientesAsync();
        return View(servicio);
    }

    /// <summary>
    /// Usa una pieza del inventario en este servicio: se descuenta del stock, su precio de compra se suma
    /// al costo de repuestos y su precio de venta al precio cobrado (que se puede ajustar después).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AgregarPieza(int servicioId, int piezaId, int cantidad = 1)
    {
        var servicio = await db.Servicios.FindAsync(servicioId);
        if (servicio is null) return NotFound();

        var pieza = await db.Piezas.FindAsync(piezaId);
        if (pieza is null || cantidad < 1 || pieza.Cantidad < cantidad)
        {
            TempData["Error"] = pieza is null
                ? "Elige una pieza del inventario."
                : $"No hay suficientes unidades de {pieza.Nombre} (quedan {pieza.Cantidad}).";
            return RedirectToAction(nameof(Edit), new { id = servicioId });
        }

        db.PiezasServicio.Add(new PiezaServicio
        {
            ServicioId = servicioId,
            PiezaId = pieza.Id,
            Descripcion = pieza.Nombre,
            Cantidad = cantidad,
            CostoUnitario = pieza.PrecioCompra,
            PrecioUnitario = pieza.PrecioVenta
        });
        pieza.Cantidad -= cantidad;
        servicio.CostoRepuestos += pieza.PrecioCompra * cantidad;
        servicio.PrecioCobrado += pieza.PrecioVenta * cantidad;
        await db.SaveChangesAsync();

        auditoria.Registrar("Pieza usada en servicio", $"Servicio #{servicioId} ({servicio.ClienteNombre}): {pieza.Nombre} x{cantidad} · quedan {pieza.Cantidad}");
        TempData["Exito"] = $"{pieza.Nombre} añadida al servicio. Quedan {pieza.Cantidad} en stock" +
                            (pieza.StockBajo ? " (stock bajo, toca reponer)." : ".");
        return RedirectToAction(nameof(Edit), new { id = servicioId });
    }

    /// <summary>Quita una pieza del servicio: vuelve al stock y se restan sus importes.</summary>
    [HttpPost]
    public async Task<IActionResult> QuitarPieza(int id)
    {
        var usada = await db.PiezasServicio.Include(ps => ps.Servicio).FirstOrDefaultAsync(ps => ps.Id == id);
        if (usada is null) return NotFound();

        if (usada.PiezaId is { } idPieza && await db.Piezas.FindAsync(idPieza) is { } pieza)
            pieza.Cantidad += usada.Cantidad;

        var servicio = usada.Servicio;
        servicio.CostoRepuestos = Math.Max(0, servicio.CostoRepuestos - usada.CostoTotal);
        servicio.PrecioCobrado = Math.Max(0, servicio.PrecioCobrado - usada.PrecioTotal);
        db.PiezasServicio.Remove(usada);
        await db.SaveChangesAsync();

        auditoria.Registrar("Pieza quitada de servicio", $"Servicio #{servicio.Id}: {usada.Descripcion} x{usada.Cantidad} devuelta al stock");
        TempData["Exito"] = $"{usada.Descripcion} quitada del servicio y devuelta al stock.";
        return RedirectToAction(nameof(Edit), new { id = servicio.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind(CamposEditables)] ServicioReparacion datos)
    {
        var servicio = await db.Servicios.FindAsync(id);
        if (servicio is null) return NotFound();

        datos.Id = id;
        Normalizar(datos);
        Validar(datos);
        if (!ModelState.IsValid)
        {
            await CargarClientesAsync();
            datos.Piezas = await db.PiezasServicio.AsNoTracking().Where(ps => ps.ServicioId == id).ToListAsync();
            return View(datos);
        }

        await AsignarClienteAsync(datos);
        db.Entry(servicio).CurrentValues.SetValues(datos);
        servicio.Cliente = datos.Cliente;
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

    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> Delete(int id)
    {
        var servicio = await db.Servicios.FindAsync(id);
        return servicio is null ? NotFound() : View(servicio);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var servicio = await db.Servicios.FindAsync(id);
        if (servicio is null) return NotFound();

        db.Servicios.Remove(servicio);
        auditoria.Registrar("Servicio eliminado", $"#{servicio.Id} {servicio.ClienteNombre} · {servicio.Equipo} · cobrado {servicio.PrecioCobrado:0.00}");
        await db.SaveChangesAsync();
        TempData["Exito"] = $"Servicio #{id} eliminado.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Alta automÃ¡tica del cliente (o se reutiliza si ya existe).</summary>
    private async Task AsignarClienteAsync(ServicioReparacion s)
    {
        var cliente = await ClientesService.ObtenerOCrearAsync(db, s.ClienteId, s.ClienteNombre, s.ClienteTelefono);
        s.Cliente = cliente;
        s.ClienteId = cliente.Id == 0 ? null : cliente.Id;
        s.ClienteNombre = cliente.Nombre;
        s.ClienteTelefono ??= cliente.Telefono;
    }

    /// <summary>Listas para los selectores del formulario: clientes y piezas con stock.</summary>
    private async Task CargarClientesAsync()
    {
        ViewBag.Clientes = await ClientesService.ListaParaSelectorAsync(db);
        ViewBag.PiezasConStock = await PiezasService.ConStockAsync(db);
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
