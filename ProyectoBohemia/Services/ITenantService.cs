namespace ProyectoBohemia.Services;

public interface ITenantService
{
    int? LocalID { get; }
    string? LocalNombre { get; }
    bool EsSuperAdmin { get; }
    string? UserId { get; }
}
