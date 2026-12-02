using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Data;
using TallerLaptops.Web.Models;

namespace TallerLaptops.Web.Services.Consultas;

public static class PiezasService
{
    /// <summary>Piezas con unidades disponibles, para elegirlas en una reparación.</summary>
    public static async Task<List<Pieza>> ConStockAsync(TallerContext db) =>
        (await db.Piezas.AsNoTracking().Where(p => p.Cantidad > 0).ToListAsync())
            .OrderBy(p => p.Categoria).ThenBy(p => p.Nombre)
            .ToList();
}
