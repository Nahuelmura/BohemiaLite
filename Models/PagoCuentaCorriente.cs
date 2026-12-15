using System.ComponentModel.DataAnnotations;

namespace ProyectoBohemia.Models;

public class PagoCuentaCorriente
{
    [Key]
    public int PagoID { get; set; }
    public int CuentaCorrienteID { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Monto { get; set; }
    public string? Descripcion { get; set; }

    // Navegación
    public virtual CuentaCorriente CuentaCorriente { get; set; }
}
