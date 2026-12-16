using System.ComponentModel.DataAnnotations;
using System.Globalization;


namespace ProyectoBohemia.Models;



public class Venta

{
   [Key]
   public int VentaID { get; set; }
   //    public int PersonaID { get; set; }
   public DateTime Fecha_Venta { get; set; }
   public decimal Total { get; set; }

   public Forma_pago Forma_pago { get; set; } // es la forma con el que el local cobra la

   public string? UsuarioID { get; set; }
   public int? LocalID { get; set; }
   public virtual Local? Local { get; set; }
   public int? ClienteID { get; set; }
   public virtual Cliente? Cliente { get; set; }
   public ICollection<DetalleVenta> DetalleVentas { get; set; }

}


public enum Forma_pago
{
    Contado = 1,
    Lista_financiacion = 2,
    Descuento_10 = 3,
    Descuento_15 = 4,
    Descuento_20 = 5,
    Descuento_25 = 6,
    Descuento_30 = 7,
    Descuento_35 = 8,
    Descuento_40 = 9,
    Descuento_45 = 10,
    Descuento_50 = 11,
    Descuento_55 = 12,
    Descuento_60 = 13,
    Descuento_70 = 14,
    Descuento_80 = 15, 
    Descuento_90 = 16,
    Descuento_100 = 17
}

public class VentaVistaInforme

{

   public int VentaID { get; set; }
   public DateTime Fecha_Venta { get; set; }  // Mantener la fecha original

   public string Fecha_Ventas { get; set; }
   public string Fecha_VentaStr => Fecha_Venta.ToString("dd/MM/yyyy HH:mm", new CultureInfo("es-AR"));
   public decimal Total { get; set; }
   public decimal GananciaTotal { get; set; }

   public int NumeroVenta { get; set; }


   public string? UsuarioID { get; set; }

   public string? EmailUsuario { get; set; }

   public string? Observacion { get; set; }

   public string? Codigo { get; set; }

   public Forma_pago Forma_pago { get; set; }

   public  string? Forma_pagostring { get; set; }

   public List<VistadetalleVenta> ListadoDetalle { get; set; }



}