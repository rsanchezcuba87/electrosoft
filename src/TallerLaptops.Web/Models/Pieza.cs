using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TallerLaptops.Web.Models;

public enum CategoriaPieza
{
    Ram,
    Disco,
    Pantalla,
    Cargador,
    Otra
}

public enum TipoRam
{
    DDR3,
    DDR3L,
    DDR4,
    DDR5
}

public enum TipoDisco
{
    HddSata,
    SsdSata,
    M2Sata,
    M2Nvme
}

public enum TipoPantalla
{
    TN,
    IPS,
    OLED,
    IpsTactil
}

/// <summary>
/// Pieza o repuesto en stock (RAM, discos, pantallas, cargadores...).
/// Una sola tabla: los campos de especificación que no aplican a la categoría quedan vacíos.
/// </summary>
public class Pieza
{
    public int Id { get; set; }

    [Display(Name = "Tipo de pieza")]
    public CategoriaPieza Categoria { get; set; } = CategoriaPieza.Ram;

    [Display(Name = "Marca")]
    [StringLength(50)]
    public string? Marca { get; set; }

    [Display(Name = "Modelo / descripción")]
    [StringLength(120)]
    public string? Descripcion { get; set; }

    // ---------- RAM y discos ----------
    [Display(Name = "Capacidad (GB)")]
    [Range(1, 100000, ErrorMessage = "La capacidad debe ser mayor que 0.")]
    public int? CapacidadGb { get; set; }

    [Display(Name = "Tipo de RAM")]
    public TipoRam? TipoRam { get; set; }

    [Display(Name = "Velocidad (MHz)")]
    [Range(100, 20000, ErrorMessage = "Velocidad no válida.")]
    public int? VelocidadMhz { get; set; }

    [Display(Name = "Tipo de disco")]
    public TipoDisco? TipoDisco { get; set; }

    // ---------- Pantallas ----------
    [Display(Name = "Tamaño (pulgadas)")]
    [Range(7.0, 21.0, ErrorMessage = "El tamaño debe estar entre 7 y 21 pulgadas.")]
    [Column(TypeName = "decimal(4,1)")]
    public decimal? TamanoPulgadas { get; set; }

    [Display(Name = "Tipo de panel")]
    public TipoPantalla? TipoPantalla { get; set; }

    [Display(Name = "Resolución")]
    [StringLength(30)]
    public string? Resolucion { get; set; }

    [Display(Name = "Conector")]
    [StringLength(40)]
    public string? Conector { get; set; }

    // ---------- Cargadores ----------
    [Display(Name = "Potencia (W)")]
    [Range(5, 500, ErrorMessage = "La potencia debe estar entre 5 y 500 W.")]
    public int? PotenciaW { get; set; }

    [Display(Name = "Compatible con")]
    [StringLength(120)]
    public string? CompatibleCon { get; set; }

    // ---------- Stock y precios ----------
    [Display(Name = "Cantidad en stock")]
    [Range(0, 100000, ErrorMessage = "La cantidad no puede ser negativa.")]
    public int Cantidad { get; set; } = 1;

    [Display(Name = "Avisar si quedan")]
    [Range(0, 1000, ErrorMessage = "Valor no válido.")]
    public int StockMinimo { get; set; } = 1;

    [Display(Name = "Precio de compra (unidad)")]
    [Range(0.0, 100000.0, ErrorMessage = "El precio no puede ser negativo.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioCompra { get; set; }

    [Display(Name = "Precio de venta (unidad)")]
    [Range(0.0, 100000.0, ErrorMessage = "El precio no puede ser negativo.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioVenta { get; set; }

    [Display(Name = "Proveedor")]
    [StringLength(100)]
    public string? Proveedor { get; set; }

    [Display(Name = "Fecha de compra")]
    [DataType(DataType.Date)]
    public DateTime FechaCompra { get; set; } = DateTime.Today;

    [StringLength(500)]
    public string? Notas { get; set; }

    [NotMapped]
    public decimal GananciaUnidad => PrecioVenta - PrecioCompra;

    [NotMapped]
    public decimal ValorStock => PrecioCompra * Cantidad;

    [NotMapped]
    public bool StockBajo => Cantidad <= StockMinimo;

    /// <summary>Nombre legible: "Kingston 8 GB DDR4 3200 MHz", "Samsung 512 GB M.2 NVMe", "15.6\" IPS FHD"...</summary>
    [NotMapped]
    public string Nombre => string.Join(" ", new[]
    {
        Marca,
        Categoria switch
        {
            CategoriaPieza.Ram => Unir(CapacidadGb is { } c ? $"{c} GB" : null, TipoRam?.ToString(),
                                       VelocidadMhz is { } v ? $"{v} MHz" : null),
            CategoriaPieza.Disco => Unir(Capacidad(CapacidadGb), TipoDisco is { } t ? Helpers.Ui.Texto(t) : null),
            CategoriaPieza.Pantalla => Unir(TamanoPulgadas is { } p ? $"{p:0.#}\"" : null,
                                            TipoPantalla is { } tp ? Helpers.Ui.Texto(tp) : null, Resolucion),
            CategoriaPieza.Cargador => Unir(PotenciaW is { } w ? $"{w} W" : null, Conector),
            _ => null
        },
        Descripcion
    }.Where(s => !string.IsNullOrWhiteSpace(s)));

    private static string? Unir(params string?[] partes)
    {
        var texto = string.Join(" ", partes.Where(p => !string.IsNullOrWhiteSpace(p)));
        return texto.Length == 0 ? null : texto;
    }

    private static string? Capacidad(int? gb) => gb switch
    {
        null => null,
        >= 1000 when gb % 1000 == 0 => $"{gb / 1000} TB",
        _ => $"{gb} GB"
    };
}
