using System.ComponentModel.DataAnnotations;

namespace ProyectoBohemia.Models;

public class CuentaCorriente
{
    [Key]
    public int CuentaCorrienteID { get; set; }
    public int ClienteID { get; set; }
    public DateTime FechaCreacion { get; set; }

    // Navegación
    public virtual Cliente Cliente { get; set; }
    public virtual ICollection<PagoCuentaCorriente> Pagos { get; set; }
}
