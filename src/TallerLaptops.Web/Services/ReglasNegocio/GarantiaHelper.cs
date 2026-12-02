namespace TallerLaptops.Web.Services.ReglasNegocio;

public enum EstadoGarantia
{
    Vigente,
    PorVencer,
    Vencida
}

public static class GarantiaHelper
{
    /// <summary>Días antes del vencimiento a partir de los cuales una garantía se marca "por vencer".</summary>
    public const int DiasAviso = 15;

    /// <summary>Último día cubierto por la garantía.</summary>
    public static DateTime FechaFin(DateTime inicio, int dias) => inicio.Date.AddDays(dias);

    public static int DiasRestantes(DateTime inicio, int dias, DateTime hoy) =>
        Math.Max(0, (FechaFin(inicio, dias) - hoy.Date).Days);

    public static EstadoGarantia Estado(DateTime inicio, int dias, DateTime hoy)
    {
        var fin = FechaFin(inicio, dias);
        if (hoy.Date > fin) return EstadoGarantia.Vencida;
        if ((fin - hoy.Date).Days <= DiasAviso) return EstadoGarantia.PorVencer;
        return EstadoGarantia.Vigente;
    }
}
