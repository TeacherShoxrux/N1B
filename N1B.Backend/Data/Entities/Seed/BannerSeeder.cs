using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class BannerSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Banners.AnyAsync())
            return;

        var banner = new Banner
        {
            Title = "Test Banner",
            Image = "2023-10-18-652fd17b82b49.png",
            ProductId = null,
            CategoryId = 1,
            Status = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await context.Banners.AddAsync(banner);
        await context.SaveChangesAsync();
    }
}