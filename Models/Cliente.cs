using System.ComponentModel.DataAnnotations;

namespace ProyectoBohemia.Models;

public class Cliente
{
    [Key]
    public int ClienteID { get; set; }

    public int PersonaID { get; set; }
    public virtual Persona Persona { get; set; } = null!;

    public bool Eliminado { get; set; } = false;

    public int? LocalID { get; set; }
    public virtual Local? Local { get; set; }

    // Navegación
    public virtual CuentaCorriente? CuentaCorriente { get; set; }
    public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
