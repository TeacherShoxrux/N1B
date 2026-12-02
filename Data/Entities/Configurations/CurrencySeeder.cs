using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class CurrencySeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Currencies.AnyAsync())
            return;

        var currencies = new List<Currency>
        {
            new() { Country = "Uzbekistan Som", CurrencyCode = "UZS", CurrencySymbol = "so'm", ExchangeRate = 1.00m },
            new() { Country = "US Dollar", CurrencyCode = "USD", CurrencySymbol = "$", ExchangeRate = 1.00m },
            new() { Country = "Euro", CurrencyCode = "EUR", CurrencySymbol = "€", ExchangeRate = 1.00m },
            new() { Country = "Russian Ruble", CurrencyCode = "RUB", CurrencySymbol = "₽", ExchangeRate = 1.00m },
            new() { Country = "Kazakhstani Tenge", CurrencyCode = "KZT", CurrencySymbol = "₸", ExchangeRate = 1.00m }
        };

        await context.Currencies.AddRangeAsync(currencies);
        await context.SaveChangesAsync();
    }
}