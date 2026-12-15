using System.ComponentModel.DataAnnotations;

namespace ProyectoBohemia.Models;

public class Local
{
    [Key]
    public int LocalID { get; set; }

    [Required(ErrorMessage = "El nombre del local es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Direccion { get; set; }

    [StringLength(50)]
    public string? Telefono { get; set; }

    [StringLength(30)]
    public string? Cuit { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaAlta { get; set; } = DateTime.Now;

    // Navegación
    public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();
    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
    public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
