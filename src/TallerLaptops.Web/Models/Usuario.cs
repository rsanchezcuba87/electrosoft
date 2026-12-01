using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TallerLaptops.Web.Models;

/// <summary>Persona que usa el sistema (dueño o técnico). La contraseña la guarda Identity cifrada (hash).</summary>
public class Usuario : IdentityUser
{
    [StringLength(100)]
    public string NombreCompleto { get; set; } = "";

    public DateTime FechaAlta { get; set; } = DateTime.Today;
}
