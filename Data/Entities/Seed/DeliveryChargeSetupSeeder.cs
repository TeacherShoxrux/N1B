using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class DeliveryChargeSetupSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.DeliveryChargeSetups.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var defaultSetup = new DeliveryChargeSetup
        {
            BranchId = 1,
            DeliveryChargeType = "fixed",
            DeliveryChargePerKilometer = 0m,
            MinimumDeliveryCharge = 0m,
            MinimumDistanceForFreeDelivery = 0d,
            FixedDeliveryCharge = 100m,
            CreatedAt = now,
            UpdatedAt = now
        };

        await context.DeliveryChargeSetups.AddAsync(defaultSetup);
        await context.SaveChangesAsync();
    }
}