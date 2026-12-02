using Microsoft.EntityFrameworkCore;

namespace N1B.Data.Entities.Seed;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.MigrateAsync();

        await AdminRoleSeeder.SeedAsync(context);
        await AdminSeeder.SeedAsync(context);
        await BranchSeeder.SeedAsync(context);
        await BusinessSettingSeeder.SeedAsync(context);
        await CurrencySeeder.SeedAsync(context);
        await LoginSetupSeeder.SeedAsync(context);
        await AddonSettingSeeder.SeedAsync(context);
        await OauthClientSeeder.SeedAsync(context);
        await OauthPersonalAccessClientSeeder.SeedAsync(context);
        await DeliveryChargeSetupSeeder.SeedAsync(context);
        await TimeSlotSeeder.SeedAsync(context);
        // DbInitializer.cs oxiriga (SaveChangesAsync dan keyin)
        await context.Database.ExecuteSqlRawAsync(@"
    DO $$
    DECLARE
        r RECORD;
    BEGIN
        FOR r IN (
            SELECT table_name, column_name
            FROM information_schema.columns
            WHERE table_schema = 'public' AND column_default LIKE 'nextval%'
        ) LOOP
            EXECUTE format(
                'SELECT setval(pg_get_serial_sequence(%L, %L), COALESCE(MAX(%I), 1)) FROM %I',
                r.table_name, r.column_name, r.column_name, r.table_name
            );
        END LOOP;
    END $$;
");
    }
}