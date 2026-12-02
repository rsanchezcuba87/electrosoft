using System.Globalization;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.ReglasNegocio;

namespace TallerLaptops.Web.Helpers;

/// <summary>Textos y clases CSS para mostrar estados y valores en las vistas.</summary>
public static class Ui
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-MX");

    public static string Moneda(decimal valor) => valor.ToString("C", Cultura);
    public static string Fecha(DateTime fecha) => fecha.ToString("dd/MM/yyyy", Cultura);
    public static string Fecha(DateTime? fecha) => fecha is { } f ? Fecha(f) : "—";

    public static string ClaseGanancia(decimal valor) => valor >= 0 ? "text-success" : "text-danger";

    public static string Texto(EstadoLaptop e) => e switch
    {
        EstadoLaptop.EnReparacion => "En reparación",
        EstadoLaptop.Disponible => "Disponible",
        EstadoLaptop.Vendida => "Vendida",
        _ => e.ToString()
    };

    public static string Badge(EstadoLaptop e) => e switch
    {
        EstadoLaptop.EnReparacion => "text-bg-warning",
        EstadoLaptop.Disponible => "text-bg-success",
        _ => "text-bg-secondary"
    };

    public static string Texto(EstadoServicio e) => e switch
    {
        EstadoServicio.Recibido => "Recibido",
        EstadoServicio.EnProceso => "En proceso",
        EstadoServicio.Listo => "Listo para entregar",
        EstadoServicio.Entregado => "Entregado",
        _ => e.ToString()
    };

    public static string Badge(EstadoServicio e) => e switch
    {
        EstadoServicio.Recibido => "text-bg-info",
        EstadoServicio.EnProceso => "text-bg-warning",
        EstadoServicio.Listo => "text-bg-primary",
        _ => "text-bg-secondary"
    };

    public static string Texto(EstadoGarantia e) => e switch
    {
        EstadoGarantia.Vigente => "Vigente",
        EstadoGarantia.PorVencer => "Por vencer",
        EstadoGarantia.Vencida => "Vencida",
        _ => e.ToString()
    };

    public static string Badge(EstadoGarantia e) => e switch
    {
        EstadoGarantia.Vigente => "text-bg-success",
        EstadoGarantia.PorVencer => "text-bg-warning",
        _ => "text-bg-danger"
    };

    // ---------- Piezas ----------

    public static string Texto(CategoriaPieza c) => c switch
    {
        CategoriaPieza.Ram => "Memoria RAM",
        CategoriaPieza.Disco => "Disco",
        CategoriaPieza.Pantalla => "Pantalla",
        CategoriaPieza.Cargador => "Cargador",
        _ => "Otra"
    };

    public static string TextoPlural(CategoriaPieza c) => c switch
    {
        CategoriaPieza.Ram => "Memorias RAM",
        CategoriaPieza.Disco => "Discos",
        CategoriaPieza.Pantalla => "Pantallas",
        CategoriaPieza.Cargador => "Cargadores",
        _ => "Otras piezas"
    };

    public static string Texto(TipoDisco t) => t switch
    {
        TipoDisco.HddSata => "HDD SATA 2.5\"",
        TipoDisco.SsdSata => "SSD SATA 2.5\"",
        TipoDisco.M2Sata => "M.2 SATA",
        TipoDisco.M2Nvme => "M.2 NVMe",
        _ => t.ToString()
    };

    public static string Texto(TipoPantalla t) => t switch
    {
        TipoPantalla.TN => "TN",
        TipoPantalla.IPS => "IPS",
        TipoPantalla.OLED => "OLED",
        TipoPantalla.IpsTactil => "IPS táctil",
        _ => t.ToString()
    };
}
