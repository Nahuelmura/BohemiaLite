namespace ProyectoBohemia.Models;

public class DashboardViewModel
{
    public bool EsSuperAdmin { get; set; }
    public string? LocalNombre { get; set; }

    // KPIs de Local (Admin / Empleado)
    public int VentasHoyCantidad { get; set; }
    public decimal VentasHoyTotal { get; set; }
    public int VentasMesCantidad { get; set; }
    public decimal VentasMesTotal { get; set; }
    public int TotalProductosActivos { get; set; }
    public int TotalUnidadesStock { get; set; }
    public int TotalClientesActivos { get; set; }

    // KPIs de SuperAdmin
    public int TotalLocalesActivos { get; set; }
    public int TotalLocalesInactivos { get; set; }
    public int TotalEmpleadosActivos { get; set; }

    // Alerta de stock menor a 2
    public List<ProductoBajoStockItem> ProductosBajoStock { get; set; } = new();
}

public class ProductoBajoStockItem
{
    public int ProductoID { get; set; }
    public string Codigo { get; set; } = "-";
    public string Descripcion { get; set; } = string.Empty;
    public string? Observacion { get; set; }
    public int Cantidad { get; set; }
}
