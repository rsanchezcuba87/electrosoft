using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TallerLaptops.Web.Models;

/// <summary>
/// Foto de una laptop del inventario. La imagen se guarda en la propia base de datos (bytea),
/// así una copia de seguridad de PostgreSQL incluye también las fotos.
/// </summary>
public class FotoLaptop
{
    public int Id { get; set; }

    public int LaptopId { get; set; }

    [ValidateNever]
    public Laptop Laptop { get; set; } = null!;

    public byte[] Datos { get; set; } = [];

    [StringLength(40)]
    public string TipoContenido { get; set; } = "image/jpeg";

    /// <summary>La foto que se muestra en listas y en el catálogo.</summary>
    public bool EsPrincipal { get; set; }

    public DateTime FechaSubida { get; set; } = DateTime.Now;

    /// <summary>Crédito obligatorio para fotos con licencia libre (autor y licencia). Vacío en fotos propias.</summary>
    [StringLength(300)]
    public string? Credito { get; set; }

    /// <summary>Página de origen de la foto (por ejemplo, su ficha en Wikimedia Commons).</summary>
    [StringLength(500)]
    public string? FuenteUrl { get; set; }
}
