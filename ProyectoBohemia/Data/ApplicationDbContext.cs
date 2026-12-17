using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoBohemia.Models;
using ProyectoBohemia.Services;

namespace ProyectoBohemia.Data;

public class ApplicationDbContext : IdentityDbContext
{
    private readonly ITenantService? _tenantService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantService? tenantService = null)
        : base(options)
    {
        _tenantService = tenantService;
    }

    private bool EsSuperAdmin => _tenantService == null || _tenantService.EsSuperAdmin;
    private int? CurrentLocalId => _tenantService?.LocalID;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=BohemiaDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");
        }
    }

    public DbSet<Local> Locales { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Venta> Ventas { get; set; }
    public DbSet<DetalleVenta> DetalleVentas { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<CuentaCorriente> CuentasCorrientes { get; set; }
    public DbSet<PagoCuentaCorriente> PagosCuentaCorriente { get; set; }
    public DbSet<Persona> Personas { get; set; }
    public DbSet<Empleado> Empleados { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relación 1:1 entre Cliente y CuentaCorriente
        modelBuilder.Entity<Cliente>()
            .HasOne(c => c.CuentaCorriente)
            .WithOne(cc => cc.Cliente)
            .HasForeignKey<CuentaCorriente>(cc => cc.ClienteID);

        // Relación 1:N entre CuentaCorriente y PagoCuentaCorriente
        modelBuilder.Entity<PagoCuentaCorriente>()
            .HasOne(p => p.CuentaCorriente)
            .WithMany(cc => cc.Pagos)
            .HasForeignKey(p => p.CuentaCorrienteID);

        // Relación 1:N entre Cliente y Venta (nullable)
        modelBuilder.Entity<Venta>()
            .HasOne(v => v.Cliente)
            .WithMany(c => c.Ventas)
            .HasForeignKey(v => v.ClienteID)
            .IsRequired(false);

        // Composición Persona -> Empleado (1:0..1) y Persona -> Cliente (1:0..1)
        modelBuilder.Entity<Empleado>()
            .HasOne(e => e.Persona)
            .WithOne(p => p.Empleado)
            .HasForeignKey<Empleado>(e => e.PersonaID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Cliente>()
            .HasOne(c => c.Persona)
            .WithOne(p => p.Cliente)
            .HasForeignKey<Cliente>(c => c.PersonaID)
            .OnDelete(DeleteBehavior.Restrict);

        // Relaciones Multi-Local
        modelBuilder.Entity<Persona>()
            .HasOne(p => p.Local)
            .WithMany(l => l.Personas)
            .HasForeignKey(p => p.LocalID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Empleado>()
            .HasOne(e => e.Local)
            .WithMany(l => l.Empleados)
            .HasForeignKey(e => e.LocalID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Local)
            .WithMany(l => l.Productos)
            .HasForeignKey(p => p.LocalID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Cliente>()
            .HasOne(c => c.Local)
            .WithMany(l => l.Clientes)
            .HasForeignKey(c => c.LocalID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .HasOne(v => v.Local)
            .WithMany(l => l.Ventas)
            .HasForeignKey(v => v.LocalID)
            .OnDelete(DeleteBehavior.Restrict);

        // Filtros globales por Local (aislamiento multi-tenant)
        modelBuilder.Entity<Producto>()
            .HasQueryFilter(p => EsSuperAdmin || (CurrentLocalId != null && p.LocalID == CurrentLocalId));

        modelBuilder.Entity<Cliente>()
            .HasQueryFilter(c => EsSuperAdmin || (CurrentLocalId != null && c.LocalID == CurrentLocalId));

        modelBuilder.Entity<Venta>()
            .HasQueryFilter(v => EsSuperAdmin || (CurrentLocalId != null && v.LocalID == CurrentLocalId));

        modelBuilder.Entity<Persona>()
            .HasQueryFilter(p => EsSuperAdmin || (CurrentLocalId != null && p.LocalID == CurrentLocalId));

        modelBuilder.Entity<Empleado>()
            .HasQueryFilter(e => EsSuperAdmin || (CurrentLocalId != null && e.LocalID == CurrentLocalId));

        modelBuilder.Entity<CuentaCorriente>()
            .HasQueryFilter(cc => EsSuperAdmin || (CurrentLocalId != null && cc.Cliente.LocalID == CurrentLocalId));

        modelBuilder.Entity<PagoCuentaCorriente>()
            .HasQueryFilter(p => EsSuperAdmin || (CurrentLocalId != null && p.CuentaCorriente.Cliente.LocalID == CurrentLocalId));

        modelBuilder.Entity<DetalleVenta>()
            .HasQueryFilter(dv => EsSuperAdmin || (CurrentLocalId != null && dv.Productos.LocalID == CurrentLocalId));

        // Precisión decimal explícita para SQL Server
        modelBuilder.Entity<Producto>().Property(p => p.PrecioCosto).HasPrecision(18, 2);
        modelBuilder.Entity<Producto>().Property(p => p.PrecioVenta).HasPrecision(18, 2);
        modelBuilder.Entity<Venta>().Property(v => v.Total).HasPrecision(18, 2);
        modelBuilder.Entity<DetalleVenta>().Property(d => d.PrecioUnitario).HasPrecision(18, 2);
        modelBuilder.Entity<PagoCuentaCorriente>().Property(p => p.Monto).HasPrecision(18, 2);
    }

    public override int SaveChanges()
    {
        AsignarLocalAutomatico();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AsignarLocalAutomatico();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void AsignarLocalAutomatico()
    {
        if (EsSuperAdmin || CurrentLocalId == null)
        {
            return;
        }

        foreach (var entry in ChangeTracker.Entries().Where(e => e.State == EntityState.Added))
        {
            switch (entry.Entity)
            {
                case Producto p when p.LocalID == null:
                    p.LocalID = CurrentLocalId;
                    break;
                case Cliente c when c.LocalID == null:
                    c.LocalID = CurrentLocalId;
                    break;
                case Venta v when v.LocalID == null:
                    v.LocalID = CurrentLocalId;
                    break;
                case Persona per when per.LocalID == null:
                    per.LocalID = CurrentLocalId;
                    break;
                case Empleado emp when emp.LocalID == null:
                    emp.LocalID = CurrentLocalId;
                    break;
            }
        }
    }
}
