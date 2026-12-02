using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Helpers;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.Consultas;
using TallerLaptops.Web.Services.Seguridad;

namespace TallerLaptops.Web.Controllers;

/// <summary>Alta, baja, edición y ficha (historial) de los clientes del taller.</summary>
public class ClientesController(TallerContext db, Auditoria auditoria) : Controller
{
    private const string CamposEditables = "Nombre,Telefono,Email,Direccion,Notas";

    public async Task<IActionResult> Index(string? buscar)
    {
        var consulta = db.Clientes.AsNoTracking()
            .Include(c => c.Ventas)
            .Include(c => c.Servicios)
            .AsSplitQuery()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = $"%{buscar.Trim()}%";
            consulta = consulta.Where(c =>
                EF.Functions.ILike(c.Nombre, texto) ||
                (c.Telefono != null && EF.Functions.ILike(c.Telefono, texto)) ||
                (c.Email != null && EF.Functions.ILike(c.Email, texto)) ||
                (c.Direccion != null && EF.Functions.ILike(c.Direccion, texto)));
        }

        ViewBag.Buscar = buscar;
        return View(await consulta.OrderBy(c => c.Nombre).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var cliente = await db.Clientes.AsNoTracking()
            .Include(c => c.Ventas).ThenInclude(v => v.Laptop).ThenInclude(l => l.Reparaciones)
            .Include(c => c.Ventas).ThenInclude(v => v.Reclamos)
            .Include(c => c.Servicios)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == id);

        return cliente is null ? NotFound() : View(cliente);
    }

    public IActionResult Create() => View(new Cliente());

    [HttpPost]
    public async Task<IActionResult> Create([Bind(CamposEditables)] Cliente cliente)
    {
        await ValidarAsync(cliente);
        if (!ModelState.IsValid) return View(cliente);

        cliente.FechaAlta = DateTime.Today;
        db.Clientes.Add(cliente);
        await db.SaveChangesAsync();

        auditoria.Registrar("Cliente dado de alta", $"#{cliente.Id} {cliente.Nombre}");
        TempData["Exito"] = $"Cliente {cliente.Nombre} dado de alta.";
        return RedirectToAction(nameof(Details), new { id = cliente.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cliente = await db.Clientes.FindAsync(id);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind(CamposEditables)] Cliente datos)
    {
        var cliente = await db.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();

        datos.Id = id;
        await ValidarAsync(datos);
        if (!ModelState.IsValid) return View(datos);

        cliente.Nombre = datos.Nombre.Trim();
        cliente.Telefono = datos.Telefono;
        cliente.Email = datos.Email;
        cliente.Direccion = datos.Direccion;
        cliente.Notas = datos.Notas;
        await db.SaveChangesAsync();

        TempData["Exito"] = $"Datos de {cliente.Nombre} actualizados.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await db.Clientes.AsNoTracking()
            .Include(c => c.Ventas)
            .Include(c => c.Servicios)
            .FirstOrDefaultAsync(c => c.Id == id);

        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = Rol.Dueno)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await db.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();

        var compras = await db.Ventas.CountAsync(v => v.ClienteId == id);
        var servicios = await db.Servicios.CountAsync(s => s.ClienteId == id);
        if (compras + servicios > 0)
        {
            TempData["Error"] = $"No se puede dar de baja a {cliente.Nombre}: tiene {compras} compra(s) y " +
                                $"{servicios} servicio(s) registrados. Se conserva para no perder el historial.";
            return RedirectToAction(nameof(Details), new { id });
        }

        db.Clientes.Remove(cliente);
        auditoria.Registrar("Cliente dado de baja", $"#{cliente.Id} {cliente.Nombre}");
        await db.SaveChangesAsync();
        TempData["Exito"] = $"Cliente {cliente.Nombre} dado de baja.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Evita dar de alta dos veces al mismo cliente (mismo teléfono).</summary>
    private async Task ValidarAsync(Cliente cliente)
    {
        var digitos = ClientesService.SoloDigitos(cliente.Telefono);
        if (digitos.Length < 6) return;

        var otros = await db.Clientes.AsNoTracking()
            .Where(c => c.Id != cliente.Id && c.Telefono != null)
            .ToListAsync();
        var repetido = otros.FirstOrDefault(c => ClientesService.SoloDigitos(c.Telefono) == digitos);
        if (repetido is not null)
            ModelState.AddModelError(nameof(Cliente.Telefono), $"Ese teléfono ya pertenece a {repetido.Nombre}.");
    }
}
