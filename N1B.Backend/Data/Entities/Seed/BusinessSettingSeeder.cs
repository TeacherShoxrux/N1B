using Microsoft.EntityFrameworkCore;
using N1B.Data.Entities;

namespace N1B.Data.Entities.Seed;

public static class BusinessSettingSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.BusinessSettings.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var defaultSettings = new Dictionary<string, string?>
        {
            ["self_pickup"] = "1",
            ["restaurant_name"] = "N1B Market",
            ["currency"] = "UZS",
            ["logo"] = "2021-06-21-60d0370804378.png",
            ["mail_config"] = """{"status":0,"name":"Delivery APP","host":"mail.demo.com","driver":"smtp","port":"587","username":"info@demo.com","email_id":"info@demo.com","encryption":"tls","password":"demo"}""",
            ["delivery_charge"] = "10000",
            ["ssl_commerz_payment"] = """{"status":"0","store_id":null,"store_password":null}""",
            ["paypal"] = """{"status":"0","paypal_client_id":null,"paypal_secret":null}""",
            ["stripe"] = """{"status":"0","api_key":null,"published_key":null}""",
            ["phone"] = "+998901234567",
            ["footer_text"] = "Copyright N1B",
            ["address"] = "Navoiy shahri",
            ["email_address"] = "info@n1b.uz",
            ["cash_on_delivery"] = """{"status":"1"}""",
            ["email_verification"] = "0",
            ["digital_payment"] = """{"status":"1"}""",
            ["terms_and_conditions"] = """{"background_image":null,"description":"<p></p>"}""",
            ["fcm_topic"] = "",
            ["fcm_project_id"] = "3f34f34",
            ["push_notification_key"] = "demo",
            ["order_pending_message"] = """{"status":1,"message":"Your order has been placed successfully."}""",
            ["order_processing_message"] = """{"status":1,"message":"Your order is being prepared."}""",
            ["out_for_delivery_message"] = """{"status":1,"message":"Order out for delivery."}""",
            ["order_delivered_message"] = """{"status":1,"message":"Delivered"}""",
            ["delivery_boy_assign_message"] = """{"status":1,"message":"Delivery man assigned"}""",
            ["delivery_boy_start_message"] = """{"status":1,"message":"Start delivery"}""",
            ["delivery_boy_delivered_message"] = """{"status":1,"message":"Order delivered"}""",
            ["order_confirmation_msg"] = """{"status":1,"message":"Your order has been confirmed."}""",
            ["razor_pay"] = """{"status":"0","razor_key":null,"razor_secret":null}""",
            ["location_coverage"] = """{"status":1,"longitude":"65.3688","latitude":"40.1039","coverage":"50"}""",
            ["minimum_order_value"] = "30000",
            ["software_mode"] = "dev",
            ["software_version"] = "1.0",
            ["paystack"] = """{"status":"0","publicKey":null,"secretKey":null,"paymentUrl":"https://api.paystack.co","merchantEmail":null}""",
            ["senang_pay"] = """{"status":"0","secret_key":null,"merchant_id":null}""",
            ["privacy_policy"] = """{"background_image":null,"description":"<p></p>"}""",
            ["about_us"] = """{"background_image":null,"description":"<p><strong>N1B</strong></p>"}""",
            ["currency_symbol_position"] = "right",
            ["country"] = "UZ",
            ["language"] = """[{"id":1,"name":"en","direction":"ltr","code":"en","status":1,"default":true}]""",
            ["time_zone"] = "Asia/Tashkent",
            ["phone_verification"] = "0",
            ["maintenance_mode"] = "0",
            ["twilio_sms"] = """{"status":0,"sid":null,"token":null,"from":null,"otp_template":null}""",
            ["nexmo_sms"] = """{"status":0,"api_key":null,"api_secret":null,"signature_secret":"","private_key":"","application_id":"","from":null,"otp_template":null}""",
            ["2factor_sms"] = """{"status":"0","api_key":null}""",
            ["msg91_sms"] = """{"status":0,"template_id":null,"authkey":null}""",
            ["pagination_limit"] = "10",
            ["map_api_key"] = "",
            ["delivery_management"] = """{"status":1,"min_shipping_charge":10000,"shipping_per_km":2000}""",
            ["play_store_config"] = """{"status":"","link":"","min_version":"1"}""",
            ["app_store_config"] = """{"status":"","link":"","min_version":"1"}""",
            ["recaptcha"] = """{"status":"0","site_key":"","secret_key":""}""",
            ["decimal_point_settings"] = "0",
            ["time_format"] = "24",
            ["minimum_stock_limit"] = "1",
            ["faq"] = """{"background_image":null,"description":""}""",
            ["google_social_login"] = "1",
            ["facebook_social_login"] = "1",
            ["wallet_status"] = "1",
            ["loyalty_point_status"] = "1",
            ["ref_earning_status"] = "0",
            ["loyalty_point_exchange_rate"] = "0",
            ["ref_earning_exchange_rate"] = "0",
            ["loyalty_point_percent_on_item_purchase"] = "0",
            ["loyalty_point_minimum_point"] = "1",
            ["free_delivery_over_amount"] = "200000",
            ["maximum_amount_for_cod_order"] = "1000000",
            ["cookies"] = """{"status":"1","text":"Allow Cookies for this site"}""",
            ["offline_payment"] = """{"status":"1"}""",
            ["product_vat_tax_status"] = "excluded",
            ["whatsapp"] = """{"status":"0","number":""}""",
            ["telegram"] = """{"status":"0","user_name":""}""",
            ["messenger"] = """{"status":"0","user_name":""}""",
            ["featured_product_status"] = "1",
            ["trending_product_status"] = "1",
            ["most_reviewed_product_status"] = "1",
            ["recommended_product_status"] = "1",
            ["fav_icon"] = "",
            ["dm_self_registration"] = "1",
            ["maximum_otp_hit"] = "5",
            ["otp_resend_time"] = "60",
            ["temporary_block_time"] = "600",
            ["maximum_login_hit"] = "5",
            ["temporary_login_block_time"] = "600",
            ["guest_checkout"] = "1",
            ["partial_payment"] = "1",
            ["partial_payment_combine_with"] = "all",
            ["deliveryman_order_processing_message"] = """{"status":0,"message":""}""",
            ["add_fund_wallet_message"] = """{"status":0,"message":""}""",
            ["add_fund_wallet_bonus_message"] = """{"status":0,"message":""}""",
            ["apple_login"] = """{"status":0,"login_medium":"apple","client_id":"","client_secret":"","team_id":"","key_id":"","service_file":"","redirect_url":""}""",
            ["customer_notify_message"] = """{"status":0,"message":""}""",
            ["returned_message"] = """{"status":0,"message":""}""",
            ["failed_message"] = """{"status":0,"message":""}""",
            ["canceled_message"] = """{"status":0,"message":""}""",
            ["firebase_otp_verification"] = """{"status":0,"web_api_key":""}""",
            ["push_notification_service_file_content"] = "",
            ["maintenance_system_setup"] = "[]",
            ["maintenance_duration_setup"] = """{"maintenance_duration":"until_change","start_date":null,"end_date":null}""",
            ["maintenance_message_setup"] = """{"business_number":1,"business_email":1,"maintenance_message":"We are Cooking Up Something Special!","message_body":"Our system is currently undergoing maintenance."}""",
            ["product_weight_unit"] = "kg",
            ["google_map_status"] = "1",
            ["admin_order_notification"] = "1",
            ["admin_order_notification_type"] = "manual"
        };

        var entities = defaultSettings.Select(kvp => new BusinessSetting
        {
            Key = kvp.Key,
            Value = kvp.Value,
            CreatedAt = now,
            UpdatedAt = now
        }).ToList();

        await context.BusinessSettings.AddRangeAsync(entities);
        await context.SaveChangesAsync();
    }
}