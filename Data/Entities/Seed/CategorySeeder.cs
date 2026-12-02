using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class CategorySeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Categories.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var parentCategory = new Category
        {
            Name = "Test Category",
            ParentId = 0,
            Position = 0,
            Status = true,
            Image = "2023-10-18-652fd15b117f7.png",
            Priority = 1,
            CreatedAt = now,
            UpdatedAt = now
        };

        await context.Categories.AddAsync(parentCategory);
        await context.SaveChangesAsync(); // Id = 1 olishi uchun avval saqlaymiz

        var subCategory = new Category
        {
            Name = "Test Subcategory",
            ParentId = parentCategory.Id, // 1
            Position = 1,
            Status = true,
            Image = "def.png",
            Priority = 1,
            CreatedAt = now,
            UpdatedAt = now
        };

        await context.Categories.AddAsync(subCategory);
        await context.SaveChangesAsync();
    }
}