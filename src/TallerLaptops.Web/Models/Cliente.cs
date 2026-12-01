using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TallerLaptops.Web.Models;

/// <summary>Cliente del taller: compra laptops y/o trae equipos a reparar.</summary>
public class Cliente
{
    public int Id { get; set; }

    [Display(Name = "Nombre y apellidos")]
    [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = "";

    [Display(Name = "Teléfono")]
    [StringLength(30)]
    public string? Telefono { get; set; }

    [Display(Name = "Correo electrónico")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Display(Name = "Dirección / municipio")]
    [StringLength(150)]
    public string? Direccion { get; set; }

    [StringLength(500)]
    public string? Notas { get; set; }

    [Display(Name = "Cliente desde")]
    [DataType(DataType.Date)]
    public DateTime FechaAlta { get; set; } = DateTime.Today;

    [ValidateNever]
    public List<Venta> Ventas { get; set; } = [];

    [ValidateNever]
    public List<ServicioReparacion> Servicios { get; set; } = [];

    /// <summary>Requiere cargar Ventas y Servicios.</summary>
    [NotMapped]
    public decimal TotalGastado =>
        Ventas.Sum(v => v.PrecioVenta) + Servicios.Sum(s => s.PrecioCobrado);

    /// <summary>Requiere cargar Ventas y Servicios.</summary>
    [NotMapped]
    public DateTime? UltimaVisita =>
        Ventas.Select(v => (DateTime?)v.Fecha)
              .Concat(Servicios.Select(s => (DateTime?)s.FechaIngreso))
              .Max();
}
