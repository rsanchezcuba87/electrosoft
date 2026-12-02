using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TallerLaptops.Web.Models;

/// <summary>
/// Pieza del inventario usada en la reparación de un equipo de cliente.
/// Guarda una copia del nombre y de los precios del momento, para que el historial no cambie
/// si después se edita o se elimina la pieza del inventario.
/// </summary>
public class PiezaServicio
{
    public int Id { get; set; }

    public int ServicioId { get; set; }

    [ValidateNever]
    public ServicioReparacion Servicio { get; set; } = null!;

    public int? PiezaId { get; set; }

    [ValidateNever]
    public Pieza? Pieza { get; set; }

    [StringLength(200)]
    public string Descripcion { get; set; } = "";

    public int Cantidad { get; set; } = 1;

    [Column(TypeName = "decimal(10,2)")]
    public decimal CostoUnitario { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioUnitario { get; set; }

    [NotMapped]
    public decimal CostoTotal => CostoUnitario * Cantidad;

    [NotMapped]
    public decimal PrecioTotal => PrecioUnitario * Cantidad;
}
