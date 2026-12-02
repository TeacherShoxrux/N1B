using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class ProductSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Products.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var product = new Product
        {
            Name = "Test Product",
            Description = "Test product description",
            Image = """["2023-10-18-652fd303e4f34.png"]""",
            Price = 100.00m,
            Variations = "[]",
            Tax = 0.00m,
            Status = true,
            Attributes = "[]",
            CategoryIds = """[{"id":"1","position":1},{"id":"2","position":2}]""",
            ChoiceOptions = "[]",
            Discount = 0.00m,
            DiscountType = "percent",
            TaxType = "percent",
            Unit = "kg",
            TotalStock = 50,
            Capacity = 1.00m,
            DailyNeeds = false,
            PopularityCount = 0,
            IsFeatured = false,
            ViewCount = 0,
            MaximumOrderQuantity = 10,
            Weight = 0.00m,
            CreatedAt = now,
            UpdatedAt = now
        };

        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();
    }
}