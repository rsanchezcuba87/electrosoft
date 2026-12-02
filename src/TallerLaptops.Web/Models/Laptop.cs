using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using TallerLaptops.Web.Services.ReglasNegocio;

namespace TallerLaptops.Web.Models;

public enum EstadoLaptop
{
    EnReparacion,
    Disponible,
    Vendida
}

/// <summary>
/// Laptop comprada por el taller. Recorre el ciclo: compra → reparación → disponible → vendida.
/// </summary>
public class Laptop
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(50)]
    public string Marca { get; set; } = "";

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(80)]
    public string Modelo { get; set; } = "";

    [Display(Name = "Número de serie")]
    [StringLength(60)]
    public string? NumeroSerie { get; set; }

    [StringLength(80)]
    public string? Procesador { get; set; }

    [Display(Name = "RAM (GB)")]
    [Range(1, 256, ErrorMessage = "La RAM debe estar entre 1 y 256 GB.")]
    public int? RamGb { get; set; }

    [StringLength(60)]
    public string? Almacenamiento { get; set; }

    [Display(Name = "Fecha de compra")]
    [DataType(DataType.Date)]
    public DateTime FechaCompra { get; set; } = DateTime.Today;

    [Display(Name = "Precio de compra")]
    [Range(0.0, 100000.0, ErrorMessage = "Ingrese un valor entre 0 y 100,000.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioCompra { get; set; }

    [Display(Name = "Precio de venta sugerido")]
    [Range(0.0, 100000.0, ErrorMessage = "Ingrese un valor entre 0 y 100,000.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioVentaSugerido { get; set; }

    [StringLength(100)]
    public string? Proveedor { get; set; }

    public EstadoLaptop Estado { get; set; } = EstadoLaptop.EnReparacion;

    [StringLength(500)]
    public string? Notas { get; set; }

    [ValidateNever]
    public List<Reparacion> Reparaciones { get; set; } = [];

    [ValidateNever]
    public Venta? Venta { get; set; }

    /// <summary>Fotos de la laptop. No se cargan en las listas (pesan); se consultan aparte.</summary>
    [ValidateNever]
    public List<FotoLaptop> Fotos { get; set; } = [];

    [NotMapped]
    public string Descripcion => $"{Marca} {Modelo}";

    [NotMapped]
    public decimal CostoReparaciones => Reparaciones.Sum(r => r.Costo);

    [NotMapped]
    public decimal CostoTotal => CalculadoraGanancias.CostoTotalLaptop(this);

    [NotMapped]
    public decimal GananciaEstimada => PrecioVentaSugerido - CostoTotal;

    public int DiasEnInventario(DateTime hoy) => (hoy.Date - FechaCompra.Date).Days;
}
