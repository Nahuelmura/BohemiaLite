using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoBohemia.Models;

namespace ProyectoBohemia.Data;

public static class DbInitializer
{
    public static async Task InicializarAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var config = services.GetRequiredService<IConfiguration>();
        var context = services.GetRequiredService<ApplicationDbContext>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        // 0. Aplicar migraciones pendientes automáticamente (crea tablas en SQL Server / MonsterASP)
        await context.Database.MigrateAsync();

        // 1. Crear roles base si no existen
        string[] roles = { Roles.SuperAdmin, Roles.AdminLocal, Roles.Empleado };
        foreach (var rol in roles)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        // 2. Crear cuenta SuperAdmin inicial desde appsettings.json
        var superEmail = config["SuperAdmin:Email"] ?? "superadmin@bohemia.com";
        var superPassword = config["SuperAdmin:Password"] ?? "SuperAdmin123!";

        var superUser = await userManager.FindByEmailAsync(superEmail);
        if (superUser == null)
        {
            superUser = new IdentityUser
            {
                UserName = superEmail,
                Email = superEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(superUser, superPassword);
            if (!createResult.Succeeded)
            {
                logger.LogError("No se pudo crear el SuperAdmin: {Errors}",
                    string.Join(", ", createResult.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(superUser, Roles.SuperAdmin))
        {
            await userManager.AddToRoleAsync(superUser, Roles.SuperAdmin);
        }

        // 3. Asegurar registro Persona + Empleado para el SuperAdmin
        var existeEmpleado = await context.Empleados
            .IgnoreQueryFilters()
            .AnyAsync(e => e.IdentityUserId == superUser.Id);

        if (!existeEmpleado)
        {
            var persona = new Persona
            {
                Nombre = "Super",
                Apellido = "Administrador",
                Email = superEmail,
                LocalID = null
            };
            context.Personas.Add(persona);
            await context.SaveChangesAsync();

            context.Empleados.Add(new Empleado
            {
                PersonaID = persona.PersonaID,
                IdentityUserId = superUser.Id,
                Roll = Ocupacion.SuperAdmin,
                Activo = true,
                LocalID = null
            });
            await context.SaveChangesAsync();
        }
    }
}
