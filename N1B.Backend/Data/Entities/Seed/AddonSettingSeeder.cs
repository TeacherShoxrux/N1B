using GroFresh.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GroFresh.Infrastructure.Persistence.Seeders;

public static class AddonSettingSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.AddonSettings.AnyAsync())
            return;

        var settings = new List<AddonSetting>
        {
            new()
            {
                Id = Guid.Parse("998ccc62-d6a0-11ed-962c-0c7a158e4469"),
                KeyName = "stripe",
                LiveValues = """{"gateway":"stripe","mode":"live","status":"0","api_key":null,"published_key":null}""",
                TestValues = """{"gateway":"stripe","mode":"live","status":"0","api_key":null,"published_key":null}""",
                SettingsType = "payment_config",
                Mode = "live",
                IsActive = true,
                AdditionalData = """{"gateway_title":"Stripe","gateway_image":null}""",
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.Parse("101befdf-d44b-11ed-8564-0c7a158e4469"),
                KeyName = "paypal",
                LiveValues = """{"gateway":"paypal","mode":"live","status":"0","client_id":null,"client_secret":null}""",
                TestValues = """{"gateway":"paypal","mode":"live","status":"0","client_id":null,"client_secret":null}""",
                SettingsType = "payment_config",
                Mode = "live",
                IsActive = true,
                AdditionalData = """{"gateway_title":"Paypal","gateway_image":null}""",
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.Parse("070c6bbd-d777-11ed-96f4-0c7a158e4469"),
                KeyName = "twilio",
                LiveValues = """{"gateway":"twilio","mode":"live","status":0,"sid":null,"messaging_service_sid":null,"token":null,"from":null,"otp_template":null}""",
                TestValues = """{"gateway":"twilio","mode":"live","status":0,"sid":null,"messaging_service_sid":null,"token":null,"from":null,"otp_template":null}""",
                SettingsType = "sms_config",
                Mode = "live",
                IsActive = true,
                UpdatedAt = DateTime.UtcNow
            },
            // O'zbekiston mahalliy tizimlari uchun (Click / Payme / Eskiz SMS)
            new()
            {
                Id = Guid.NewGuid(),
                KeyName = "click",
                LiveValues = """{"gateway":"click","mode":"live","status":"0","merchant_id":null,"service_id":null,"secret_key":null}""",
                TestValues = """{"gateway":"click","mode":"test","status":"0","merchant_id":null,"service_id":null,"secret_key":null}""",
                SettingsType = "payment_config",
                Mode = "test",
                IsActive = false,
                AdditionalData = """{"gateway_title":"Click","gateway_image":null}""",
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.NewGuid(),
                KeyName = "payme",
                LiveValues = """{"gateway":"payme","mode":"live","status":"0","merchant_id":null,"secret_key":null}""",
                TestValues = """{"gateway":"payme","mode":"test","status":"0","merchant_id":null,"secret_key":null}""",
                SettingsType = "payment_config",
                Mode = "test",
                IsActive = false,
                AdditionalData = """{"gateway_title":"Payme","gateway_image":null}""",
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = Guid.NewGuid(),
                KeyName = "eskiz_sms",
                LiveValues = """{"gateway":"eskiz_sms","mode":"live","status":0,"email":null,"password":null,"from":"4546"}""",
                TestValues = """{"gateway":"eskiz_sms","mode":"test","status":0,"email":null,"password":null,"from":"4546"}""",
                SettingsType = "sms_config",
                Mode = "live",
                IsActive = true,
                UpdatedAt = DateTime.UtcNow
            }
        };

        await context.AddonSettings.AddRangeAsync(settings);
        await context.SaveChangesAsync();
    }
}