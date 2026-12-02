using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class LoginSetupSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.LoginSetups.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var setups = new List<LoginSetup>
        {
            new()
            {
                Key = "email_verification",
                Value = "0",
                CreatedAt = now,
                UpdatedAt = now
            },
            new()
            {
                Key = "phone_verification",
                Value = "0",
                CreatedAt = now,
                UpdatedAt = now
            },
            new()
            {
                Key = "login_options",
                Value = """{"manual_login":1,"otp_login":0,"social_media_login":0}""",
                CreatedAt = now,
                UpdatedAt = now
            },
            new()
            {
                Key = "social_media_for_login",
                Value = """{"google":0,"facebook":0,"apple":0}""",
                CreatedAt = now,
                UpdatedAt = now
            }
        };

        await context.LoginSetups.AddRangeAsync(setups);
        await context.SaveChangesAsync();
    }
}