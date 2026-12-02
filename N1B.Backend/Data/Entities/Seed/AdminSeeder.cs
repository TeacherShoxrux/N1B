using GroFresh.WebApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GroFresh.WebApi.Data.Entities.Seed;

public static class AdminSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Admins.AnyAsync())
            return;

        var superAdmin = new Admin
        {
            FName = "Super",
            LName = "Admin",
            Phone = "+998901234567",
            Email = "admin@admin.com",
            Password = BCrypt.Net.BCrypt.HashPassword("12345678"),
            Status = true,
            AdminRoleId = 1, // 1 = Super Admin
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await context.Admins.AddAsync(superAdmin);
        await context.SaveChangesAsync();
    }
}