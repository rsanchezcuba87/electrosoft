using TallerLaptops.Web.Models;

namespace TallerLaptops.Web.Services.ReglasNegocio;

/// <summary>
/// Reglas de negocio para calcular costos y ganancias. Son funciones puras para poder probarlas fácilmente.
/// </summary>
public static class CalculadoraGanancias
{
    /// <summary>Costo real de una laptop = precio de compra + todas sus reparaciones.</summary>
    public static decimal CostoTotalLaptop(Laptop laptop) =>
        laptop.PrecioCompra + laptop.Reparaciones.Sum(r => r.Costo);

    /// <summary>Ganancia de una venta = precio de venta - costo total de la laptop - costos de garantía.</summary>
    public static decimal GananciaVenta(Venta venta) =>
        venta.PrecioVenta
        - CostoTotalLaptop(venta.Laptop)
        - venta.Reclamos.Sum(r => r.CostoAtencion);

    /// <summary>Ganancia de un servicio = precio cobrado - repuestos.</summary>
    public static decimal GananciaServicio(ServicioReparacion servicio) =>
        servicio.PrecioCobrado - servicio.CostoRepuestos;

    /// <summary>Margen de ganancia en porcentaje sobre el ingreso (0 si no hay ingreso).</summary>
    public static decimal MargenPorcentaje(decimal ganancia, decimal ingreso) =>
        ingreso <= 0 ? 0 : Math.Round(ganancia / ingreso * 100, 1);
}
