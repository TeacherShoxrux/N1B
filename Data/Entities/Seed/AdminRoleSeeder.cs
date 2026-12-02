using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class AdminRoleSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.AdminRoles.AnyAsync())
            return;

        var masterRole = new AdminRole
        {
            Name = "Master Admin",
            ModuleAccess = null,
            Status = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await context.AdminRoles.AddAsync(masterRole);
        await context.SaveChangesAsync();
    }
}