using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoBohemia.Data;
using ProyectoBohemia.Models;

namespace ProyectoBohemia.Controllers;

[Authorize(Roles = Roles.SuperAdmin)]
public class LocalesController : Controller
{
    private readonly ApplicationDbContext _context;

    public LocalesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["TituloHeader"] = "Gestión de Locales";
        var locales = await _context.Locales
            .Include(l => l.Empleados)
            .OrderByDescending(l => l.FechaAlta)
            .ToListAsync();

        return View(locales);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<JsonResult> Guardar(Local model)
    {
        if (string.IsNullOrWhiteSpace(model.Nombre))
        {
            return Json(new { success = false, message = "El nombre del local es obligatorio." });
        }

        if (model.LocalID == 0)
        {
            var nuevo = new Local
            {
                Nombre = model.Nombre.Trim(),
                Direccion = model.Direccion?.Trim(),
                Telefono = model.Telefono?.Trim(),
                Cuit = model.Cuit?.Trim(),
                Activo = true,
                FechaAlta = DateTime.Now
            };
            _context.Locales.Add(nuevo);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = $"Local '{nuevo.Nombre}' creado correctamente." });
        }

        var local = await _context.Locales.FindAsync(model.LocalID);
        if (local == null)
        {
            return Json(new { success = false, message = "No se encontró el local." });
        }

        local.Nombre = model.Nombre.Trim();
        local.Direccion = model.Direccion?.Trim();
        local.Telefono = model.Telefono?.Trim();
        local.Cuit = model.Cuit?.Trim();
        local.Activo = model.Activo;

        await _context.SaveChangesAsync();
        return Json(new { success = true, message = $"Local '{local.Nombre}' actualizado correctamente." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<JsonResult> ToggleActivo(int id)
    {
        var local = await _context.Locales.FindAsync(id);
        if (local == null)
        {
            return Json(new { success = false, message = "No se encontró el local." });
        }

        local.Activo = !local.Activo;
        await _context.SaveChangesAsync();

        var msg = local.Activo
            ? $"Local '{local.Nombre}' activado."
            : $"Local '{local.Nombre}' desactivado.";

        return Json(new { success = true, message = msg });
    }
}
