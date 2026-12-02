using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Models;

namespace TallerLaptops.Web.Services.Consultas;

/// <summary>Alta automática de clientes al registrar ventas y servicios, sin crear duplicados.</summary>
public static class ClientesService
{
    /// <summary>Deja solo los dígitos de un teléfono: "+53 5234-1187" → "5352341187".</summary>
    public static string SoloDigitos(string? telefono) =>
        new((telefono ?? "").Where(char.IsDigit).ToArray());

    /// <summary>
    /// Devuelve el cliente para una venta o servicio:
    /// el elegido en la lista; si no se eligió, uno existente con el mismo teléfono o nombre;
    /// y si no existe, lo da de alta. No guarda los cambios (lo hace quien llama).
    /// </summary>
    public static async Task<Cliente> ObtenerOCrearAsync(TallerContext db, int? clienteId, string nombre, string? telefono)
    {
        nombre = nombre.Trim();
        telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim();

        if (clienteId is { } id && await db.Clientes.FindAsync(id) is { } elegido)
        {
            elegido.Telefono ??= telefono;
            return elegido;
        }

        var digitos = SoloDigitos(telefono);
        if (digitos.Length >= 6)
        {
            var conTelefono = await db.Clientes.Where(c => c.Telefono != null).ToListAsync();
            var porTelefono = conTelefono.FirstOrDefault(c => SoloDigitos(c.Telefono) == digitos);
            if (porTelefono is not null) return porTelefono;
        }

        var porNombre = await db.Clientes.FirstOrDefaultAsync(c => c.Nombre.ToLower() == nombre.ToLower());
        if (porNombre is not null)
        {
            porNombre.Telefono ??= telefono;
            return porNombre;
        }

        var nuevo = new Cliente { Nombre = nombre, Telefono = telefono, FechaAlta = DateTime.Today };
        db.Clientes.Add(nuevo);
        return nuevo;
    }

    /// <summary>Lista de clientes para los selectores de los formularios.</summary>
    public static Task<List<Cliente>> ListaParaSelectorAsync(TallerContext db) =>
        db.Clientes.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync();
}
