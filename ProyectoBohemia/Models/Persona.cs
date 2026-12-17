using System.ComponentModel.DataAnnotations;

namespace ProyectoBohemia.Models;

public class Persona
{
    [Key]
    public int PersonaID { get; set; }

    [StringLength(80)]
    public string? Nombre { get; set; }

    [StringLength(80)]
    public string? Apellido { get; set; }

    [StringLength(30)]
    public string? Telefono { get; set; }

    [StringLength(150)]
    public string? Domicilio { get; set; }

    [StringLength(100)]
    public string? Localidad { get; set; }

    [StringLength(30)]
    public string? Dni { get; set; }

    [StringLength(150)]
    public string? Email { get; set; }

    // Relación con Local (null para SuperAdmin)
    public int? LocalID { get; set; }
    public virtual Local? Local { get; set; }

    // Roles que puede tener esta persona en el sistema
    public virtual Empleado? Empleado { get; set; }
    public virtual Cliente? Cliente { get; set; }
}
