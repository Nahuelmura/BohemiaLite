using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoBohemia.Data;
using ProyectoBohemia.Models;
using ProyectoBohemia.Services;

namespace ProyectoBohemia.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ITenantService _tenantService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        ILogger<HomeController> logger,
        ApplicationDbContext context,
        ITenantService tenantService)
    {
        _logger = logger;
        _context = context;
        _tenantService = tenantService;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        ViewData["TituloHeader"] = !string.IsNullOrWhiteSpace(_tenantService.LocalNombre)
            ? $"Bienvenido a {_tenantService.LocalNombre}"
            : "Bienvenido a Bohemia";

        var hoy = DateTime.Today;
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);

        var vm = new DashboardViewModel
        {
            EsSuperAdmin = _tenantService.EsSuperAdmin,
            LocalNombre = _tenantService.LocalNombre
        };

        // Ventas del día y del mes (filtradas automáticamente por LocalID vía Global Query Filter)
        var ventasMes = await _context.Ventas
            .Where(v => v.Fecha_Venta >= inicioMes)
            .Select(v => new { v.Fecha_Venta, v.Total })
            .ToListAsync();

        vm.VentasMesCantidad = ventasMes.Count;
        vm.VentasMesTotal = ventasMes.Sum(v => v.Total);

        var ventasHoy = ventasMes.Where(v => v.Fecha_Venta >= hoy).ToList();
        vm.VentasHoyCantidad = ventasHoy.Count;
        vm.VentasHoyTotal = ventasHoy.Sum(v => v.Total);

        if (_tenantService.EsSuperAdmin)
        {
            vm.TotalLocalesActivos = await _context.Locales.CountAsync(l => l.Activo);
            vm.TotalLocalesInactivos = await _context.Locales.CountAsync(l => !l.Activo);
            vm.TotalEmpleadosActivos = await _context.Empleados
                .CountAsync(e => e.Activo && e.Roll != Ocupacion.SuperAdmin);
        }
        else
        {
            var productosActivos = await _context.Productos
                .Where(p => !p.Eliminado)
                .Select(p => new
                {
                    p.ProductoID,
                    p.Codigo,
                    p.Descripcion,
                    p.Observacion,
                    p.Cantidad
                })
                .ToListAsync();

            vm.TotalProductosActivos = productosActivos.Count;
            vm.TotalUnidadesStock = productosActivos.Sum(p => p.Cantidad);
            vm.TotalClientesActivos = await _context.Clientes.CountAsync(c => !c.Eliminado);

            vm.ProductosBajoStock = productosActivos
                .Where(p => p.Cantidad < 2)
                .OrderBy(p => p.Cantidad)
                .ThenBy(p => p.Codigo)
                .Select(p => new ProductoBajoStockItem
                {
                    ProductoID = p.ProductoID,
                    Codigo = string.IsNullOrWhiteSpace(p.Codigo) ? "-" : p.Codigo,
                    Descripcion = p.Descripcion.ToString().Replace("_", " "),
                    Observacion = p.Observacion,
                    Cantidad = p.Cantidad
                })
                .ToList();
        }

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
