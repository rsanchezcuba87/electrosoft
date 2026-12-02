using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using TallerLaptops.Web.Services.ReglasNegocio;

namespace TallerLaptops.Web.Models;

public class Venta
{
    public int Id { get; set; }

    [Display(Name = "Laptop")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una laptop.")]
    public int LaptopId { get; set; }

    [ValidateNever]
    public Laptop Laptop { get; set; } = null!;

    [Display(Name = "Fecha de venta")]
    [DataType(DataType.Date)]
    public DateTime Fecha { get; set; } = DateTime.Today;

    /// <summary>Ficha del cliente. Nombre y teléfono se copian también en la venta para conservar el dato histórico.</summary>
    [Display(Name = "Cliente registrado")]
    public int? ClienteId { get; set; }

    [ValidateNever]
    public Cliente? Cliente { get; set; }

    [Display(Name = "Cliente")]
    [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
    [StringLength(100)]
    public string ClienteNombre { get; set; } = "";

    [Display(Name = "Teléfono")]
    [StringLength(30)]
    public string? ClienteTelefono { get; set; }

    [Display(Name = "Precio de venta")]
    [Range(0.01, 100000.0, ErrorMessage = "El precio debe ser mayor que 0.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioVenta { get; set; }

    [Display(Name = "Garantía (días)")]
    [Range(0, 730, ErrorMessage = "La garantía debe estar entre 0 y 730 días.")]
    public int GarantiaDias { get; set; } = 90;

    [Display(Name = "Método de pago")]
    [StringLength(30)]
    public string? MetodoPago { get; set; }

    [StringLength(500)]
    public string? Notas { get; set; }

    [ValidateNever]
    public List<ReclamoGarantia> Reclamos { get; set; } = [];

    [NotMapped]
    public DateTime FechaFinGarantia => GarantiaHelper.FechaFin(Fecha, GarantiaDias);

    /// <summary>Requiere cargar Laptop.Reparaciones y Reclamos.</summary>
    /// <remarks>ValidateNever: la validación de MVC no debe evaluarla al recibir un formulario (Laptop aún es null).</remarks>
    [NotMapped]
    [ValidateNever]
    public decimal Ganancia => CalculadoraGanancias.GananciaVenta(this);
}
