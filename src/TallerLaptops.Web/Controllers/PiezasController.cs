using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Helpers;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.Seguridad;

namespace TallerLaptops.Web.Controllers;

/// <summary>Inventario de piezas y repuestos: RAM, discos, pantallas, cargadores y otras.</summary>
public class PiezasController(TallerContext db, Auditoria auditoria) : Controller
{
    private const string CamposEditables =
        "Categoria,Marca,Descripcion,CapacidadGb,TipoRam,VelocidadMhz,TipoDisco,TamanoPulgadas,TipoPantalla," +
        "Resolucion,Conector,PotenciaW,CompatibleCon,Cantidad,StockMinimo,PrecioCompra,PrecioVenta,Proveedor,FechaCompra,Notas";

    public async Task<IActionResult> Index(CategoriaPieza? categoria, string? buscar, bool stockBajo = false)
    {
        var todas = await db.Piezas.AsNoTracking().ToListAsync();

        // Contadores para las pestañas (sobre todo el inventario).
        ViewBag.Conteos = todas.GroupBy(p => p.Categoria).ToDictionary(g => g.Key, g => g.Count());
        ViewBag.TotalPiezas = todas.Count;
        ViewBag.ConStockBajo = todas.Count(p => p.StockBajo);

        IEnumerable<Pieza> lista = todas;
        if (categoria.HasValue) lista = lista.Where(p => p.Categoria == categoria.Value);
        if (stockBajo) lista = lista.Where(p => p.StockBajo);
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            // Búsqueda sobre el nombre completo ("8 GB DDR4", "m.2 nvme", "15.6"...), el proveedor y la compatibilidad.
            var texto = buscar.Trim();
            lista = lista.Where(p =>
                p.Nombre.Contains(texto, StringComparison.CurrentCultureIgnoreCase) ||
                (p.Proveedor?.Contains(texto, StringComparison.CurrentCultureIgnoreCase) ?? false) ||
                (p.CompatibleCon?.Contains(texto, StringComparison.CurrentCultureIgnoreCase) ?? false));
        }

        ViewBag.Categoria = categoria;
        ViewBag.Buscar = buscar;
        ViewBag.StockBajo = stockBajo;
        return View(lista.OrderBy(p => p.Categoria).ThenBy(p => p.Nombre).ToList());
    }

    public IActionResult Create(CategoriaPieza? categoria) =>
        View(new Pieza { Categoria = categoria ?? CategoriaPieza.Ram });

    [HttpPost]
    public async Task<IActionResult> Create([Bind(CamposEditables)] Pieza pieza)
    {
        Normalizar(pieza);
        Validar(pieza);
        if (!ModelState.IsValid) return View(pieza);

        db.Piezas.Add(pieza);
        await db.SaveChangesAsync();
        auditoria.Registrar("Pieza registrada", $"#{pieza.Id} {pieza.Nombre} · {pieza.Cantidad} ud. · compra {pieza.PrecioCompra:0.00}");

        TempData["Exito"] = $"Pieza registrada: {pieza.Nombre} ({pieza.Cantidad} ud.).";
        return RedirectToAction(nameof(Index), new { categoria = pieza.Categoria });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var pieza = await db.Piezas.FindAsync(id);
        return pieza is null ? NotFound() : View(pieza);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind(CamposEditables)] Pieza datos)
    {
        var pieza = await db.Piezas.FindAsync(id);
        if (pieza is null) return NotFound();

        datos.Id = id;
        Normalizar(datos);
        Validar(datos);
        if (!ModelState.IsValid) return View(datos);

        var precioAnterior = pieza.PrecioVenta;
        db.Entry(pieza).CurrentValues.SetValues(datos);
        await db.SaveChangesAsync();
        if (precioAnterior != pieza.PrecioVenta)
            auditoria.Registrar("Precio de pieza cambiado", $"#{id} {pieza.Nombre}: {precioAnterior:0.00} → {pieza.PrecioVenta:0.00}");

        TempData["Exito"] = $"Cambios guardados: {pieza.Nombre}.";
        return RedirectToAction(nameof(Index), new { categoria = pieza.Categoria });
    }

    /// <summary>Cambio rápido del precio de venta desde la lista.</summary>
    [HttpPost]
    public async Task<IActionResult> CambiarPrecio(int id, decimal precioVenta, string? volver)
    {
        var pieza = await db.Piezas.FindAsync(id);
        if (pieza is null) return NotFound();

        if (precioVenta < 0)
        {
            TempData["Error"] = "El precio de venta no puede ser negativo.";
        }
        else if (precioVenta != pieza.PrecioVenta)
        {
            var anterior = pieza.PrecioVenta;
            pieza.PrecioVenta = precioVenta;
            await db.SaveChangesAsync();
            auditoria.Registrar("Precio de pieza cambiado", $"#{id} {pieza.Nombre}: {anterior:0.00} → {precioVenta:0.00}");
            TempData["Exito"] = $"Nuevo precio de {pieza.Nombre}: {Ui.Moneda(precioVenta)}" +
                                (precioVenta < pieza.PrecioCompra ? " (¡ojo: por debajo del precio de compra!)" : ".");
        }
        return Volver(volver);
    }

    /// <summary>Suma o resta unidades (+1 al comprar una, −1 al venderla o usarla en una reparación).</summary>
    [HttpPost]
    public async Task<IActionResult> AjustarStock(int id, int cambio, string? volver)
    {
        var pieza = await db.Piezas.FindAsync(id);
        if (pieza is null) return NotFound();

        var nueva = pieza.Cantidad + cambio;
        if (cambio == 0 || nueva < 0)
        {
            TempData["Error"] = $"No quedan unidades de {pieza.Nombre}.";
            return Volver(volver);
        }

        pieza.Cantidad = nueva;
        await db.SaveChangesAsync();
        auditoria.Registrar("Stock de pieza ajustado", $"#{id} {pieza.Nombre}: {(cambio > 0 ? "+" : "")}{cambio} → quedan {nueva}");
        TempData["Exito"] = $"{pieza.Nombre}: quedan {nueva} ud." + (pieza.StockBajo ? " Stock bajo, toca reponer." : "");
        return Volver(volver);
    }

    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> Delete(int id)
    {
        var pieza = await db.Piezas.FindAsync(id);
        return pieza is null ? NotFound() : View(pieza);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pieza = await db.Piezas.FindAsync(id);
        if (pieza is null) return NotFound();

        db.Piezas.Remove(pieza);
        await db.SaveChangesAsync();
        auditoria.Registrar("Pieza eliminada", $"#{id} {pieza.Nombre} · {pieza.Cantidad} ud.");
        TempData["Exito"] = $"Pieza eliminada: {pieza.Nombre}.";
        return RedirectToAction(nameof(Index), new { categoria = pieza.Categoria });
    }

    private IActionResult Volver(string? volver) =>
        Url.IsLocalUrl(volver) ? LocalRedirect(volver) : RedirectToAction(nameof(Index));

    /// <summary>Vacía los datos que no corresponden al tipo de pieza (por si se cambió el tipo en el formulario).</summary>
    private static void Normalizar(Pieza p)
    {
        var esRamODisco = p.Categoria is CategoriaPieza.Ram or CategoriaPieza.Disco;
        if (!esRamODisco) p.CapacidadGb = null;
        if (p.Categoria != CategoriaPieza.Ram) { p.TipoRam = null; p.VelocidadMhz = null; }
        if (p.Categoria != CategoriaPieza.Disco) p.TipoDisco = null;
        if (p.Categoria != CategoriaPieza.Pantalla) { p.TamanoPulgadas = null; p.TipoPantalla = null; p.Resolucion = null; }
        if (p.Categoria is not (CategoriaPieza.Pantalla or CategoriaPieza.Cargador)) p.Conector = null;
        if (p.Categoria != CategoriaPieza.Cargador) p.PotenciaW = null;

        p.Marca = string.IsNullOrWhiteSpace(p.Marca) ? null : p.Marca.Trim();
        p.Descripcion = string.IsNullOrWhiteSpace(p.Descripcion) ? null : p.Descripcion.Trim();
    }

    private void Validar(Pieza p)
    {
        switch (p.Categoria)
        {
            case CategoriaPieza.Ram:
                if (p.CapacidadGb is null) ModelState.AddModelError(nameof(p.CapacidadGb), "Indica la capacidad de la memoria.");
                if (p.TipoRam is null) ModelState.AddModelError(nameof(p.TipoRam), "Elige el tipo de RAM (DDR3, DDR4, DDR5...).");
                break;
            case CategoriaPieza.Disco:
                if (p.CapacidadGb is null) ModelState.AddModelError(nameof(p.CapacidadGb), "Indica la capacidad del disco.");
                if (p.TipoDisco is null) ModelState.AddModelError(nameof(p.TipoDisco), "Elige el tipo de disco.");
                break;
            case CategoriaPieza.Pantalla:
                if (p.TamanoPulgadas is null) ModelState.AddModelError(nameof(p.TamanoPulgadas), "Indica el tamaño de la pantalla.");
                break;
            case CategoriaPieza.Cargador:
                if (p.PotenciaW is null) ModelState.AddModelError(nameof(p.PotenciaW), "Indica la potencia del cargador.");
                break;
            default:
                if (p.Descripcion is null) ModelState.AddModelError(nameof(p.Descripcion), "Describe la pieza (por ejemplo: batería Dell 42 Wh).");
                break;
        }

        if (p.FechaCompra.Date > DateTime.Today)
            ModelState.AddModelError(nameof(p.FechaCompra), "La fecha de compra no puede ser futura.");
    }
}
