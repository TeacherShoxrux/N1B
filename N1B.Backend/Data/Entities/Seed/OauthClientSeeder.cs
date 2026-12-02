using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class OauthClientSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.OauthClients.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var clients = new List<OauthClient>
        {
            new()
            {
                Name = "Laravel Personal Access Client",
                Secret = "z5ky1aF18fNgAczYo0W2MdglqUxpyt0KsKdmbRIt",
                Provider = null,
                Redirect = "http://localhost",
                PersonalAccessClient = true,
                PasswordClient = false,
                Revoked = false,
                CreatedAt = now,
                UpdatedAt = now
            },
            new()
            {
                Name = "Laravel Password Grant Client",
                Secret = "clk5DEe0ANVDYwD79OUYBkLcZ6CLSykUvULubUuk",
                Provider = "users",
                Redirect = "http://localhost",
                PersonalAccessClient = false,
                PasswordClient = true,
                Revoked = false,
                CreatedAt = now,
                UpdatedAt = now
            },
            new()
            {
                Name = "Laravel Personal Access Client",
                Secret = "v89pXMpj0Pv49vFb3vC0uqTZvTRPEGtso4wpvkab",
                Provider = null,
                Redirect = "http://localhost",
                PersonalAccessClient = true,
                PasswordClient = false,
                Revoked = false,
                CreatedAt = now,
                UpdatedAt = now
            },
            new()
            {
                Name = "Laravel Password Grant Client",
                Secret = "07Q6Fu6riULXZnYy1yd8lApmsn45TrZZyZKPxW3T",
                Provider = "users",
                Redirect = "http://localhost",
                PersonalAccessClient = false,
                PasswordClient = true,
                Revoked = false,
                CreatedAt = now,
                UpdatedAt = now
            }
        };

        await context.OauthClients.AddRangeAsync(clients);
        await context.SaveChangesAsync();
    }
}