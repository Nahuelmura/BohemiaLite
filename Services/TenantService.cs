using System.Security.Claims;
using ProyectoBohemia.Models;

namespace ProyectoBohemia.Services;

public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool EsSuperAdmin => User?.IsInRole(Roles.SuperAdmin) ?? false;

    public string? UserId => User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public int? LocalID
    {
        get
        {
            var claim = User?.FindFirst("LocalID")?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }
    }

    public string? LocalNombre => User?.FindFirst("LocalNombre")?.Value;
}
