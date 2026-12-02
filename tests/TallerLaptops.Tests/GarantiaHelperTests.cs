using TallerLaptops.Web.Services.ReglasNegocio;


namespace TallerLaptops.Tests;

public class GarantiaHelperTests
{
    private static readonly DateTime Venta = new(2026, 1, 10);

    [Fact]
    public void FechaFin_SumaLosDiasDeGarantia()
    {
        Assert.Equal(new DateTime(2026, 4, 10), GarantiaHelper.FechaFin(Venta, 90));
    }

    [Fact]
    public void Estado_Vigente_CuandoFaltanMasDeLosDiasDeAviso()
    {
        var hoy = Venta.AddDays(30); // faltan 60 días

        Assert.Equal(EstadoGarantia.Vigente, GarantiaHelper.Estado(Venta, 90, hoy));
    }

    [Fact]
    public void Estado_PorVencer_CuandoFaltanJustoLosDiasDeAviso()
    {
        var hoy = Venta.AddDays(90 - GarantiaHelper.DiasAviso);

        Assert.Equal(EstadoGarantia.PorVencer, GarantiaHelper.Estado(Venta, 90, hoy));
    }

    [Fact]
    public void Estado_PorVencer_ElUltimoDiaDeGarantia()
    {
        var hoy = Venta.AddDays(90);

        Assert.Equal(EstadoGarantia.PorVencer, GarantiaHelper.Estado(Venta, 90, hoy));
        Assert.Equal(0, GarantiaHelper.DiasRestantes(Venta, 90, hoy));
    }

    [Fact]
    public void Estado_Vencida_AlDiaSiguienteDelFin()
    {
        var hoy = Venta.AddDays(91);

        Assert.Equal(EstadoGarantia.Vencida, GarantiaHelper.Estado(Venta, 90, hoy));
    }

    [Fact]
    public void Estado_IgnoraLaHoraDelDia()
    {
        var hoyConHora = Venta.AddDays(90).AddHours(23).AddMinutes(59);

        Assert.Equal(EstadoGarantia.PorVencer, GarantiaHelper.Estado(Venta, 90, hoyConHora));
    }

    [Fact]
    public void DiasRestantes_NuncaEsNegativo()
    {
        Assert.Equal(0, GarantiaHelper.DiasRestantes(Venta, 30, Venta.AddDays(100)));
        Assert.Equal(20, GarantiaHelper.DiasRestantes(Venta, 30, Venta.AddDays(10)));
    }
}
