using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TallerLaptops.Web.Models;

/// <summary>
/// Trabajo hecho a una laptop del inventario antes de venderla (repuestos, mano de obra).
/// Su costo se suma al costo total de la laptop.
/// </summary>
public class Reparacion
{
    public int Id { get; set; }

    public int LaptopId { get; set; }

    [ValidateNever]
    public Laptop Laptop { get; set; } = null!;

    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Describa la reparación.")]
    [StringLength(200)]
    public string Descripcion { get; set; } = "";

    [Range(0.0, 100000.0, ErrorMessage = "Ingrese un costo válido.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Costo { get; set; }

    /// <summary>Pieza del inventario instalada en esta reparación (si se usó una). Se descontó del stock.</summary>
    public int? PiezaId { get; set; }

    [ValidateNever]
    public Pieza? Pieza { get; set; }

    /// <summary>Unidades de la pieza usadas (se devuelven al stock si se elimina la reparación).</summary>
    public int? CantidadPieza { get; set; }
}
