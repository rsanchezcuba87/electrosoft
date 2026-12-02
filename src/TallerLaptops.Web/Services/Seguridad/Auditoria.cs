namespace TallerLaptops.Web.Services.Seguridad;

/// <summary>
/// Registro de auditoría: quién hizo qué y cuándo.
/// NLog lo guarda en logs/auditoria-AAAA-MM-DD.log junto con el usuario conectado y su IP (ver nlog.config).
/// </summary>
public class Auditoria(ILoggerFactory loggerFactory)
{
    /// <summary>Nombre del logger: nlog.config lo envía a su propio archivo.</summary>
    public const string Categoria = "Auditoria";

    private readonly ILogger log = loggerFactory.CreateLogger(Categoria);

    public void Registrar(string accion, string detalle) =>
        log.LogInformation("{Accion} | {Detalle}", accion, detalle);

    /// <summary>Eventos sospechosos (contraseña incorrecta, cuenta bloqueada...): van también al archivo de errores.</summary>
    public void Alerta(string accion, string detalle) =>
        log.LogWarning("{Accion} | {Detalle}", accion, detalle);
}
