using System.ComponentModel.DataAnnotations;

namespace ProyectoBohemia.Models;

public enum Ocupacion
{
    SuperAdmin = 1,
    Administrador = 2,
    Empleado = 3
}

public class Empleado
{
    [Key]
    public int EmpleadoID { get; set; }

    public int PersonaID { get; set; }
    public virtual Persona Persona { get; set; } = null!;

    // Relación con ASP.NET Core Identity
    public string? IdentityUserId { get; set; }

    public Ocupacion Roll { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaAlta { get; set; } = DateTime.Now;

    // Relación con Local (null para SuperAdmin)
    public int? LocalID { get; set; }
    public virtual Local? Local { get; set; }
}
