using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TallerLaptops.Web.Models;

/// <summary>
/// Reclamo de garantía de una laptop vendida. Su costo de atención reduce la ganancia de la venta.
/// </summary>
public class ReclamoGarantia
{
    public int Id { get; set; }

    public int VentaId { get; set; }

    [ValidateNever]
    public Venta Venta { get; set; } = null!;

    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Describa el problema.")]
    [StringLength(300)]
    public string Descripcion { get; set; } = "";

    [Display(Name = "Costo de atención")]
    [Range(0.0, 100000.0)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal CostoAtencion { get; set; }

    public bool Resuelto { get; set; }
}
