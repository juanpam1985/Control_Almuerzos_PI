using Control_Almuerzos.Data;
using Control_Almuerzos.Helpers;
using Control_Almuerzos.Models;
using Control_Almuerzos.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Controllers
{
    [Authorize]
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index(string? buscar, string? estado)
        {
            var query = _context.Usuarios.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();
                query = query.Where(u =>
                    u.Nombre.Contains(buscar) ||
                    u.UsuarioLogin.Contains(buscar) ||
                    u.Rol.Contains(buscar));
            }

            if (!string.IsNullOrWhiteSpace(estado))
            {
                if (estado == "activos")
                {
                    query = query.Where(u => u.Activo);
                }
                else if (estado == "inactivos")
                {
                    query = query.Where(u => !u.Activo);
                }
            }

            var lista = await query
                .OrderBy(u => u.Nombre)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;

            return View(lista ?? new List<Usuario>());
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            return View(new Usuario());
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario, string clave, string confirmarClave)
        {
            // ClaveHash se genera en el servidor. Nunca se recibe ni se guarda una clave en texto plano.
            ModelState.Remove(nameof(Usuario.ClaveHash));

            if (string.IsNullOrWhiteSpace(clave))
            {
                ModelState.AddModelError("clave", "La clave es obligatoria.");
            }
            else if (!HashHelper.CumplePolitica(clave, out var mensajePolitica))
            {
                ModelState.AddModelError("clave", mensajePolitica);
            }

            if (string.IsNullOrWhiteSpace(confirmarClave))
            {
                ModelState.AddModelError("confirmarClave", "Debe confirmar la clave.");
            }
            else if (!string.Equals(clave, confirmarClave, StringComparison.Ordinal))
            {
                ModelState.AddModelError("confirmarClave", "Las claves no coinciden.");
            }

            usuario.Nombre = (usuario.Nombre ?? string.Empty).Trim();
            usuario.UsuarioLogin = (usuario.UsuarioLogin ?? string.Empty).Trim();

            if (!string.IsNullOrWhiteSpace(usuario.UsuarioLogin) &&
                await _context.Usuarios.AnyAsync(u => u.UsuarioLogin == usuario.UsuarioLogin))
            {
                ModelState.AddModelError(nameof(Usuario.UsuarioLogin), "Ya existe un usuario con ese login.");
            }

            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            try
            {
                usuario.ClaveHash = HashHelper.GenerarHash(clave);
                usuario.IntentosFallidos = 0;
                usuario.BloqueadoHasta = null;
                usuario.UltimoAcceso = null;
                usuario.DebeCambiarClave = false;
                usuario.FechaCreacion = DateTime.Now;

                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                TempData["OK"] = "Usuario creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "No se pudo guardar el usuario en la base de datos. Verifique que se haya ejecutado el script ALTER_v4_Feriados_Reporte_Login.sql y vuelva a intentar.");
                return View(usuario);
            }
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (id != usuario.Id)
                return NotFound();

            usuario.UsuarioLogin = usuario.UsuarioLogin.Trim();

            if (await _context.Usuarios.AnyAsync(u => u.UsuarioLogin == usuario.UsuarioLogin && u.Id != usuario.Id))
            {
                ModelState.AddModelError("UsuarioLogin", "Ya existe otro usuario con ese login.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var usuarioDb = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

                    if (usuarioDb == null)
                        return NotFound();

                    usuarioDb.Nombre = usuario.Nombre;
                    usuarioDb.UsuarioLogin = usuario.UsuarioLogin;
                    usuarioDb.Rol = usuario.Rol;
                    usuarioDb.Activo = usuario.Activo;

                    _context.Update(usuarioDb);
                    await _context.SaveChangesAsync();

                    TempData["OK"] = "Usuario actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuario.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario != null)
            {
                usuario.Activo = false;
                _context.Update(usuario);
                await _context.SaveChangesAsync();

                TempData["OK"] = "Usuario desactivado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Usuarios/CambiarClave/5 - Restablecimiento administrativo de contraseña
        public async Task<IActionResult> CambiarClave(int? id)
        {
            if (id == null)
                return NotFound();

            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound();

            var vm = new CambiarClaveViewModel
            {
                Id = usuario.Id
            };

            ViewBag.UsuarioNombre = usuario.Nombre;
            ViewBag.UsuarioLogin = usuario.UsuarioLogin;

            return View(vm);
        }

        // POST: Usuarios/CambiarClave - Genera un nuevo hash BCrypt y desbloquea al usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarClave(CambiarClaveViewModel model)
        {
            var usuario = await _context.Usuarios.FindAsync(model.Id);

            if (usuario == null)
                return NotFound();

            ViewBag.UsuarioNombre = usuario.Nombre;
            ViewBag.UsuarioLogin = usuario.UsuarioLogin;

            if (ModelState.IsValid)
            {
                if (!HashHelper.CumplePolitica(model.NuevaClave, out var mensajePolitica))
                {
                    ModelState.AddModelError("NuevaClave", mensajePolitica);
                    return View(model);
                }

                usuario.ClaveHash = HashHelper.GenerarHash(model.NuevaClave);
                usuario.IntentosFallidos = 0;
                usuario.BloqueadoHasta = null;
                usuario.DebeCambiarClave = false;

                _context.Update(usuario);
                await _context.SaveChangesAsync();

                TempData["OK"] = "Contraseña restablecida correctamente. El usuario ya puede iniciar sesión con la nueva clave.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}