using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace N1B.Backend.Migrations;

/// <inheritdoc />
public partial class _20261202071956_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "addon_settings",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                key_name = table.Column<string>(type: "character varying(191)", maxLength: 191, nullable: true),
                live_values = table.Column<string>(type: "text", nullable: true),
                test_values = table.Column<string>(type: "text", nullable: true),
                settings_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "live"),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                additional_data = table.Column<string>(type: "jsonb", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_addon_settings", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "admin_roles",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                module_access = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_admin_roles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "admins",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                f_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                l_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                identity_image = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                identity_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                identity_number = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                image = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                password = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                remember_token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                fcm_token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                admin_role_id = table.Column<long>(type: "bigint", nullable: false, defaultValue: 2L),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_admins", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ai_settings",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ai_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                base_url = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                api_key = table.Column<string>(type: "text", nullable: true),
                organization_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ai_settings", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "attributes",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_attributes", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "banners",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                image = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                product_id = table.Column<long>(type: "bigint", nullable: true),
                category_id = table.Column<long>(type: "bigint", nullable: true),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_banners", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "branches",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                restaurant_id = table.Column<long>(type: "bigint", nullable: true),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                phone = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                password = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                latitude = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                longitude = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                address = table.Column<string>(type: "text", nullable: true),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                coverage = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                remember_token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                image = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_branches", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "business_settings",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                key = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                value = table.Column<string>(type: "text", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_business_settings", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "categories",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                parent_id = table.Column<long>(type: "bigint", nullable: false),
                position = table.Column<int>(type: "integer", nullable: false),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                image = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "def.png"),
                priority = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_categories", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "category_discounts",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                category_id = table.Column<int>(type: "integer", nullable: false),
                start_date = table.Column<DateOnly>(type: "date", nullable: true),
                expire_date = table.Column<DateOnly>(type: "date", nullable: true),
                discount_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                discount_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                maximum_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_category_discounts", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "CategorySearchedByUsers",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                CategoryId = table.Column<long>(type: "bigint", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CategorySearchedByUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "conversations",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                message = table.Column<string>(type: "text", nullable: true),
                reply = table.Column<string>(type: "text", nullable: true),
                @checked = table.Column<bool>(name: "checked", type: "boolean", nullable: false, defaultValue: false),
                image = table.Column<string>(type: "text", nullable: true),
                is_reply = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_conversations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "coupons",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                code = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                start_date = table.Column<DateOnly>(type: "date", nullable: true),
                expire_date = table.Column<DateOnly>(type: "date", nullable: true),
                min_purchase = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                max_discount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                discount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                discount_type = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false, defaultValue: "percentage"),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                coupon_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "default"),
                limit = table.Column<int>(type: "integer", nullable: true),
                customer_id = table.Column<int>(type: "integer", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_coupons", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "currencies",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                country = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                currency_code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                currency_symbol = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                exchange_rate = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_currencies", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "customer_addresses",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                address_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                contact_person_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                address = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                latitude = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                longitude = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                is_guest = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                contact_person_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                road = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                house = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                floor = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_customer_addresses", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "d_m_reviews",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                delivery_man_id = table.Column<long>(type: "bigint", nullable: false),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                order_id = table.Column<long>(type: "bigint", nullable: false),
                comment = table.Column<string>(type: "text", nullable: true),
                attachment = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                rating = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_d_m_reviews", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "dc_conversations",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_dc_conversations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "delivery_charge_by_areas",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                branch_id = table.Column<int>(type: "integer", nullable: false),
                area_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                delivery_charge = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_delivery_charge_by_areas", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "delivery_charge_setups",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                branch_id = table.Column<int>(type: "integer", nullable: false),
                delivery_charge_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "distance"),
                delivery_charge_per_kilometer = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                minimum_delivery_charge = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                minimum_distance_for_free_delivery = table.Column<double>(type: "double precision", nullable: false, defaultValue: 0.0),
                fixed_delivery_charge = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_delivery_charge_setups", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "delivery_histories",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<long>(type: "bigint", nullable: true),
                deliveryman_id = table.Column<long>(type: "bigint", nullable: true),
                time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                longitude = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                latitude = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                location = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_delivery_histories", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "delivery_men",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                f_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                l_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                identity_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                identity_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                identity_image = table.Column<string>(type: "text", nullable: true),
                image = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                password = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                auth_token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                fcm_token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                branch_id = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                application_status = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "approved"),
                login_hit_count = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                is_temp_blocked = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                temp_block_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                language_code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "en"),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_delivery_men", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "email_verifications",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                otp_hit_count = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                is_temp_blocked = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                temp_block_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_email_verifications", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "failed_jobs",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                connection = table.Column<string>(type: "text", nullable: false),
                queue = table.Column<string>(type: "text", nullable: false),
                payload = table.Column<string>(type: "text", nullable: false),
                exception = table.Column<string>(type: "text", nullable: false),
                failed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_failed_jobs", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "favorite_products",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                product_id = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_favorite_products", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "flash_deal_products",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                flash_deal_id = table.Column<long>(type: "bigint", nullable: true),
                product_id = table.Column<long>(type: "bigint", nullable: true),
                discount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                discount_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_flash_deal_products", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "flash_deals",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                start_date = table.Column<DateOnly>(type: "date", nullable: true),
                end_date = table.Column<DateOnly>(type: "date", nullable: true),
                deal_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                featured = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                image = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_flash_deals", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "guest_users",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ip_address = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                fcm_token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                language_code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "en"),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_guest_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "login_setups",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                key = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                value = table.Column<string>(type: "text", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_login_setups", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "loyalty_transactions",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                transaction_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                credit = table.Column<decimal>(type: "numeric(24,2)", nullable: false, defaultValue: 0.00m),
                debit = table.Column<decimal>(type: "numeric(24,2)", nullable: false, defaultValue: 0.00m),
                balance = table.Column<decimal>(type: "numeric(24,2)", nullable: false, defaultValue: 0.00m),
                transaction_type = table.Column<string>(type: "character varying(191)", maxLength: 191, nullable: true),
                reference = table.Column<string>(type: "character varying(191)", maxLength: 191, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_loyalty_transactions", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "messages",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                conversation_id = table.Column<long>(type: "bigint", nullable: false),
                customer_id = table.Column<long>(type: "bigint", nullable: true),
                deliveryman_id = table.Column<long>(type: "bigint", nullable: true),
                message = table.Column<string>(type: "text", nullable: true),
                attachment = table.Column<string>(type: "text", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_messages", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "newsletters",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_newsletters", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "notifications",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                image = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notifications", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "oauth_access_tokens",
            columns: table => new
            {
                id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                client_id = table.Column<long>(type: "bigint", nullable: false),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                scopes = table.Column<string>(type: "text", nullable: true),
                revoked = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_oauth_access_tokens", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "oauth_auth_codes",
            columns: table => new
            {
                id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                client_id = table.Column<long>(type: "bigint", nullable: false),
                scopes = table.Column<string>(type: "text", nullable: true),
                revoked = table.Column<bool>(type: "boolean", nullable: false),
                expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_oauth_auth_codes", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "oauth_clients",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                secret = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                provider = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                redirect = table.Column<string>(type: "text", nullable: false),
                personal_access_client = table.Column<bool>(type: "boolean", nullable: false),
                password_client = table.Column<bool>(type: "boolean", nullable: false),
                revoked = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_oauth_clients", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "oauth_refresh_tokens",
            columns: table => new
            {
                id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                access_token_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                revoked = table.Column<bool>(type: "boolean", nullable: false),
                expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_oauth_refresh_tokens", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "OauthPersonalAccessClients",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ClientId = table.Column<long>(type: "bigint", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OauthPersonalAccessClients", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "offline_payment_methods",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                method_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                method_fields = table.Column<string>(type: "text", nullable: false),
                payment_note = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                method_informations = table.Column<string>(type: "text", nullable: false),
                status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_offline_payment_methods", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "offline_payments",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<long>(type: "bigint", nullable: false),
                payment_info = table.Column<string>(type: "text", nullable: true),
                status = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                denied_note = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_offline_payments", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "order_areas",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<long>(type: "bigint", nullable: false),
                branch_id = table.Column<long>(type: "bigint", nullable: false),
                area_id = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_order_areas", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "order_change_amounts",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<long>(type: "bigint", nullable: false),
                order_amount = table.Column<decimal>(type: "numeric(20,2)", nullable: false, defaultValue: 0.00m),
                paid_amount = table.Column<decimal>(type: "numeric(20,2)", nullable: false, defaultValue: 0.00m),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_order_change_amounts", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "order_delivery_histories",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<long>(type: "bigint", nullable: true),
                delivery_man_id = table.Column<long>(type: "bigint", nullable: true),
                start_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                end_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                start_location = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                end_location = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_order_delivery_histories", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "order_details",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                product_id = table.Column<long>(type: "bigint", nullable: true),
                order_id = table.Column<long>(type: "bigint", nullable: true),
                price = table.Column<decimal>(type: "numeric(24,18)", nullable: false),
                product_details = table.Column<string>(type: "text", nullable: true),
                variation = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                discount_on_product = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                discount_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "amount"),
                quantity = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                tax_amount = table.Column<decimal>(type: "numeric(24,18)", nullable: false),
                variant = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                unit = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "pc"),
                is_stock_decreased = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                time_slot_id = table.Column<long>(type: "bigint", nullable: true),
                delivery_date = table.Column<DateOnly>(type: "date", nullable: true),
                vat_status = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "excluded"),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_order_details", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "order_images",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<long>(type: "bigint", nullable: false),
                image = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_order_images", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "order_partial_payments",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<long>(type: "bigint", nullable: false),
                paid_with = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                paid_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                due_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_order_partial_payments", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "orders",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                is_guest = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                order_amount = table.Column<decimal>(type: "numeric(24,18)", nullable: false),
                coupon_discount_amount = table.Column<decimal>(type: "numeric(24,18)", nullable: false),
                coupon_discount_title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                payment_status = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "unpaid"),
                order_status = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "pending"),
                total_tax_amount = table.Column<decimal>(type: "numeric(24,18)", nullable: false),
                payment_method = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                transaction_reference = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                delivery_address_id = table.Column<long>(type: "bigint", nullable: true),
                @checked = table.Column<bool>(name: "checked", type: "boolean", nullable: false, defaultValue: false),
                delivery_man_id = table.Column<long>(type: "bigint", nullable: true),
                delivery_charge = table.Column<decimal>(type: "numeric(24,18)", nullable: false),
                order_note = table.Column<string>(type: "text", nullable: true),
                coupon_code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                order_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "delivery"),
                branch_id = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                time_slot_id = table.Column<long>(type: "bigint", nullable: true),
                date = table.Column<DateOnly>(type: "date", nullable: true),
                delivery_date = table.Column<DateOnly>(type: "date", nullable: true),
                callback = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                extra_discount = table.Column<decimal>(type: "numeric(24,18)", nullable: false),
                delivery_address = table.Column<string>(type: "text", nullable: true),
                payment_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                payment_note = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                free_delivery_amount = table.Column<decimal>(type: "numeric(24,18)", nullable: false),
                weight_charge_amount = table.Column<decimal>(type: "numeric(24,18)", nullable: false),
                bring_change_amount = table.Column<decimal>(type: "numeric(24,18)", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_orders", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "password_resets",
            columns: table => new
            {
                email_or_phone = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                otp_hit_count = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                is_temp_blocked = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                temp_block_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_password_resets", x => x.email_or_phone);
            });

        migrationBuilder.CreateTable(
            name: "payment_requests",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                payer_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                receiver_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                payment_amount = table.Column<decimal>(type: "numeric(24,2)", nullable: false, defaultValue: 0.00m),
                gateway_callback_url = table.Column<string>(type: "character varying(191)", maxLength: 191, nullable: true),
                success_hook = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                failure_hook = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                transaction_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                currency_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "UZS"),
                payment_method = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                additional_data = table.Column<string>(type: "jsonb", nullable: true),
                is_paid = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                payer_information = table.Column<string>(type: "jsonb", nullable: true),
                external_redirect_link = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                receiver_information = table.Column<string>(type: "jsonb", nullable: true),
                attribute_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                attribute = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                payment_platform = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_payment_requests", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "phone_verifications",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                phone = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                otp_hit_count = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                is_temp_blocked = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                temp_block_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_phone_verifications", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "product_searched_by_user",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                product_id = table.Column<long>(type: "bigint", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_product_searched_by_user", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "product_tag",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                product_id = table.Column<long>(type: "bigint", nullable: false),
                tag_id = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_product_tag", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "products",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                description = table.Column<string>(type: "text", nullable: true),
                image = table.Column<string>(type: "jsonb", nullable: true),
                price = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                variations = table.Column<string>(type: "jsonb", nullable: true),
                tax = table.Column<decimal>(type: "numeric(8,2)", nullable: false, defaultValue: 0.00m),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                attributes = table.Column<string>(type: "jsonb", nullable: true),
                category_ids = table.Column<string>(type: "jsonb", nullable: true),
                choice_options = table.Column<string>(type: "jsonb", nullable: true),
                discount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                discount_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "percent"),
                tax_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "percent"),
                unit = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "pc"),
                total_stock = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                capacity = table.Column<decimal>(type: "numeric(8,2)", nullable: true),
                daily_needs = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                popularity_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                is_featured = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                view_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                maximum_order_quantity = table.Column<int>(type: "integer", nullable: false, defaultValue: 10),
                weight = table.Column<decimal>(type: "numeric(8,2)", nullable: false, defaultValue: 0.00m),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_products", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "recent_searches",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                keyword = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_recent_searches", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "register_devices",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                user_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                ip_address = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                browser_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                browser_version = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                device_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                device_platform = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                is_robot = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "0"),
                unique_identifier = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_register_devices", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "reviews",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                product_id = table.Column<long>(type: "bigint", nullable: false),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                comment = table.Column<string>(type: "text", nullable: true),
                attachment = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                rating = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                order_id = table.Column<long>(type: "bigint", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_reviews", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "searched_categories",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                recent_search_id = table.Column<long>(type: "bigint", nullable: true),
                category_id = table.Column<long>(type: "bigint", nullable: true),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_searched_categories", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "searched_data",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                category_id = table.Column<long>(type: "bigint", nullable: true),
                attribute = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                attribute_id = table.Column<long>(type: "bigint", nullable: true),
                response_data_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                volume = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_searched_data", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "searched_keyword_counts",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                recent_search_id = table.Column<long>(type: "bigint", nullable: true),
                keyword_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_searched_keyword_counts", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "searched_keyword_users",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                recent_search_id = table.Column<long>(type: "bigint", nullable: true),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_searched_keyword_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "SearchedProducts",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RecentSearchId = table.Column<long>(type: "bigint", nullable: true),
                ProductId = table.Column<long>(type: "bigint", nullable: true),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SearchedProducts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "social_medias",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                link = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_social_medias", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "soft_credentials",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                key = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                value = table.Column<string>(type: "text", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_soft_credentials", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "tags",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                tag = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tags", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "time_slots",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                start_time = table.Column<TimeOnly>(type: "time", nullable: true),
                end_time = table.Column<TimeOnly>(type: "time", nullable: true),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                date = table.Column<DateOnly>(type: "date", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_time_slots", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "track_deliverymen",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<long>(type: "bigint", nullable: true),
                delivery_man_id = table.Column<long>(type: "bigint", nullable: true),
                longitude = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                latitude = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_track_deliverymen", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "translations",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                translationable_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                translationable_id = table.Column<long>(type: "bigint", nullable: false),
                locale = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                key = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_translations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                f_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                l_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                image = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                is_phone_verified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                email_verified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                password = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                remember_token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                email_verification_token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                phone = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                is_block = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                cm_firebase_token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                temporary_token = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                login_medium = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "general"),
                loyalty_point = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                wallet_balance = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                referral_code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                referred_by = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                login_hit_count = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                is_temp_blocked = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                temp_block_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                language_code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValue: "uz"),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "visited_products",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                product_id = table.Column<long>(type: "bigint", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_visited_products", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "wallet_bonuses",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                bonus_type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                bonus_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                minimum_add_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                maximum_bonus_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0.00m),
                start_date = table.Column<DateOnly>(type: "date", nullable: true),
                end_date = table.Column<DateOnly>(type: "date", nullable: true),
                status = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_wallet_bonuses", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "wallet_transactions",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: true),
                transaction_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                credit = table.Column<decimal>(type: "numeric(24,2)", nullable: false, defaultValue: 0.00m),
                debit = table.Column<decimal>(type: "numeric(24,2)", nullable: false, defaultValue: 0.00m),
                balance = table.Column<decimal>(type: "numeric(24,2)", nullable: false, defaultValue: 0.00m),
                transaction_type = table.Column<string>(type: "character varying(191)", maxLength: 191, nullable: true),
                reference = table.Column<string>(type: "character varying(191)", maxLength: 191, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_wallet_transactions", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "weight_settings",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                branch_id = table.Column<long>(type: "bigint", nullable: false),
                key = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                value = table.Column<string>(type: "text", nullable: true),
                type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_weight_settings", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "wishlists",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<long>(type: "bigint", nullable: false),
                product_id = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_wishlists", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_admins_email",
            table: "admins",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_business_settings_key",
            table: "business_settings",
            column: "key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_coupons_code",
            table: "coupons",
            column: "code");

        migrationBuilder.CreateIndex(
            name: "IX_currencies_currency_code",
            table: "currencies",
            column: "currency_code");

        migrationBuilder.CreateIndex(
            name: "IX_customer_addresses_user_id",
            table: "customer_addresses",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_d_m_reviews_delivery_man_id",
            table: "d_m_reviews",
            column: "delivery_man_id");

        migrationBuilder.CreateIndex(
            name: "IX_d_m_reviews_order_id",
            table: "d_m_reviews",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_dc_conversations_order_id",
            table: "dc_conversations",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_delivery_charge_by_areas_branch_id",
            table: "delivery_charge_by_areas",
            column: "branch_id");

        migrationBuilder.CreateIndex(
            name: "IX_delivery_charge_setups_branch_id",
            table: "delivery_charge_setups",
            column: "branch_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_delivery_histories_deliveryman_id",
            table: "delivery_histories",
            column: "deliveryman_id");

        migrationBuilder.CreateIndex(
            name: "IX_delivery_histories_order_id",
            table: "delivery_histories",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_delivery_men_phone",
            table: "delivery_men",
            column: "phone",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_email_verifications_email",
            table: "email_verifications",
            column: "email");

        migrationBuilder.CreateIndex(
            name: "IX_favorite_products_user_id_product_id",
            table: "favorite_products",
            columns: new[] { "user_id", "product_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_flash_deal_products_flash_deal_id",
            table: "flash_deal_products",
            column: "flash_deal_id");

        migrationBuilder.CreateIndex(
            name: "IX_flash_deal_products_product_id",
            table: "flash_deal_products",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_login_setups_key",
            table: "login_setups",
            column: "key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_loyalty_transactions_transaction_id",
            table: "loyalty_transactions",
            column: "transaction_id");

        migrationBuilder.CreateIndex(
            name: "IX_loyalty_transactions_user_id",
            table: "loyalty_transactions",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_messages_conversation_id",
            table: "messages",
            column: "conversation_id");

        migrationBuilder.CreateIndex(
            name: "IX_newsletters_email",
            table: "newsletters",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_oauth_access_tokens_user_id",
            table: "oauth_access_tokens",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_oauth_auth_codes_user_id",
            table: "oauth_auth_codes",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_oauth_clients_user_id",
            table: "oauth_clients",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_oauth_refresh_tokens_access_token_id",
            table: "oauth_refresh_tokens",
            column: "access_token_id");

        migrationBuilder.CreateIndex(
            name: "IX_offline_payments_order_id",
            table: "offline_payments",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_order_areas_order_id",
            table: "order_areas",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_order_change_amounts_order_id",
            table: "order_change_amounts",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_order_delivery_histories_delivery_man_id",
            table: "order_delivery_histories",
            column: "delivery_man_id");

        migrationBuilder.CreateIndex(
            name: "IX_order_delivery_histories_order_id",
            table: "order_delivery_histories",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_order_details_order_id",
            table: "order_details",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_order_details_product_id",
            table: "order_details",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_order_images_order_id",
            table: "order_images",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_order_partial_payments_order_id",
            table: "order_partial_payments",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_orders_branch_id",
            table: "orders",
            column: "branch_id");

        migrationBuilder.CreateIndex(
            name: "IX_orders_delivery_man_id",
            table: "orders",
            column: "delivery_man_id");

        migrationBuilder.CreateIndex(
            name: "IX_orders_order_status",
            table: "orders",
            column: "order_status");

        migrationBuilder.CreateIndex(
            name: "IX_orders_user_id",
            table: "orders",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_password_resets_token",
            table: "password_resets",
            column: "token");

        migrationBuilder.CreateIndex(
            name: "IX_payment_requests_payer_id",
            table: "payment_requests",
            column: "payer_id");

        migrationBuilder.CreateIndex(
            name: "IX_payment_requests_transaction_id",
            table: "payment_requests",
            column: "transaction_id");

        migrationBuilder.CreateIndex(
            name: "IX_phone_verifications_phone",
            table: "phone_verifications",
            column: "phone");

        migrationBuilder.CreateIndex(
            name: "IX_product_searched_by_user_product_id",
            table: "product_searched_by_user",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_product_searched_by_user_user_id",
            table: "product_searched_by_user",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_product_tag_product_id_tag_id",
            table: "product_tag",
            columns: new[] { "product_id", "tag_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_product_tag_tag_id",
            table: "product_tag",
            column: "tag_id");

        migrationBuilder.CreateIndex(
            name: "IX_products_name",
            table: "products",
            column: "name");

        migrationBuilder.CreateIndex(
            name: "IX_products_status",
            table: "products",
            column: "status");

        migrationBuilder.CreateIndex(
            name: "IX_recent_searches_keyword",
            table: "recent_searches",
            column: "keyword");

        migrationBuilder.CreateIndex(
            name: "IX_register_devices_unique_identifier",
            table: "register_devices",
            column: "unique_identifier");

        migrationBuilder.CreateIndex(
            name: "IX_register_devices_user_id",
            table: "register_devices",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_reviews_order_id",
            table: "reviews",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_reviews_product_id",
            table: "reviews",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_reviews_user_id",
            table: "reviews",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_searched_categories_category_id",
            table: "searched_categories",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "IX_searched_categories_recent_search_id",
            table: "searched_categories",
            column: "recent_search_id");

        migrationBuilder.CreateIndex(
            name: "IX_searched_categories_user_id",
            table: "searched_categories",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_searched_data_attribute_id",
            table: "searched_data",
            column: "attribute_id");

        migrationBuilder.CreateIndex(
            name: "IX_searched_data_category_id",
            table: "searched_data",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "IX_searched_data_user_id",
            table: "searched_data",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_searched_keyword_counts_recent_search_id",
            table: "searched_keyword_counts",
            column: "recent_search_id");

        migrationBuilder.CreateIndex(
            name: "IX_searched_keyword_users_recent_search_id",
            table: "searched_keyword_users",
            column: "recent_search_id");

        migrationBuilder.CreateIndex(
            name: "IX_searched_keyword_users_user_id",
            table: "searched_keyword_users",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_soft_credentials_key",
            table: "soft_credentials",
            column: "key");

        migrationBuilder.CreateIndex(
            name: "IX_tags_tag",
            table: "tags",
            column: "tag");

        migrationBuilder.CreateIndex(
            name: "IX_track_deliverymen_delivery_man_id",
            table: "track_deliverymen",
            column: "delivery_man_id");

        migrationBuilder.CreateIndex(
            name: "IX_track_deliverymen_order_id",
            table: "track_deliverymen",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_translations_translationable_type_translationable_id_locale~",
            table: "translations",
            columns: new[] { "translationable_type", "translationable_id", "locale", "key" });

        migrationBuilder.CreateIndex(
            name: "IX_users_email",
            table: "users",
            column: "email");

        migrationBuilder.CreateIndex(
            name: "IX_users_phone",
            table: "users",
            column: "phone");

        migrationBuilder.CreateIndex(
            name: "IX_users_referral_code",
            table: "users",
            column: "referral_code");

        migrationBuilder.CreateIndex(
            name: "IX_visited_products_product_id",
            table: "visited_products",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_visited_products_user_id",
            table: "visited_products",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_wallet_transactions_transaction_id",
            table: "wallet_transactions",
            column: "transaction_id");

        migrationBuilder.CreateIndex(
            name: "IX_wallet_transactions_user_id",
            table: "wallet_transactions",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_weight_settings_branch_id",
            table: "weight_settings",
            column: "branch_id");

        migrationBuilder.CreateIndex(
            name: "IX_weight_settings_key",
            table: "weight_settings",
            column: "key");

        migrationBuilder.CreateIndex(
            name: "IX_wishlists_product_id",
            table: "wishlists",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_wishlists_user_id_product_id",
            table: "wishlists",
            columns: new[] { "user_id", "product_id" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "addon_settings");

        migrationBuilder.DropTable(
            name: "admin_roles");

        migrationBuilder.DropTable(
            name: "admins");

        migrationBuilder.DropTable(
            name: "ai_settings");

        migrationBuilder.DropTable(
            name: "attributes");

        migrationBuilder.DropTable(
            name: "banners");

        migrationBuilder.DropTable(
            name: "branches");

        migrationBuilder.DropTable(
            name: "business_settings");

        migrationBuilder.DropTable(
            name: "categories");

        migrationBuilder.DropTable(
            name: "category_discounts");

        migrationBuilder.DropTable(
            name: "CategorySearchedByUsers");

        migrationBuilder.DropTable(
            name: "conversations");

        migrationBuilder.DropTable(
            name: "coupons");

        migrationBuilder.DropTable(
            name: "currencies");

        migrationBuilder.DropTable(
            name: "customer_addresses");

        migrationBuilder.DropTable(
            name: "d_m_reviews");

        migrationBuilder.DropTable(
            name: "dc_conversations");

        migrationBuilder.DropTable(
            name: "delivery_charge_by_areas");

        migrationBuilder.DropTable(
            name: "delivery_charge_setups");

        migrationBuilder.DropTable(
            name: "delivery_histories");

        migrationBuilder.DropTable(
            name: "delivery_men");

        migrationBuilder.DropTable(
            name: "email_verifications");

        migrationBuilder.DropTable(
            name: "failed_jobs");

        migrationBuilder.DropTable(
            name: "favorite_products");

        migrationBuilder.DropTable(
            name: "flash_deal_products");

        migrationBuilder.DropTable(
            name: "flash_deals");

        migrationBuilder.DropTable(
            name: "guest_users");

        migrationBuilder.DropTable(
            name: "login_setups");

        migrationBuilder.DropTable(
            name: "loyalty_transactions");

        migrationBuilder.DropTable(
            name: "messages");

        migrationBuilder.DropTable(
            name: "newsletters");

        migrationBuilder.DropTable(
            name: "notifications");

        migrationBuilder.DropTable(
            name: "oauth_access_tokens");

        migrationBuilder.DropTable(
            name: "oauth_auth_codes");

        migrationBuilder.DropTable(
            name: "oauth_clients");

        migrationBuilder.DropTable(
            name: "oauth_refresh_tokens");

        migrationBuilder.DropTable(
            name: "OauthPersonalAccessClients");

        migrationBuilder.DropTable(
            name: "offline_payment_methods");

        migrationBuilder.DropTable(
            name: "offline_payments");

        migrationBuilder.DropTable(
            name: "order_areas");

        migrationBuilder.DropTable(
            name: "order_change_amounts");

        migrationBuilder.DropTable(
            name: "order_delivery_histories");

        migrationBuilder.DropTable(
            name: "order_details");

        migrationBuilder.DropTable(
            name: "order_images");

        migrationBuilder.DropTable(
            name: "order_partial_payments");

        migrationBuilder.DropTable(
            name: "orders");

        migrationBuilder.DropTable(
            name: "password_resets");

        migrationBuilder.DropTable(
            name: "payment_requests");

        migrationBuilder.DropTable(
            name: "phone_verifications");

        migrationBuilder.DropTable(
            name: "product_searched_by_user");

        migrationBuilder.DropTable(
            name: "product_tag");

        migrationBuilder.DropTable(
            name: "products");

        migrationBuilder.DropTable(
            name: "recent_searches");

        migrationBuilder.DropTable(
            name: "register_devices");

        migrationBuilder.DropTable(
            name: "reviews");

        migrationBuilder.DropTable(
            name: "searched_categories");

        migrationBuilder.DropTable(
            name: "searched_data");

        migrationBuilder.DropTable(
            name: "searched_keyword_counts");

        migrationBuilder.DropTable(
            name: "searched_keyword_users");

        migrationBuilder.DropTable(
            name: "SearchedProducts");

        migrationBuilder.DropTable(
            name: "social_medias");

        migrationBuilder.DropTable(
            name: "soft_credentials");

        migrationBuilder.DropTable(
            name: "tags");

        migrationBuilder.DropTable(
            name: "time_slots");

        migrationBuilder.DropTable(
            name: "track_deliverymen");

        migrationBuilder.DropTable(
            name: "translations");

        migrationBuilder.DropTable(
            name: "users");

        migrationBuilder.DropTable(
            name: "visited_products");

        migrationBuilder.DropTable(
            name: "wallet_bonuses");

        migrationBuilder.DropTable(
            name: "wallet_transactions");

        migrationBuilder.DropTable(
            name: "weight_settings");

        migrationBuilder.DropTable(
            name: "wishlists");
    }
}
