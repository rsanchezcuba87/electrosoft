using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerLaptops.Web.Helpers;
using TallerLaptops.Web.Models;
using TallerLaptops.Web.Services.Seguridad;
using TallerLaptops.Web.ViewModels;

namespace TallerLaptops.Web.Controllers;

/// <summary>Inicio y cierre de sesión, primer usuario del sistema y cambio de contraseña.</summary>
public class CuentaController(
    SignInManager<Usuario> signIn,
    UserManager<Usuario> usuarios,
    Auditoria auditoria) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Login(string? returnUrl)
    {
        if (!await usuarios.Users.AnyAsync())
        {
            // Sin usuarios: la cuenta inicial solo se crea desde la computadora del taller.
            if (EsPeticionLocal()) return RedirectToAction(nameof(PrimerUsuario));
            ViewBag.SistemaSinConfigurar = true;
        }
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);

        var nombre = modelo.Usuario.Trim();
        var resultado = await signIn.PasswordSignInAsync(nombre, modelo.Password, modelo.Recordarme, lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            auditoria.Registrar("Inicio de sesión", $"Usuario {nombre}");
            return Url.IsLocalUrl(modelo.ReturnUrl) ? LocalRedirect(modelo.ReturnUrl) : RedirectToAction("Index", "Home");
        }

        if (resultado.IsLockedOut)
        {
            auditoria.Alerta("Acceso bloqueado", $"Usuario {nombre}: cuenta bloqueada o desactivada");
            ModelState.AddModelError("", "Esta cuenta está bloqueada. Si te equivocaste de contraseña varias veces, " +
                                         "espera 5 minutos; si sigue igual, habla con el dueño del taller.");
        }
        else
        {
            // Mismo mensaje exista o no el usuario: así no se revela qué usuarios existen.
            auditoria.Alerta("Intento de acceso fallido", $"Usuario «{nombre}»");
            ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
        }
        return View(modelo);
    }

    /// <summary>
    /// Crea la cuenta del dueño. Solo funciona mientras no existe ningún usuario
    /// y solo desde la propia computadora del taller (nunca desde otra PC de la red).
    /// Después, las cuentas nuevas solo las crea un dueño desde Usuarios.
    /// </summary>
    [AllowAnonymous]
    public async Task<IActionResult> PrimerUsuario()
    {
        if (await usuarios.Users.AnyAsync()) return RedirectToAction(nameof(Login));
        if (!EsPeticionLocal()) return RechazarPrimerUsuarioRemoto();
        return View(new NuevoUsuarioViewModel { Rol = Rol.Dueno });
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> PrimerUsuario(NuevoUsuarioViewModel modelo)
    {
        if (await usuarios.Users.AnyAsync()) return RedirectToAction(nameof(Login));
        if (!EsPeticionLocal()) return RechazarPrimerUsuarioRemoto();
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

        await usuarios.AddToRoleAsync(usuario, Rol.Dueno);
        await signIn.SignInAsync(usuario, isPersistent: false);
        auditoria.Registrar("Primer usuario creado", $"Dueño {usuario.UserName} ({usuario.NombreCompleto})");

        TempData["Exito"] = $"¡Bienvenido, {usuario.NombreCompleto}! Tu cuenta de dueño está lista.";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Salir()
    {
        auditoria.Registrar("Cierre de sesión", $"Usuario {User.Identity?.Name}");
        await signIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult AccesoDenegado() => View();

    /// <summary>
    /// Petición hecha en esta misma PC. Lo que llega por el túnel de Cloudflare nunca cuenta como local,
    /// aunque cloudflared se conecte desde localhost (trae la cabecera Cf-Connecting-IP).
    /// </summary>
    private bool EsPeticionLocal() =>
        !Request.Headers.ContainsKey("Cf-Connecting-IP") &&
        RedLocal.EsLocal(HttpContext.Connection.RemoteIpAddress, HttpContext.Connection.LocalIpAddress);

    private IActionResult RechazarPrimerUsuarioRemoto()
    {
        auditoria.Alerta("Intento de crear la cuenta inicial desde otra computadora",
            $"IP {HttpContext.Connection.RemoteIpAddress}");
        return RedirectToAction(nameof(Login));
    }

    public IActionResult CambiarPassword() => View(new CambiarPasswordViewModel());

    [HttpPost]
    public async Task<IActionResult> CambiarPassword(CambiarPasswordViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);

        var usuario = await usuarios.GetUserAsync(User);
        if (usuario is null) return RedirectToAction(nameof(Login));

        var resultado = await usuarios.ChangePasswordAsync(usuario, modelo.Actual, modelo.Nueva);
        if (!resultado.Succeeded)
        {
            foreach (var e in resultado.Errors) ModelState.AddModelError("", e.Description);
            return View(modelo);
        }

        await signIn.RefreshSignInAsync(usuario);
        auditoria.Registrar("Cambio de contraseña", $"Usuario {usuario.UserName} cambió su contraseña");
        TempData["Exito"] = "Tu contraseña se cambió correctamente.";
        return RedirectToAction("Index", "Home");
    }
}
