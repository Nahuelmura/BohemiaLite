using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoBohemia.Data;
using ProyectoBohemia.Models;
using ProyectoBohemia.Services;

namespace ProyectoBohemia.Controllers;

[Authorize(Roles = Roles.SuperAdmin + "," + Roles.AdminLocal)]
public class UsuariosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ITenantService _tenantService;

    public UsuariosController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager,
        ITenantService tenantService)
    {
        _context = context;
        _userManager = userManager;
        _tenantService = tenantService;
    }

    public async Task<IActionResult> Index(int? localId, bool nuevo = false)
    {
        ViewData["TituloHeader"] = _tenantService.EsSuperAdmin
            ? "Gestión de Usuarios y Empleados"
            : "Empleados del Local";

        var query = _context.Empleados
            .Include(e => e.Persona)
            .Include(e => e.Local)
            .Where(e => e.Roll != Ocupacion.SuperAdmin);

        if (_tenantService.EsSuperAdmin)
        {
            var todosLosLocales = await _context.Locales.OrderBy(l => l.Nombre).ToListAsync();
            ViewBag.Locales = new SelectList(todosLosLocales, "LocalID", "Nombre", localId);
            ViewBag.LocalesActivos = new SelectList(todosLosLocales.Where(l => l.Activo), "LocalID", "Nombre", localId);
            ViewBag.LocalSeleccionado = localId;

            if (localId.HasValue)
            {
                query = query.Where(e => e.LocalID == localId.Value);
            }
        }

        ViewBag.AbrirModalNuevo = nuevo;
        ViewBag.Roles = new List<SelectListItem>
        {
            new SelectListItem { Value = Roles.Empleado, Text = "Empleado" },
            new SelectListItem { Value = Roles.AdminLocal, Text = "Administrador del Local" }
        };

        var empleados = await query
            .OrderBy(e => e.Persona.Apellido)
            .ThenBy(e => e.Persona.Nombre)
            .ToListAsync();

        var listado = empleados.Select(e => new UsuarioListadoViewModel
        {
            EmpleadoID = e.EmpleadoID,
            PersonaID = e.PersonaID,
            IdentityUserId = e.IdentityUserId,
            NombreCompleto = $"{e.Persona.Nombre} {e.Persona.Apellido}".Trim(),
            Email = e.Persona.Email ?? "-",
            Telefono = e.Persona.Telefono,
            Dni = e.Persona.Dni,
            Rol = e.Roll == Ocupacion.Administrador ? Roles.AdminLocal : Roles.Empleado,
            LocalID = e.LocalID,
            LocalNombre = e.Local?.Nombre ?? "Sin asignar",
            Activo = e.Activo,
            FechaAlta = e.FechaAlta
        }).ToList();

        return View(listado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<JsonResult> Crear(CrearUsuarioViewModel model)
    {
        if (model.Rol != Roles.AdminLocal && model.Rol != Roles.Empleado)
        {
            return Json(new { success = false, message = "Rol no válido." });
        }

        if (!_tenantService.EsSuperAdmin)
        {
            model.LocalID = _tenantService.LocalID;
        }

        if (model.LocalID == null)
        {
            return Json(new { success = false, message = "Debés seleccionar un local." });
        }

        var localExiste = await _context.Locales.AnyAsync(l => l.LocalID == model.LocalID.Value);
        if (!localExiste)
        {
            return Json(new { success = false, message = "El local seleccionado no existe." });
        }

        if (!ModelState.IsValid)
        {
            var primerError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Verificá los campos obligatorios.";
            return Json(new { success = false, message = primerError });
        }

        var existeEmail = await _userManager.FindByEmailAsync(model.Email);
        if (existeEmail != null)
        {
            return Json(new { success = false, message = "Ya existe una cuenta registrada con ese email." });
        }

        var user = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            var errores = string.Join(" ", createResult.Errors.Select(e => e.Description));
            return Json(new { success = false, message = errores });
        }

        await _userManager.AddToRoleAsync(user, model.Rol);

        // Si ya existe una Persona con ese DNI en el local (por ejemplo, era Cliente), reutilizarla
        Persona? persona = null;
        if (!string.IsNullOrWhiteSpace(model.Dni))
        {
            var dniTrim = model.Dni.Trim();
            persona = await _context.Personas
                .IgnoreQueryFilters()
                .Include(p => p.Empleado)
                .FirstOrDefaultAsync(p => p.Dni == dniTrim && p.LocalID == model.LocalID);

            if (persona?.Empleado != null)
            {
                await _userManager.DeleteAsync(user);
                return Json(new { success = false, message = "Ya existe un empleado registrado con ese DNI en este local." });
            }
        }

        if (persona == null)
        {
            persona = new Persona
            {
                Nombre = model.Nombre.Trim(),
                Apellido = model.Apellido.Trim(),
                Email = model.Email.Trim(),
                Telefono = model.Telefono?.Trim(),
                Dni = model.Dni?.Trim(),
                Domicilio = model.Domicilio?.Trim(),
                Localidad = model.Localidad?.Trim(),
                LocalID = model.LocalID
            };
            _context.Personas.Add(persona);
            await _context.SaveChangesAsync();
        }
        else
        {
            // Actualizar datos faltantes si venía de Cliente
            persona.Email ??= model.Email.Trim();
            persona.Telefono ??= model.Telefono?.Trim();
            persona.Domicilio ??= model.Domicilio?.Trim();
            persona.Localidad ??= model.Localidad?.Trim();
        }

        var empleado = new Empleado
        {
            PersonaID = persona.PersonaID,
            IdentityUserId = user.Id,
            Roll = model.Rol == Roles.AdminLocal ? Ocupacion.Administrador : Ocupacion.Empleado,
            Activo = true,
            FechaAlta = DateTime.Now,
            LocalID = model.LocalID
        };

        _context.Empleados.Add(empleado);
        await _context.SaveChangesAsync();

        return Json(new { success = true, message = $"Usuario '{model.Email}' creado correctamente." });
    }

    [HttpGet]
    public async Task<JsonResult> Obtener(int id)
    {
        var empleado = await _context.Empleados
            .Include(e => e.Persona)
            .FirstOrDefaultAsync(e => e.EmpleadoID == id);

        if (empleado == null || empleado.Roll == Ocupacion.SuperAdmin)
        {
            return Json(new { success = false, message = "No se encontró el usuario." });
        }

        return Json(new
        {
            success = true,
            usuario = new
            {
                empleadoID = empleado.EmpleadoID,
                nombre = empleado.Persona.Nombre ?? "",
                apellido = empleado.Persona.Apellido ?? "",
                email = empleado.Persona.Email ?? "",
                telefono = empleado.Persona.Telefono ?? "",
                dni = empleado.Persona.Dni ?? "",
                domicilio = empleado.Persona.Domicilio ?? "",
                localidad = empleado.Persona.Localidad ?? "",
                rol = empleado.Roll == Ocupacion.Administrador ? Roles.AdminLocal : Roles.Empleado,
                localID = empleado.LocalID
            }
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<JsonResult> Editar(EditarUsuarioViewModel model)
    {
        if (model.Rol != Roles.AdminLocal && model.Rol != Roles.Empleado)
        {
            return Json(new { success = false, message = "Rol no válido." });
        }

        if (!ModelState.IsValid)
        {
            var primerError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Verificá los campos obligatorios.";
            return Json(new { success = false, message = primerError });
        }

        var empleado = await _context.Empleados
            .Include(e => e.Persona)
            .FirstOrDefaultAsync(e => e.EmpleadoID == model.EmpleadoID);

        if (empleado == null || empleado.Roll == Ocupacion.SuperAdmin)
        {
            return Json(new { success = false, message = "No se encontró el usuario." });
        }

        // Si se ingresó una nueva contraseña, validarla
        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            if (model.Password.Length < 6)
            {
                return Json(new { success = false, message = "La contraseña debe tener al menos 6 caracteres." });
            }
            if (model.Password != model.ConfirmPassword)
            {
                return Json(new { success = false, message = "Las contraseñas no coinciden." });
            }
        }

        // Solo SuperAdmin puede cambiar el local del usuario
        if (_tenantService.EsSuperAdmin)
        {
            if (model.LocalID == null)
            {
                return Json(new { success = false, message = "Debés seleccionar un local." });
            }

            var localExiste = await _context.Locales.AnyAsync(l => l.LocalID == model.LocalID.Value);
            if (!localExiste)
            {
                return Json(new { success = false, message = "El local seleccionado no existe." });
            }

            empleado.LocalID = model.LocalID;
            empleado.Persona.LocalID = model.LocalID;
        }

        var nuevoEmail = model.Email.Trim();

        // Actualizar IdentityUser (email, rol y contraseña opcional)
        if (!string.IsNullOrEmpty(empleado.IdentityUserId))
        {
            var user = await _userManager.FindByIdAsync(empleado.IdentityUserId);
            if (user != null)
            {
                if (!string.Equals(user.Email, nuevoEmail, StringComparison.OrdinalIgnoreCase))
                {
                    var otroConEmail = await _userManager.FindByEmailAsync(nuevoEmail);
                    if (otroConEmail != null && otroConEmail.Id != user.Id)
                    {
                        return Json(new { success = false, message = "Ya existe otra cuenta con ese email." });
                    }

                    var emailRes = await _userManager.SetEmailAsync(user, nuevoEmail);
                    var userRes = await _userManager.SetUserNameAsync(user, nuevoEmail);
                    if (!emailRes.Succeeded || !userRes.Succeeded)
                    {
                        return Json(new { success = false, message = "No se pudo actualizar el email de acceso." });
                    }
                }

                var rolesActuales = await _userManager.GetRolesAsync(user);
                if (!rolesActuales.Contains(model.Rol))
                {
                    if (rolesActuales.Any())
                    {
                        await _userManager.RemoveFromRolesAsync(user, rolesActuales);
                    }
                    await _userManager.AddToRoleAsync(user, model.Rol);
                }

                if (!string.IsNullOrWhiteSpace(model.Password))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var passRes = await _userManager.ResetPasswordAsync(user, token, model.Password);
                    if (!passRes.Succeeded)
                    {
                        var errores = string.Join(" ", passRes.Errors.Select(e => e.Description));
                        return Json(new { success = false, message = errores });
                    }
                }
            }
        }

        // Actualizar Persona y Empleado
        empleado.Persona.Nombre = model.Nombre.Trim();
        empleado.Persona.Apellido = model.Apellido.Trim();
        empleado.Persona.Email = nuevoEmail;
        empleado.Persona.Telefono = model.Telefono?.Trim();
        empleado.Persona.Dni = model.Dni?.Trim();
        empleado.Persona.Domicilio = model.Domicilio?.Trim();
        empleado.Persona.Localidad = model.Localidad?.Trim();
        empleado.Roll = model.Rol == Roles.AdminLocal ? Ocupacion.Administrador : Ocupacion.Empleado;

        await _context.SaveChangesAsync();

        return Json(new { success = true, message = $"Usuario '{nuevoEmail}' actualizado correctamente." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<JsonResult> ToggleActivo(int id)
    {
        var empleado = await _context.Empleados
            .Include(e => e.Persona)
            .FirstOrDefaultAsync(e => e.EmpleadoID == id);

        if (empleado == null || empleado.Roll == Ocupacion.SuperAdmin)
        {
            return Json(new { success = false, message = "No se encontró el usuario." });
        }

        if (empleado.IdentityUserId == _tenantService.UserId)
        {
            return Json(new { success = false, message = "No podés desactivar tu propia cuenta." });
        }

        empleado.Activo = !empleado.Activo;

        if (!string.IsNullOrEmpty(empleado.IdentityUserId))
        {
            var user = await _userManager.FindByIdAsync(empleado.IdentityUserId);
            if (user != null)
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(
                    user,
                    empleado.Activo ? null : DateTimeOffset.MaxValue);
            }
        }

        await _context.SaveChangesAsync();
        var msg = empleado.Activo
            ? $"Usuario '{empleado.Persona.Email}' activado."
            : $"Usuario '{empleado.Persona.Email}' desactivado.";

        return Json(new { success = true, message = msg });
    }
}
