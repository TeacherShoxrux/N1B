using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class OauthPersonalAccessClientSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.OauthPersonalAccessClients.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var records = new List<OauthPersonalAccessClient>
        {
            new()
            {
                ClientId = 1,
                CreatedAt = now,
                UpdatedAt = now
            },
            new()
            {
                ClientId = 3,
                CreatedAt = now,
                UpdatedAt = now
            }
        };

        await context.OauthPersonalAccessClients.AddRangeAsync(records);
        await context.SaveChangesAsync();
    }
}