using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Helpers;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.Seguridad;
using TallerLaptops.Web.ViewModels;

namespace TallerLaptops.Web.Controllers;

/// <summary>Gestión de las personas que usan el sistema. Solo para el dueño.</summary>
[Authorize(Roles = Rol.Dueno)]
public class UsuariosController(UserManager<Usuario> usuarios, Auditoria auditoria) : Controller
{
    public async Task<IActionResult> Index()
    {
        var lista = await usuarios.Users.AsNoTracking().OrderBy(u => u.NombreCompleto).ToListAsync();
        var filas = new List<UsuarioFila>();
        foreach (var u in lista)
        {
            var rol = (await usuarios.GetRolesAsync(u)).FirstOrDefault();
            filas.Add(new UsuarioFila(u.Id, u.UserName!, u.NombreCompleto, rol,
                Activo: !EstaDesactivado(u), Bloqueado: EstaBloqueadoTemporalmente(u), u.FechaAlta));
        }
        return View(filas);
    }

    public IActionResult Create() => View(new NuevoUsuarioViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(NuevoUsuarioViewModel modelo)
    {
        ValidarRol(modelo.Rol);
        if (!ModelState.IsValid) return View(modelo);

        var usuario = new Usuario
        {
            UserName = modelo.Usuario.Trim(),
            NombreCompleto = modelo.NombreCompleto.Trim(),
            FechaAlta = DateTime.Today
        };
        var resultado = await usuarios.CreateAsync(usuario, modelo.Password);
        if (!resultado.Succeeded)
        {
            foreach (var e in resultado.Errors) ModelState.AddModelError("", e.Description);
            return View(modelo);
        }
        await usuarios.AddToRoleAsync(usuario, modelo.Rol);

        auditoria.Registrar("Usuario creado", $"{usuario.UserName} ({usuario.NombreCompleto}) como {Rol.Texto(modelo.Rol)}");
        TempData["Exito"] = $"Usuario {usuario.UserName} creado. Ya puede entrar con su contraseña.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string id)
    {
        var usuario = await usuarios.FindByIdAsync(id);
        if (usuario is null) return NotFound();

        return View(new EditarUsuarioViewModel
        {
            Id = usuario.Id,
            Usuario = usuario.UserName!,
            NombreCompleto = usuario.NombreCompleto,
            Rol = (await usuarios.GetRolesAsync(usuario)).FirstOrDefault() ?? Rol.Tecnico,
            Activo = !EstaDesactivado(usuario)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(string id, EditarUsuarioViewModel modelo)
    {
        var usuario = await usuarios.FindByIdAsync(id);
        if (usuario is null) return NotFound();

        ValidarRol(modelo.Rol);
        var rolActual = (await usuarios.GetRolesAsync(usuario)).FirstOrDefault();
        if (rolActual == Rol.Dueno && modelo.Rol != Rol.Dueno && await EsUltimoDuenoActivoAsync(usuario))
            ModelState.AddModelError(nameof(modelo.Rol), "Tiene que quedar al menos un dueño activo.");

        modelo.Id = id;
        modelo.Usuario = usuario.UserName!;
        modelo.Activo = !EstaDesactivado(usuario);
        if (!ModelState.IsValid) return View(modelo);

        usuario.NombreCompleto = modelo.NombreCompleto.Trim();
        await usuarios.UpdateAsync(usuario);

        if (rolActual != modelo.Rol)
        {
            if (rolActual is not null) await usuarios.RemoveFromRoleAsync(usuario, rolActual);
            await usuarios.AddToRoleAsync(usuario, modelo.Rol);
            await usuarios.UpdateSecurityStampAsync(usuario); // el cambio de rol se aplica en su próxima petición
            auditoria.Registrar("Rol cambiado", $"{usuario.UserName}: {Rol.Texto(rolActual)} → {Rol.Texto(modelo.Rol)}");
        }

        TempData["Exito"] = $"Datos de {usuario.UserName} guardados.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>El dueño pone una contraseña nueva a otro usuario (por ejemplo, si la olvidó).</summary>
    [HttpPost]
    public async Task<IActionResult> RestablecerPassword(string id, string nuevaPassword)
    {
        var usuario = await usuarios.FindByIdAsync(id);
        if (usuario is null) return NotFound();

        if (string.IsNullOrWhiteSpace(nuevaPassword))
        {
            TempData["Error"] = "Escribe la contraseña nueva.";
            return RedirectToAction(nameof(Edit), new { id });
        }

        var token = await usuarios.GeneratePasswordResetTokenAsync(usuario);
        var resultado = await usuarios.ResetPasswordAsync(usuario, token, nuevaPassword);
        if (!resultado.Succeeded)
        {
            TempData["Error"] = string.Join(" ", resultado.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Edit), new { id });
        }

        await usuarios.SetLockoutEndDateAsync(usuario, EstaDesactivado(usuario) ? DateTimeOffset.MaxValue : null);
        await usuarios.ResetAccessFailedCountAsync(usuario);
        auditoria.Registrar("Contraseña restablecida", $"Para el usuario {usuario.UserName}");
        TempData["Exito"] = $"Contraseña de {usuario.UserName} cambiada. Díctasela en persona.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Desactivar: el usuario ya no puede entrar, pero se conserva (y su rastro en la auditoría).</summary>
    [HttpPost]
    public async Task<IActionResult> Desactivar(string id)
    {
        var usuario = await usuarios.FindByIdAsync(id);
        if (usuario is null) return NotFound();

        if (usuario.Id == usuarios.GetUserId(User))
        {
            TempData["Error"] = "No puedes desactivar tu propia cuenta.";
            return RedirectToAction(nameof(Index));
        }
        if (await usuarios.IsInRoleAsync(usuario, Rol.Dueno) && await EsUltimoDuenoActivoAsync(usuario))
        {
            TempData["Error"] = "Tiene que quedar al menos un dueño activo.";
            return RedirectToAction(nameof(Index));
        }

        await usuarios.SetLockoutEnabledAsync(usuario, true);
        await usuarios.SetLockoutEndDateAsync(usuario, DateTimeOffset.MaxValue);
        await usuarios.UpdateSecurityStampAsync(usuario); // cierra sus sesiones abiertas
        auditoria.Registrar("Usuario desactivado", usuario.UserName!);
        TempData["Exito"] = $"{usuario.UserName} ya no puede entrar al sistema.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Activar(string id)
    {
        var usuario = await usuarios.FindByIdAsync(id);
        if (usuario is null) return NotFound();

        await usuarios.SetLockoutEndDateAsync(usuario, null);
        await usuarios.ResetAccessFailedCountAsync(usuario);
        auditoria.Registrar("Usuario activado", usuario.UserName!);
        TempData["Exito"] = $"{usuario.UserName} puede volver a entrar.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        var usuario = await usuarios.FindByIdAsync(id);
        if (usuario is null) return NotFound();

        if (usuario.Id == usuarios.GetUserId(User))
        {
            TempData["Error"] = "No puedes eliminar tu propia cuenta.";
            return RedirectToAction(nameof(Index));
        }
        if (await usuarios.IsInRoleAsync(usuario, Rol.Dueno) && await EsUltimoDuenoActivoAsync(usuario))
        {
            TempData["Error"] = "Tiene que quedar al menos un dueño activo.";
            return RedirectToAction(nameof(Index));
        }

        await usuarios.DeleteAsync(usuario);
        auditoria.Registrar("Usuario eliminado", $"{usuario.UserName} ({usuario.NombreCompleto})");
        TempData["Exito"] = $"Usuario {usuario.UserName} eliminado.";
        return RedirectToAction(nameof(Index));
    }

    private static bool EstaDesactivado(Usuario u) => u.LockoutEnd == DateTimeOffset.MaxValue;

    private static bool EstaBloqueadoTemporalmente(Usuario u) =>
        u.LockoutEnd is { } fin && fin != DateTimeOffset.MaxValue && fin > DateTimeOffset.UtcNow;

    private async Task<bool> EsUltimoDuenoActivoAsync(Usuario usuario)
    {
        var duenos = await usuarios.GetUsersInRoleAsync(Rol.Dueno);
        return !duenos.Any(d => d.Id != usuario.Id && !EstaDesactivado(d));
    }

    private void ValidarRol(string rol)
    {
        if (!Rol.Todos.Contains(rol)) ModelState.AddModelError(nameof(rol), "Elige un rol válido.");
    }
}
