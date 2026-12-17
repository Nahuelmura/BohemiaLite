using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoBohemia.Data;
using ProyectoBohemia.Models;

namespace ProyectoBohemia.Controllers;

[Authorize(Roles = Roles.AdminLocal)]
public class Clientescontroller : Controller
{
    private ApplicationDbContext _context;

    public Clientescontroller(ApplicationDbContext context)
    {
        _context = context;
    }

    // Vista principal de clientes
    public IActionResult Index()
    {
        ViewData["TituloHeader"] = "CLIENTES";
        return View();
    }

    // Vista de cuenta corriente de un cliente
    public IActionResult CuentaCorriente(int clienteId)
    {
        var cliente = _context.Clientes
            .Include(c => c.Persona)
            .FirstOrDefault(c => c.ClienteID == clienteId && !c.Eliminado);
        if (cliente == null)
        {
            return RedirectToAction("Index");
        }

        ViewData["TituloHeader"] = $"CUENTA CORRIENTE - {cliente.Persona.Nombre} {cliente.Persona.Apellido}";
        ViewBag.ClienteID = clienteId;
        ViewBag.ClienteNombre = $"{cliente.Persona.Nombre} {cliente.Persona.Apellido}";
        return View();
    }

    // ========== ENDPOINTS JSON ==========

    // Listar clientes con saldo calculado
    [HttpGet]
    public JsonResult ListadoClientes(string? nombre)
    {
        try
        {
            var query = _context.Clientes
                .Where(c => !c.Eliminado)
                .Include(c => c.Persona)
                .Include(c => c.CuentaCorriente)
                    .ThenInclude(cc => cc.Pagos)
                .Include(c => c.Ventas)
                .AsQueryable();

            if (!string.IsNullOrEmpty(nombre))
            {
                var nombreLower = nombre.ToLower();
                query = query.Where(c =>
                    (c.Persona.Nombre != null && c.Persona.Nombre.ToLower().Contains(nombreLower)) ||
                    (c.Persona.Apellido != null && c.Persona.Apellido.ToLower().Contains(nombreLower)));
            }

            var clientesList = query.ToList();

            var listado = clientesList.Select(c =>
            {
                var totalDeuda = c.Ventas != null ? c.Ventas.Sum(v => v.Total) : 0;
                var totalPagos = c.CuentaCorriente?.Pagos != null ? c.CuentaCorriente.Pagos.Sum(p => p.Monto) : 0;

                return new
                {
                    c.ClienteID,
                    c.Persona.Nombre,
                    c.Persona.Apellido,
                    c.Persona.Localidad,
                    c.Persona.Domicilio,
                    c.Persona.Telefono,
                    c.Persona.Email,
                    Dni_cuil = c.Persona.Dni,
                    TotalDeuda = totalDeuda,
                    TotalPagos = totalPagos,
                    Saldo = totalDeuda - totalPagos
                };
            }).ToList();

            return Json(new { success = true, clientes = listado });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error al listar clientes: " + ex.Message });
        }
    }

    // Obtener datos de un cliente para editar
    [HttpGet]
    public JsonResult ObtenerCliente(int id)
    {
        try
        {
            var cliente = _context.Clientes
                .Include(c => c.Persona)
                .FirstOrDefault(c => c.ClienteID == id && !c.Eliminado);
            if (cliente == null)
            {
                return Json(new { success = false, message = "Cliente no encontrado" });
            }

            return Json(new
            {
                success = true,
                cliente = new
                {
                    cliente.ClienteID,
                    cliente.Persona.Nombre,
                    cliente.Persona.Apellido,
                    cliente.Persona.Localidad,
                    cliente.Persona.Domicilio,
                    cliente.Persona.Telefono,
                    cliente.Persona.Email,
                    Dni_cuil = cliente.Persona.Dni
                }
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }

    // Crear o editar cliente
    [HttpPost]
    public JsonResult GuardarCliente(int clienteId, string? nombre, string? apellido,
        string? localidad, string? domicilio, string? telefono, string? email, string? dni_cuil)
    {
        try
        {
            if (clienteId == 0)
            {
                // Si ya existe una Persona con ese DNI en el local (ej. un empleado), reutilizarla
                Persona? persona = null;
                if (!string.IsNullOrWhiteSpace(dni_cuil))
                {
                    var dniTrim = dni_cuil.Trim();
                    persona = _context.Personas
                        .Include(p => p.Cliente)
                        .FirstOrDefault(p => p.Dni == dniTrim);

                    if (persona?.Cliente != null)
                    {
                        if (!persona.Cliente.Eliminado)
                        {
                            return Json(new { success = false, message = "Ya existe un cliente con ese DNI/CUIL." });
                        }
                        persona.Cliente.Eliminado = false;
                        _context.SaveChanges();
                        return Json(new { success = true, message = "Cliente reactivado exitosamente", clienteId = persona.Cliente.ClienteID });
                    }
                }

                if (persona == null)
                {
                    persona = new Persona
                    {
                        Nombre = nombre,
                        Apellido = apellido,
                        Localidad = localidad,
                        Domicilio = domicilio,
                        Telefono = telefono,
                        Email = email,
                        Dni = dni_cuil
                    };
                    _context.Personas.Add(persona);
                    _context.SaveChanges();
                }

                var cliente = new Cliente
                {
                    PersonaID = persona.PersonaID,
                    Eliminado = false
                };

                _context.Clientes.Add(cliente);
                _context.SaveChanges();

                return Json(new { success = true, message = "Cliente creado exitosamente", clienteId = cliente.ClienteID });
            }
            else
            {
                // Editar cliente existente
                var cliente = _context.Clientes
                    .Include(c => c.Persona)
                    .FirstOrDefault(c => c.ClienteID == clienteId && !c.Eliminado);
                if (cliente == null)
                {
                    return Json(new { success = false, message = "Cliente no encontrado" });
                }

                cliente.Persona.Nombre = nombre;
                cliente.Persona.Apellido = apellido;
                cliente.Persona.Localidad = localidad;
                cliente.Persona.Domicilio = domicilio;
                cliente.Persona.Telefono = telefono;
                cliente.Persona.Email = email;
                cliente.Persona.Dni = dni_cuil;

                _context.SaveChanges();

                return Json(new { success = true, message = "Cliente actualizado exitosamente" });
            }
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error al guardar cliente: " + ex.Message });
        }
    }

    // Eliminar cliente (lógico)
    [HttpPost]
    public JsonResult EliminarCliente(int clienteId)
    {
        try
        {
            var cliente = _context.Clientes.FirstOrDefault(c => c.ClienteID == clienteId);
            if (cliente == null)
            {
                return Json(new { success = false, message = "Cliente no encontrado" });
            }

            bool tieneCuentaCorriente = _context.CuentasCorrientes.Any(cc => cc.ClienteID == clienteId);
            if (tieneCuentaCorriente)
            {
                return Json(new
                {
                    success = false,
                    message = "No se puede eliminar el cliente porque existe una cuenta corriente a su nombre."
                });
            }

            cliente.Eliminado = true;
            _context.SaveChanges();

            return Json(new { success = true, message = "Cliente eliminado exitosamente" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error al eliminar: " + ex.Message });
        }
    }

    // Listado de compras del cliente (ventas con detalle de productos)
    [HttpGet]
    public JsonResult ListadoCompras(int clienteId)
    {
        try
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-AR");

            var ventas = _context.Ventas
                .Where(v => v.ClienteID == clienteId)
                .Include(v => v.DetalleVentas)
                    .ThenInclude(d => d.Productos)
                .OrderByDescending(v => v.Fecha_Venta)
                .ToList();

            var compras = new List<object>();

            foreach (var venta in ventas)
            {
                if (venta.DetalleVentas != null)
                {
                    foreach (var detalle in venta.DetalleVentas)
                    {
                        decimal totalLinea = detalle.PrecioUnitario;
                        decimal precioUnit = detalle.Cantidad > 0 ? (totalLinea / detalle.Cantidad) : totalLinea;

                        compras.Add(new
                        {
                            ventaId = venta.VentaID,
                            fecha = venta.Fecha_Venta.ToString("dd/MM/yyyy HH:mm"),
                            codigo = detalle.Productos?.Codigo,
                            descripcion = detalle.Productos?.Descripcion.ToString(),
                            observacion = detalle.Productos?.Observacion,
                            cantidad = detalle.Cantidad,
                            precioUnitario = precioUnit,
                            total = totalLinea,
                            formaPago = venta.Forma_pago.ToString()
                        });
                    }
                }
            }

            return Json(new { success = true, compras });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error al listar compras: " + ex.Message });
        }
    }

    // Listado de pagos de la cuenta corriente
    [HttpGet]
    public JsonResult ListadoPagos(int clienteId)
    {
        try
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-AR");

            var cuentaCorriente = _context.CuentasCorrientes
                .Include(cc => cc.Pagos)
                .FirstOrDefault(cc => cc.ClienteID == clienteId);

            if (cuentaCorriente == null || cuentaCorriente.Pagos == null)
            {
                return Json(new { success = true, pagos = new List<object>() });
            }

            var pagos = cuentaCorriente.Pagos
                .OrderByDescending(p => p.Fecha)
                .Select(p => new
                {
                    p.PagoID,
                    fecha = p.Fecha.ToString("dd/MM/yyyy HH:mm"),
                    p.Monto,
                    p.Descripcion
                })
                .ToList();

            return Json(new { success = true, pagos });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error al listar pagos: " + ex.Message });
        }
    }

    // Registrar un pago
    [HttpPost]
    public JsonResult AgregarPago(int clienteId, decimal monto, string? descripcion)
    {
        try
        {
            if (monto <= 0)
            {
                return Json(new { success = false, message = "El monto debe ser mayor a 0" });
            }

            // Buscar o crear la cuenta corriente
            var cuentaCorriente = _context.CuentasCorrientes
                .FirstOrDefault(cc => cc.ClienteID == clienteId);

            if (cuentaCorriente == null)
            {
                cuentaCorriente = new CuentaCorriente
                {
                    ClienteID = clienteId,
                    FechaCreacion = DateTime.Now
                };
                _context.CuentasCorrientes.Add(cuentaCorriente);
                _context.SaveChanges();
            }

            var pago = new PagoCuentaCorriente
            {
                CuentaCorrienteID = cuentaCorriente.CuentaCorrienteID,
                Fecha = DateTime.Now,
                Monto = monto,
                Descripcion = descripcion
            };

            _context.PagosCuentaCorriente.Add(pago);
            _context.SaveChanges();

            return Json(new { success = true, message = "Pago registrado exitosamente" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error al registrar pago: " + ex.Message });
        }
    }

    // Obtener resumen de cuenta corriente
    [HttpGet]
    public JsonResult ObtenerResumen(int clienteId)
    {
        try
        {
            var ventas = _context.Ventas
                .Where(v => v.ClienteID == clienteId)
                .ToList();

            var totalDeuda = ventas.Sum(v => v.Total);

            var cuentaCorriente = _context.CuentasCorrientes
                .Include(cc => cc.Pagos)
                .FirstOrDefault(cc => cc.ClienteID == clienteId);

            var totalPagos = cuentaCorriente?.Pagos != null
                ? cuentaCorriente.Pagos.Sum(p => p.Monto)
                : 0;

            var saldo = totalDeuda - totalPagos;

            return Json(new
            {
                success = true,
                totalDeuda,
                totalPagos,
                saldo
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }

    // Eliminar un pago
    [HttpPost]
    public JsonResult EliminarPago(int pagoId)
    {
        try
        {
            var pago = _context.PagosCuentaCorriente.FirstOrDefault(p => p.PagoID == pagoId);
            if (pago == null)
            {
                return Json(new { success = false, message = "Pago no encontrado" });
            }

            _context.PagosCuentaCorriente.Remove(pago);
            _context.SaveChanges();

            return Json(new { success = true, message = "Pago eliminado exitosamente" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error al eliminar pago: " + ex.Message });
        }
    }
}