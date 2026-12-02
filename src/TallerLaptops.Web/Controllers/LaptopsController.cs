using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Helpers;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.Consultas;
using TallerLaptops.Web.Services.Seguridad;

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
        ViewBag.FotosPrincipales = await FotosPrincipalesAsync();
        return View(await consulta.OrderByDescending(l => l.FechaCompra).ToListAsync());
    }

    /// <summary>Escaparate: laptops disponibles para la venta, con su foto, especificaciones y precio.</summary>
    public async Task<IActionResult> Catalogo()
    {
        var disponibles = await db.Laptops.AsNoTracking()
            .Where(l => l.Estado == EstadoLaptop.Disponible)
            .OrderBy(l => l.PrecioVentaSugerido)
            .ToListAsync();

        ViewBag.FotosPrincipales = await FotosPrincipalesAsync();
        return View(disponibles);
    }

    public async Task<IActionResult> Details(int id)
    {
        var laptop = await db.Laptops.AsNoTracking()
            .Include(l => l.Reparaciones)
            .Include(l => l.Venta).ThenInclude(v => v!.Reclamos)
            .FirstOrDefaultAsync(l => l.Id == id);
        if (laptop is null) return NotFound();

        // Fotos sin sus bytes (las imágenes se piden aparte con la acción Foto).
        laptop.Fotos = await db.FotosLaptop.AsNoTracking()
            .Where(f => f.LaptopId == id)
            .OrderByDescending(f => f.EsPrincipal).ThenBy(f => f.Id)
            .Select(f => new FotoLaptop { Id = f.Id, LaptopId = f.LaptopId, EsPrincipal = f.EsPrincipal, Credito = f.Credito, FuenteUrl = f.FuenteUrl })
            .ToListAsync();

        ViewBag.PiezasConStock = await PiezasService.ConStockAsync(db);
        return View(laptop);
    }

    // ---------- Fotos ----------

    /// <summary>Devuelve la imagen de una foto (solo con sesión iniciada, como el resto de la web).</summary>
    [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> Foto(int id)
    {
        var foto = await db.FotosLaptop.AsNoTracking()
            .Where(f => f.Id == id)
            .Select(f => new { f.Datos, f.TipoContenido })
            .FirstOrDefaultAsync();

        return foto is null ? NotFound() : File(foto.Datos, foto.TipoContenido);
    }

    [HttpPost]
    [RequestSizeLimit(100 * 1024 * 1024)]
    public async Task<IActionResult> SubirFotos(int laptopId, List<IFormFile> fotos)
    {
        var laptop = await db.Laptops.FindAsync(laptopId);
        if (laptop is null) return NotFound();

        const int maximoPorLaptop = 12;
        var existentes = await db.FotosLaptop.CountAsync(f => f.LaptopId == laptopId);
        var hayPrincipal = await db.FotosLaptop.AnyAsync(f => f.LaptopId == laptopId && f.EsPrincipal);

        if (fotos.Count == 0)
        {
            TempData["Error"] = "Elige al menos una foto.";
            return RedirectToAction(nameof(Details), new { id = laptopId });
        }

        var subidas = 0;
        var rechazadas = new List<string>();
        foreach (var archivo in fotos)
        {
            if (existentes + subidas >= maximoPorLaptop)
            {
                rechazadas.Add($"{archivo.FileName} (máximo {maximoPorLaptop} fotos por laptop)");
                continue;
            }
            if (archivo.Length == 0 || archivo.Length > Imagenes.TamanoMaximo)
            {
                rechazadas.Add($"{archivo.FileName} (pesa más de 8 MB)");
                continue;
            }

            using var memoria = new MemoryStream();
            await archivo.CopyToAsync(memoria);
            var datos = memoria.ToArray();
            var tipo = Imagenes.DetectarTipo(datos);
            if (tipo is null)
            {
                rechazadas.Add($"{archivo.FileName} (no es una foto JPG, PNG o WebP)");
                continue;
            }

            db.FotosLaptop.Add(new FotoLaptop
            {
                LaptopId = laptopId,
                Datos = datos,
                TipoContenido = tipo,
                EsPrincipal = !hayPrincipal && subidas == 0,
                FechaSubida = DateTime.Now
            });
            subidas++;
        }

        await db.SaveChangesAsync();
        if (subidas > 0)
        {
            auditoria.Registrar("Fotos subidas", $"Laptop #{laptopId} {laptop.Descripcion}: {subidas} foto(s)");
            TempData["Exito"] = subidas == 1 ? "Foto añadida." : $"{subidas} fotos añadidas.";
        }
        if (rechazadas.Count > 0)
            TempData["Error"] = "No se subieron: " + string.Join("; ", rechazadas) + ".";

        return RedirectToAction(nameof(Details), new { id = laptopId });
    }

    [HttpPost]
    public async Task<IActionResult> FotoPrincipal(int id)
    {
        var foto = await db.FotosLaptop.FindAsync(id);
        if (foto is null) return NotFound();

        await db.FotosLaptop
            .Where(f => f.LaptopId == foto.LaptopId && f.Id != id && f.EsPrincipal)
            .ExecuteUpdateAsync(s => s.SetProperty(f => f.EsPrincipal, false));
        foto.EsPrincipal = true;
        await db.SaveChangesAsync();

        TempData["Exito"] = "Foto principal cambiada.";
        return RedirectToAction(nameof(Details), new { id = foto.LaptopId });
    }

    [HttpPost]
    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> EliminarFoto(int id)
    {
        var foto = await db.FotosLaptop.FindAsync(id);
        if (foto is null) return NotFound();

        db.FotosLaptop.Remove(foto);
        await db.SaveChangesAsync();

        // Si era la principal, la siguiente pasa a serlo.
        if (foto.EsPrincipal)
        {
            var siguiente = await db.FotosLaptop.Where(f => f.LaptopId == foto.LaptopId).OrderBy(f => f.Id).FirstOrDefaultAsync();
            if (siguiente is not null)
            {
                siguiente.EsPrincipal = true;
                await db.SaveChangesAsync();
            }
        }

        auditoria.Registrar("Foto eliminada", $"Laptop #{foto.LaptopId}, foto #{id}");
        TempData["Exito"] = "Foto eliminada.";
        return RedirectToAction(nameof(Details), new { id = foto.LaptopId });
    }

    /// <summary>LaptopId → Id de su foto principal (sin cargar las imágenes).</summary>
    private async Task<Dictionary<int, int>> FotosPrincipalesAsync() =>
        (await db.FotosLaptop.AsNoTracking()
            .Where(f => f.EsPrincipal)
            .Select(f => new { f.LaptopId, f.Id })
            .ToListAsync())
        .GroupBy(f => f.LaptopId)
        .ToDictionary(g => g.Key, g => g.Min(f => f.Id));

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

    /// <summary>
    /// Registra una reparación. Si se elige una pieza del inventario, se descuenta del stock y,
    /// si no se indicó costo, se usa su precio de compra (es lo que le costó al taller).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AgregarReparacion(int laptopId, string? descripcion, decimal? costo, DateTime? fecha,
                                                       int? piezaId, int cantidadPieza = 1)
    {
        var laptop = await db.Laptops.FindAsync(laptopId);
        if (laptop is null) return NotFound();

        Pieza? pieza = null;
        if (piezaId is { } idPieza)
        {
            pieza = await db.Piezas.FindAsync(idPieza);
            if (pieza is null || cantidadPieza < 1 || pieza.Cantidad < cantidadPieza)
            {
                TempData["Error"] = pieza is null
                    ? "La pieza elegida ya no existe."
                    : $"No hay suficientes unidades de {pieza.Nombre} (quedan {pieza.Cantidad}).";
                return RedirectToAction(nameof(Details), new { id = laptopId });
            }
            if (string.IsNullOrWhiteSpace(descripcion))
                descripcion = $"Instalada: {pieza.Nombre}" + (cantidadPieza > 1 ? $" (x{cantidadPieza})" : "");
            costo ??= pieza.PrecioCompra * cantidadPieza;
        }

        if (string.IsNullOrWhiteSpace(descripcion) || costo is null or < 0)
        {
            TempData["Error"] = "Indique una descripción y un costo válido para la reparación.";
            return RedirectToAction(nameof(Details), new { id = laptopId });
        }

        db.Reparaciones.Add(new Reparacion
        {
            LaptopId = laptopId,
            Descripcion = descripcion.Trim(),
            Costo = costo.Value,
            Fecha = fecha ?? DateTime.Today,
            PiezaId = pieza?.Id,
            CantidadPieza = pieza is null ? null : cantidadPieza
        });
        if (pieza is not null) pieza.Cantidad -= cantidadPieza;
        await db.SaveChangesAsync();

        if (pieza is not null)
        {
            auditoria.Registrar("Pieza usada en laptop", $"Laptop #{laptopId} {laptop.Descripcion}: {pieza.Nombre} x{cantidadPieza} · quedan {pieza.Cantidad}");
            TempData["Exito"] = $"Reparación registrada. {pieza.Nombre}: quedan {pieza.Cantidad} en stock" +
                                (pieza.StockBajo ? " (stock bajo, toca reponer)." : ".");
        }
        else
        {
            TempData["Exito"] = "Reparación registrada.";
        }
        return RedirectToAction(nameof(Details), new { id = laptopId });
    }

    [HttpPost]
    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> EliminarReparacion(int id)
    {
        var reparacion = await db.Reparaciones.FindAsync(id);
        if (reparacion is null) return NotFound();

        // Si usó una pieza del inventario, las unidades vuelven al stock.
        if (reparacion.PiezaId is { } idPieza && reparacion.CantidadPieza is { } usadas &&
            await db.Piezas.FindAsync(idPieza) is { } pieza)
        {
            pieza.Cantidad += usadas;
        }

        db.Reparaciones.Remove(reparacion);
        auditoria.Registrar("Reparación eliminada", $"Laptop #{reparacion.LaptopId}: {reparacion.Descripcion} ({reparacion.Costo:0.00})" +
                            (reparacion.PiezaId is null ? "" : $" · {reparacion.CantidadPieza} ud. devueltas al stock"));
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
