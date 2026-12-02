using System.Globalization;
using TallerLaptops.Web.Models;

namespace TallerLaptops.Web.Services.ReglasNegocio;

public record ResumenMensual(
    int Anio,
    int Mes,
    int CantidadVentas,
    decimal IngresosVentas,
    decimal GananciaVentas,
    int CantidadServicios,
    decimal IngresosServicios,
    decimal GananciaServicios)
{
    public decimal IngresosTotales => IngresosVentas + IngresosServicios;
    public decimal GananciaTotal => GananciaVentas + GananciaServicios;
    public decimal Margen => CalculadoraGanancias.MargenPorcentaje(GananciaTotal, IngresosTotales);

    public string NombreMes =>
        CultureInfo.GetCultureInfo("es-MX").TextInfo.ToTitleCase(
            new DateTime(Anio, Mes, 1).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("es-MX")));
}

/// <summary>
/// Agrega ventas y servicios por mes. Recibe colecciones ya cargadas para que sea independiente de la base de datos.
/// </summary>
public static class Reportes
{
    public static ResumenMensual ResumenDelMes(
        IEnumerable<Venta> ventas, IEnumerable<ServicioReparacion> servicios, int anio, int mes)
    {
        var ventasMes = ventas
            .Where(v => v.Fecha.Year == anio && v.Fecha.Month == mes)
            .ToList();

        // Un servicio cuenta como ingreso cuando se entrega (y se cobra).
        var serviciosMes = servicios
            .Where(s => s.Estado == EstadoServicio.Entregado
                        && s.FechaEntrega is { } f && f.Year == anio && f.Month == mes)
            .ToList();

        return new ResumenMensual(
            anio, mes,
            ventasMes.Count,
            ventasMes.Sum(v => v.PrecioVenta),
            ventasMes.Sum(CalculadoraGanancias.GananciaVenta),
            serviciosMes.Count,
            serviciosMes.Sum(s => s.PrecioCobrado),
            serviciosMes.Sum(CalculadoraGanancias.GananciaServicio));
    }

    /// <summary>Resúmenes de los últimos <paramref name="cantidad"/> meses, del más antiguo al más reciente.</summary>
    public static List<ResumenMensual> UltimosMeses(
        IEnumerable<Venta> ventas, IEnumerable<ServicioReparacion> servicios, DateTime hasta, int cantidad)
    {
        var listaVentas = ventas.ToList();
        var listaServicios = servicios.ToList();
        var inicio = new DateTime(hasta.Year, hasta.Month, 1).AddMonths(-(cantidad - 1));

        return Enumerable.Range(0, cantidad)
            .Select(i => inicio.AddMonths(i))
            .Select(m => ResumenDelMes(listaVentas, listaServicios, m.Year, m.Month))
            .ToList();
    }
}
