using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class TimeSlotSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.TimeSlots.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var timeSlots = new List<TimeSlot>
        {
            new()
            {
                StartTime = new TimeOnly(10, 30, 0),
                EndTime = new TimeOnly(19, 30, 0),
                Status = true,
                Date = new DateOnly(2021, 4, 22),
                CreatedAt = now,
                UpdatedAt = now
            },
            new()
            {
                StartTime = new TimeOnly(1, 37, 0),
                EndTime = new TimeOnly(11, 0, 0),
                Status = true,
                Date = new DateOnly(2021, 5, 8),
                CreatedAt = now,
                UpdatedAt = now
            },
            new()
            {
                StartTime = new TimeOnly(9, 50, 0),
                EndTime = new TimeOnly(23, 30, 0),
                Status = true,
                Date = new DateOnly(2021, 4, 26),
                CreatedAt = now,
                UpdatedAt = now
            }
        };

        await context.TimeSlots.AddRangeAsync(timeSlots);
        await context.SaveChangesAsync();
    }
}