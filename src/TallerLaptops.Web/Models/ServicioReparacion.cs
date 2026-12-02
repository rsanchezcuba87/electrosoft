using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TallerLaptops.Web.Services.ReglasNegocio;

namespace TallerLaptops.Web.Models;

public enum EstadoServicio
{
    Recibido,
    EnProceso,
    Listo,
    Entregado
}

/// <summary>
/// Reparación de una laptop que trae un cliente (no forma parte del inventario).
/// </summary>
public class ServicioReparacion
{
    public int Id { get; set; }

    [Display(Name = "Fecha de ingreso")]
    [DataType(DataType.Date)]
    public DateTime FechaIngreso { get; set; } = DateTime.Today;

    /// <summary>Ficha del cliente. Nombre y teléfono se copian también en el servicio para conservar el dato histórico.</summary>
    [Display(Name = "Cliente registrado")]
    public int? ClienteId { get; set; }

    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public Cliente? Cliente { get; set; }

    [Display(Name = "Cliente")]
    [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
    [StringLength(100)]
    public string ClienteNombre { get; set; } = "";

    [Display(Name = "Teléfono")]
    [StringLength(30)]
    public string? ClienteTelefono { get; set; }

    [Required(ErrorMessage = "Indique el equipo.")]
    [StringLength(100)]
    public string Equipo { get; set; } = "";

    [Display(Name = "Problema reportado")]
    [Required(ErrorMessage = "Describa el problema.")]
    [StringLength(300)]
    public string Problema { get; set; } = "";

    [Display(Name = "Diagnóstico / trabajo realizado")]
    [StringLength(500)]
    public string? Diagnostico { get; set; }

    [Display(Name = "Costo de repuestos")]
    [Range(0.0, 100000.0, ErrorMessage = "Ingrese un valor válido.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal CostoRepuestos { get; set; }

    [Display(Name = "Precio cobrado")]
    [Range(0.0, 100000.0, ErrorMessage = "Ingrese un valor válido.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioCobrado { get; set; }

    public EstadoServicio Estado { get; set; } = EstadoServicio.Recibido;

    [Display(Name = "Fecha de entrega")]
    [DataType(DataType.Date)]
    public DateTime? FechaEntrega { get; set; }

    [Display(Name = "Garantía (días)")]
    [Range(0, 365, ErrorMessage = "La garantía debe estar entre 0 y 365 días.")]
    public int GarantiaDias { get; set; } = 30;

    [NotMapped]
    public decimal Ganancia => CalculadoraGanancias.GananciaServicio(this);

    /// <summary>Piezas del inventario usadas en esta reparación.</summary>
    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public List<PiezaServicio> Piezas { get; set; } = [];
}
