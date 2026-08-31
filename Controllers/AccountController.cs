using System.Security.Claims;
using Control_Almuerzos.Data;
using Control_Almuerzos.Helpers;
using Control_Almuerzos.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int MaxIntentosFallidos = 5;
        private static readonly TimeSpan TiempoBloqueo = TimeSpan.FromMinutes(15);

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                HttpContext.Session.Clear();
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var usuarioLogin = model.UsuarioLogin.Trim();
                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.UsuarioLogin == usuarioLogin && u.Activo);

                const string mensajeCredenciales = "Usuario o clave incorrectos.";

                if (usuario == null)
                {
                    model.Mensaje = mensajeCredenciales;
                    return View(model);
                }

                if (usuario.BloqueadoHasta.HasValue && usuario.BloqueadoHasta.Value > DateTime.Now)
                {
                    model.Mensaje = $"Usuario bloqueado temporalmente. Intente nuevamente después de {usuario.BloqueadoHasta.Value:HH:mm}.";
                    return View(model);
                }

                if (!HashHelper.VerificarClave(model.Clave, usuario.ClaveHash))
                {
                    usuario.IntentosFallidos += 1;

                    if (usuario.IntentosFallidos >= MaxIntentosFallidos)
                    {
                        usuario.BloqueadoHasta = DateTime.Now.Add(TiempoBloqueo);
                        usuario.IntentosFallidos = 0;
                    }

                    await _context.SaveChangesAsync();
                    model.Mensaje = mensajeCredenciales;
                    return View(model);
                }

                // Migración silenciosa de claves antiguas en texto plano a BCrypt.
                if (!HashHelper.EsHashBCrypt(usuario.ClaveHash))
                {
                    usuario.ClaveHash = HashHelper.GenerarHash(model.Clave);
                }

                usuario.IntentosFallidos = 0;
                usuario.BloqueadoHasta = null;
                usuario.UltimoAcceso = DateTime.Now;
                await _context.SaveChangesAsync();

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, usuario.Nombre),
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Role, usuario.Rol),
                    new Claim("UsuarioLogin", usuario.UsuarioLogin)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = false,
                        AllowRefresh = true,
                        IssuedUtc = DateTimeOffset.UtcNow
                    });

                HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre);
                HttpContext.Session.SetString("UsuarioLogin", usuario.UsuarioLogin);
                HttpContext.Session.SetString("UsuarioRol", usuario.Rol);
                HttpContext.Session.SetInt32("UsuarioId", usuario.Id);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception)
            {
                // Evita enviar al usuario a la página genérica de Error cuando existe
                // un problema de conexión o aún falta ejecutar la actualización SQL.
                model.Clave = string.Empty;
                model.Mensaje = "No fue posible validar el acceso. Verifique la conexión a SQL Server y ejecute el script de actualización incluido en la carpeta Database.";
                return View(model);
            }
        }

        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
