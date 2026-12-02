using System.Net;

namespace TallerLaptops.Web.Services.Seguridad;

/// <summary>Distingue las peticiones hechas desde la propia computadora del taller (donde corre la web).</summary>
public static class RedLocal
{
    /// <summary>
    /// true si la petición viene de este mismo equipo: dirección de bucle (localhost, 127.0.0.1, ::1)
    /// o la misma IP en la que escucha el servidor. Sin IP remota (pruebas internas) se considera local.
    /// </summary>
    public static bool EsLocal(IPAddress? remota, IPAddress? local)
    {
        if (remota is null) return true;
        if (IPAddress.IsLoopback(remota)) return true;
        if (remota.IsIPv4MappedToIPv6) remota = remota.MapToIPv4();
        if (local is { IsIPv4MappedToIPv6: true }) local = local.MapToIPv4();
        return local is not null && remota.Equals(local);
    }
}
