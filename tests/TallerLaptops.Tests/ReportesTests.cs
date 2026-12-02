using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.ReglasNegocio;

namespace TallerLaptops.Tests;

public class ReportesTests
{
    private static Venta VentaEl(DateTime fecha, decimal compra, decimal precio) => new()
    {
        Fecha = fecha,
        PrecioVenta = precio,
        Laptop = new Laptop { Marca = "HP", Modelo = "ProBook", PrecioCompra = compra }
    };

    private static ServicioReparacion Servicio(EstadoServicio estado, DateTime? entrega, decimal repuestos, decimal cobrado) => new()
    {
        ClienteNombre = "Cliente",
        Equipo = "Laptop",
        Problema = "No enciende",
        Estado = estado,
        FechaEntrega = entrega,
        CostoRepuestos = repuestos,
        PrecioCobrado = cobrado
    };

    [Fact]
    public void ResumenDelMes_SoloIncluyeVentasDelMes()
    {
        var ventas = new[]
        {
            VentaEl(new DateTime(2026, 3, 5), 200, 350),
            VentaEl(new DateTime(2026, 3, 28), 100, 180),
            VentaEl(new DateTime(2026, 4, 1), 500, 900),   // otro mes
            VentaEl(new DateTime(2025, 3, 15), 500, 900)   // mismo mes, otro año
        };

        var r = Reportes.ResumenDelMes(ventas, [], 2026, 3);

        Assert.Equal(2, r.CantidadVentas);
        Assert.Equal(530m, r.IngresosVentas);
        Assert.Equal(230m, r.GananciaVentas);
    }

    [Fact]
    public void ResumenDelMes_SoloCuentaServiciosEntregadosEnElMes()
    {
        var servicios = new[]
        {
            Servicio(EstadoServicio.Entregado, new DateTime(2026, 3, 10), 20, 60),
            Servicio(EstadoServicio.Entregado, new DateTime(2026, 2, 27), 10, 40), // entregado otro mes
            Servicio(EstadoServicio.Listo, null, 15, 50)                            // aún no se cobra
        };

        var r = Reportes.ResumenDelMes([], servicios, 2026, 3);

        Assert.Equal(1, r.CantidadServicios);
        Assert.Equal(60m, r.IngresosServicios);
        Assert.Equal(40m, r.GananciaServicios);
    }

    [Fact]
    public void ResumenDelMes_TotalesCombinanVentasYServicios()
    {
        var ventas = new[] { VentaEl(new DateTime(2026, 3, 5), 200, 300) };
        var servicios = new[] { Servicio(EstadoServicio.Entregado, new DateTime(2026, 3, 10), 0, 100) };

        var r = Reportes.ResumenDelMes(ventas, servicios, 2026, 3);

        Assert.Equal(400m, r.IngresosTotales);
        Assert.Equal(200m, r.GananciaTotal);
        Assert.Equal(50m, r.Margen);
    }

    [Fact]
    public void UltimosMeses_DevuelveMesesConsecutivosCruzandoElAnio()
    {
        var meses = Reportes.UltimosMeses([], [], new DateTime(2026, 2, 15), 4);

        Assert.Equal(
            [(2025, 11), (2025, 12), (2026, 1), (2026, 2)],
            meses.Select(m => (m.Anio, m.Mes)).ToArray());
        Assert.All(meses, m => Assert.Equal(0m, m.GananciaTotal));
    }
}
