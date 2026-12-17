using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ProyectoBohemia.Data;

namespace ProyectoBohemia.Services;

public class CustomUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<IdentityUser, IdentityRole>
{
    private readonly ApplicationDbContext _context;

    public CustomUserClaimsPrincipalFactory(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> optionsAccessor,
        ApplicationDbContext context)
        : base(userManager, roleManager, optionsAccessor)
    {
        _context = context;
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(IdentityUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        var empleado = await _context.Empleados
            .IgnoreQueryFilters()
            .Include(e => e.Local)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.IdentityUserId == user.Id);

        if (empleado?.LocalID != null)
        {
            identity.AddClaim(new Claim("LocalID", empleado.LocalID.Value.ToString()));
            if (!string.IsNullOrWhiteSpace(empleado.Local?.Nombre))
            {
                identity.AddClaim(new Claim("LocalNombre", empleado.Local.Nombre));
            }
        }

        return identity;
    }
}
