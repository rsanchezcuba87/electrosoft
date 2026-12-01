using System.ComponentModel.DataAnnotations;
using TallerLaptops.Web.Helpers;

namespace TallerLaptops.Web.ViewModels;

public class LoginViewModel
{
    [Display(Name = "Usuario")]
    [Required(ErrorMessage = "Escribe tu usuario.")]
    public string Usuario { get; set; } = "";

    [Display(Name = "Contraseña")]
    [Required(ErrorMessage = "Escribe tu contraseña.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Mantener la sesión iniciada en este equipo")]
    public bool Recordarme { get; set; }

    public string? ReturnUrl { get; set; }
}

/// <summary>Alta de un usuario (también se usa para crear el primer dueño).</summary>
public class NuevoUsuarioViewModel
{
    [Display(Name = "Usuario (para entrar)")]
    [Required(ErrorMessage = "Escribe un nombre de usuario.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 30 caracteres.")]
    [RegularExpression(@"^[a-zA-Z0-9._-]+$", ErrorMessage = "Usa solo letras sin tilde, números y . _ - (sin espacios).")]
    public string Usuario { get; set; } = "";

    [Display(Name = "Nombre completo")]
    [Required(ErrorMessage = "Escribe el nombre de la persona.")]
    [StringLength(100)]
    public string NombreCompleto { get; set; } = "";

    [Display(Name = "Rol")]
    public string Rol { get; set; } = Helpers.Rol.Tecnico;

    [Display(Name = "Contraseña")]
    [Required(ErrorMessage = "Escribe una contraseña.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Repite la contraseña")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarPassword { get; set; } = "";
}

public class EditarUsuarioViewModel
{
    public string Id { get; set; } = "";

    [Display(Name = "Usuario")]
    public string Usuario { get; set; } = "";

    [Display(Name = "Nombre completo")]
    [Required(ErrorMessage = "Escribe el nombre de la persona.")]
    [StringLength(100)]
    public string NombreCompleto { get; set; } = "";

    [Display(Name = "Rol")]
    public string Rol { get; set; } = Helpers.Rol.Tecnico;

    public bool Activo { get; set; }
}

public class CambiarPasswordViewModel
{
    [Display(Name = "Contraseña actual")]
    [Required(ErrorMessage = "Escribe tu contraseña actual.")]
    [DataType(DataType.Password)]
    public string Actual { get; set; } = "";

    [Display(Name = "Contraseña nueva")]
    [Required(ErrorMessage = "Escribe la contraseña nueva.")]
    [DataType(DataType.Password)]
    public string Nueva { get; set; } = "";

    [Display(Name = "Repite la contraseña nueva")]
    [DataType(DataType.Password)]
    [Compare(nameof(Nueva), ErrorMessage = "Las contraseñas no coinciden.")]
    public string Confirmar { get; set; } = "";
}

public record UsuarioFila(string Id, string Usuario, string NombreCompleto, string? Rol, bool Activo, bool Bloqueado, DateTime FechaAlta);
