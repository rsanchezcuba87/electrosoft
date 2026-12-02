using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.ReglasNegocio;

namespace TallerLaptops.Tests;

public class CalculadoraGananciasTests
{
    private static Laptop LaptopConReparaciones(decimal compra, params decimal[] reparaciones) => new()
    {
        Marca = "Dell",
        Modelo = "Latitude 5490",
        PrecioCompra = compra,
        Reparaciones = reparaciones.Select(c => new Reparacion { Descripcion = "x", Costo = c }).ToList()
    };

    [Fact]
    public void CostoTotal_SumaCompraYReparaciones()
    {
        var laptop = LaptopConReparaciones(200m, 35m, 15.50m);

        Assert.Equal(250.50m, CalculadoraGanancias.CostoTotalLaptop(laptop));
    }

    [Fact]
    public void CostoTotal_SinReparaciones_EsIgualAlPrecioDeCompra()
    {
        var laptop = LaptopConReparaciones(180m);

        Assert.Equal(180m, CalculadoraGanancias.CostoTotalLaptop(laptop));
    }

    [Fact]
    public void GananciaVenta_DescuentaCostoTotalYReclamosDeGarantia()
    {
        var venta = new Venta
        {
            Laptop = LaptopConReparaciones(200m, 50m),
            PrecioVenta = 400m,
            Reclamos = [new ReclamoGarantia { Descripcion = "Batería", CostoAtencion = 20m }]
        };

        // 400 - (200 + 50) - 20 = 130
        Assert.Equal(130m, CalculadoraGanancias.GananciaVenta(venta));
    }

    [Fact]
    public void GananciaVenta_PuedeSerNegativa_SiSeVendeBajoCosto()
    {
        var venta = new Venta { Laptop = LaptopConReparaciones(300m, 80m), PrecioVenta = 350m };

        Assert.Equal(-30m, CalculadoraGanancias.GananciaVenta(venta));
    }

    [Fact]
    public void GananciaServicio_EsPrecioCobradoMenosRepuestos()
    {
        var servicio = new ServicioReparacion { PrecioCobrado = 95m, CostoRepuestos = 55m };

        Assert.Equal(40m, CalculadoraGanancias.GananciaServicio(servicio));
    }

    // Los decimales se pasan como texto: un literal double (p. ej. -8.6) no se convierte a decimal de forma exacta.
    [Theory]
    [InlineData("130", "400", "32.5")]
    [InlineData("0", "100", "0")]
    [InlineData("50", "0", "0")]      // sin ingresos no hay margen (evita división por cero)
    [InlineData("-30", "350", "-8.6")]
    public void MargenPorcentaje(string ganancia, string ingreso, string esperado)
    {
        decimal D(string s) => decimal.Parse(s, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(D(esperado), CalculadoraGanancias.MargenPorcentaje(D(ganancia), D(ingreso)));
    }
}
