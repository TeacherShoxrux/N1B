using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class BranchSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Branches.AnyAsync())
            return;

        var mainBranch = new Branch
        {
            RestaurantId = null,
            Name = "Main Branch",
            Email = "branch@n1b.uz",
            Phone = "+998901234567",
            Password = BCrypt.Net.BCrypt.HashPassword("12345678"),
            Latitude = "40.1039",
            Longitude = "65.3688",
            Address = "Navoiy shahri",
            Status = true,
            Coverage = 50, // km radius
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await context.Branches.AddAsync(mainBranch);
        await context.SaveChangesAsync();
    }
}