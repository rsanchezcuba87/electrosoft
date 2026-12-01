namespace TallerLaptops.Web.Helpers;

/// <summary>Roles de usuario del sistema.</summary>
public static class Rol
{
    /// <summary>Acceso total: borrar, anular ventas y gestionar usuarios.</summary>
    public const string Dueno = "Dueno";

    /// <summary>Trabajo diario: inventario, ventas, servicios y clientes, sin borrar ni anular.</summary>
    public const string Tecnico = "Tecnico";

    public static readonly string[] Todos = [Dueno, Tecnico];

    public static string Texto(string? rol) => rol switch
    {
        Dueno => "Dueño",
        Tecnico => "Técnico",
        _ => "Sin rol"
    };
}
