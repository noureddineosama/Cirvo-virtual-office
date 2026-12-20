using System;
using Cirvo.Infrastructure.Idempotency;
using Cirvo.Infrastructure.Persistence.Context;
using Cirvo.Infrastructure.Persistence.Converters;
using Cirvo.Infrastructure.Persistence.Entities;
using Cirvo.Infrastructure.Persistence.Factories;
using Cirvo.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cirvo.Infrastructure.Persistence.Migrations.App;

/// <inheritdoc />
public partial class _20261219171300_InitialSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "app");

        migrationBuilder.CreateTable(
            name: "attendance_policies",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                version = table.Column<int>(type: "integer", nullable: false),
                effective_from = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                time_zone_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                grace_minutes = table.Column<int>(type: "integer", nullable: false),
                heartbeat_seconds = table.Column<int>(type: "integer", nullable: false),
                min_attendance_percent = table.Column<int>(type: "integer", nullable: false),
                verification_window_minutes = table.Column<int>(type: "integer", nullable: false),
                disconnect_grace_seconds = table.Column<int>(type: "integer", nullable: false),
                early_join_window_minutes = table.Column<int>(type: "integer", nullable: false),
                track_idle = table.Column<bool>(type: "boolean", nullable: false),
                allow_breaks = table.Column<bool>(type: "boolean", nullable: false),
                lateness_alerts_for_mentors = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_attendance_policies", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "contact_leads",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                organization = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                phone_e164 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                team_size_band = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                message = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_contact_leads", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "guest_minute_usages",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                period_month = table.Column<DateOnly>(type: "date", nullable: false),
                minutes = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_guest_minute_usages", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "help_articles",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                category = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                body = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                language = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                read_count = table.Column<int>(type: "integer", nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_help_articles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "organizations",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                time_zone_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                language = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                week_starts_on = table.Column<int>(type: "integer", nullable: false),
                country_code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                student_count_band = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                approved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                approved_by = table.Column<Guid>(type: "uuid", nullable: true),
                trial_ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                suspended_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                suspension_reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                settings_json = table.Column<string>(type: "jsonb", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_organizations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "payment_methods",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                provider = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                provider_payment_method_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                brand = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                last4 = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                exp_month = table.Column<int>(type: "integer", nullable: true),
                exp_year = table.Column<int>(type: "integer", nullable: true),
                is_default = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_payment_methods", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "permissions",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_permissions", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "ping_records",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                message = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_ping_records", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "plans",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                price_per_seat_minor = table.Column<long>(type: "bigint", nullable: false),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                yearly_free_months = table.Column<int>(type: "integer", nullable: false),
                trial_days = table.Column<int>(type: "integer", nullable: false),
                is_public = table.Column<bool>(type: "boolean", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_plans", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "platform_settings",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                key = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                value = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_platform_settings", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "report_schedules",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                frequency = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                day_of_week = table.Column<int>(type: "integer", nullable: true),
                send_at_local_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                recipients_json = table.Column<string>(type: "jsonb", nullable: false),
                enabled = table.Column<bool>(type: "boolean", nullable: false),
                last_run_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_report_schedules", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "roles",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                is_platform_scope = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_roles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "teams",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                archived_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_teams", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "tenant_feature_flags",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                key = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                enabled = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tenant_feature_flags", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "usage_meters",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                key = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                period_start = table.Column<DateOnly>(type: "date", nullable: false),
                used = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                limit_value = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_usage_meters", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "users",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                phone_e164 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                full_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                password_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                phone_verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                preferred_language = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                terms_version = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                privacy_version = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                terms_accepted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                terms_accepted_ip = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                password_changed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                locked_until = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "sales_leads",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                organization_id = table.Column<Guid>(type: "uuid", nullable: true),
                contact_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                phone_e164 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_sales_leads", x => x.id);
                table.ForeignKey(
                    name: "fk_sales_leads_organizations_organization_id",
                    column: x => x.organization_id,
                    principalSchema: "app",
                    principalTable: "organizations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "webhook_events",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                provider = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                external_event_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                event_type = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                organization_id = table.Column<Guid>(type: "uuid", nullable: true),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                payload_json = table.Column<string>(type: "jsonb", nullable: false),
                received_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                processed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                attempts = table.Column<int>(type: "integer", nullable: false),
                last_error = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_webhook_events", x => x.id);
                table.ForeignKey(
                    name: "fk_webhook_events_organizations_organization_id",
                    column: x => x.organization_id,
                    principalSchema: "app",
                    principalTable: "organizations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "plan_features",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                feature_key = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                limit_value = table.Column<long>(type: "bigint", nullable: true),
                enabled = table.Column<bool>(type: "boolean", nullable: true),
                text_value = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_plan_features", x => x.id);
                table.ForeignKey(
                    name: "fk_plan_features_plans_plan_id",
                    column: x => x.plan_id,
                    principalSchema: "app",
                    principalTable: "plans",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "subscriptions",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                interval = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                seats = table.Column<int>(type: "integer", nullable: false),
                trial_started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                trial_ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                current_period_start = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                current_period_end = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                grace_period_ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                canceled_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                provider_customer_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                provider_subscription_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_subscriptions", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_subscriptions_plans_plan_id",
                    column: x => x.plan_id,
                    principalSchema: "app",
                    principalTable: "plans",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "organization_policies",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                guest_approval = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                default_guest_role_id = table.Column<Guid>(type: "uuid", nullable: true),
                recordings_allowed = table.Column<bool>(type: "boolean", nullable: false),
                mentors_may_record = table.Column<bool>(type: "boolean", nullable: false),
                recording_consent_notice = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                daily_summary_email_enabled = table.Column<bool>(type: "boolean", nullable: false),
                session_timeout_minutes = table.Column<int>(type: "integer", nullable: false),
                recording_retention_days = table.Column<int>(type: "integer", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_organization_policies", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_organization_policies_roles_default_guest_role_id",
                    column: x => x.default_guest_role_id,
                    principalSchema: "app",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "role_permissions",
            schema: "app",
            columns: table => new
            {
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                permission_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_role_permissions", x => new { x.role_id, x.permission_id });
                table.ForeignKey(
                    name: "fk_role_permissions_permissions_permission_id",
                    column: x => x.permission_id,
                    principalSchema: "app",
                    principalTable: "permissions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_role_permissions_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "app",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "channels",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                team_id = table.Column<Guid>(type: "uuid", nullable: true),
                archived_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_channels", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_channels_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "daily_attendance_summaries",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                date = table.Column<DateOnly>(type: "date", nullable: false),
                team_id = table.Column<Guid>(type: "uuid", nullable: true),
                expected = table.Column<int>(type: "integer", nullable: false),
                present = table.Column<int>(type: "integer", nullable: false),
                on_time = table.Column<int>(type: "integer", nullable: false),
                late = table.Column<int>(type: "integer", nullable: false),
                absent = table.Column<int>(type: "integer", nullable: false),
                excused = table.Column<int>(type: "integer", nullable: false),
                pending_review = table.Column<int>(type: "integer", nullable: false),
                connected_seconds = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_daily_attendance_summaries", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_daily_attendance_summaries_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "holidays",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                date = table.Column<DateOnly>(type: "date", nullable: false),
                team_id = table.Column<Guid>(type: "uuid", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_holidays", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_holidays_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "audit_logs",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                action = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                actor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                target_type = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                target_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                before_json = table.Column<string>(type: "jsonb", nullable: true),
                after_json = table.Column<string>(type: "jsonb", nullable: true),
                ip_address = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                correlation_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                is_platform_access = table.Column<bool>(type: "boolean", nullable: false),
                occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_audit_logs", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_audit_logs_users_actor_user_id",
                    column: x => x.actor_user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "company_registration_requests",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                company_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                applicant_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                phone_e164 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                password_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                student_count_band = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                terms_version = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                terms_accepted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                rejection_reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                applicant_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                organization_id = table.Column<Guid>(type: "uuid", nullable: true),
                reviewed_by = table.Column<Guid>(type: "uuid", nullable: true),
                reviewed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_company_registration_requests", x => x.id);
                table.ForeignKey(
                    name: "fk_company_registration_requests_organizations_organization_id",
                    column: x => x.organization_id,
                    principalSchema: "app",
                    principalTable: "organizations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_company_registration_requests_users_applicant_user_id",
                    column: x => x.applicant_user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "devices",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: true),
                fingerprint_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                label = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                first_seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                last_seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_devices", x => x.id);
                table.ForeignKey(
                    name: "fk_devices_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "notification_preferences",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                in_app = table.Column<bool>(type: "boolean", nullable: false),
                sms = table.Column<bool>(type: "boolean", nullable: false),
                email = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_notification_preferences", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_notification_preferences_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "notifications",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                recipient_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                body = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
                data_json = table.Column<string>(type: "jsonb", nullable: true),
                read_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_notifications", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_notifications_users_recipient_user_id",
                    column: x => x.recipient_user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "organization_members",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                invited_by_member_id = table.Column<Guid>(type: "uuid", nullable: true),
                joined_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                suspended_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                removed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_organization_members", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_organization_members_organization_members_tenant_id_invited",
                    columns: x => new { x.tenant_id, x.invited_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_organization_members_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "app",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_organization_members_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "support_access_grants",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                staff_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                organization_id = table.Column<Guid>(type: "uuid", nullable: false),
                reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_support_access_grants", x => x.id);
                table.ForeignKey(
                    name: "fk_support_access_grants_organizations_organization_id",
                    column: x => x.organization_id,
                    principalSchema: "app",
                    principalTable: "organizations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_support_access_grants_users_staff_user_id",
                    column: x => x.staff_user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "totp_credentials",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                secret_encrypted = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                confirmed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_used_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_totp_credentials", x => x.id);
                table.ForeignKey(
                    name: "fk_totp_credentials_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "invoices",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                subscription_id = table.Column<Guid>(type: "uuid", nullable: false),
                number = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                period_start = table.Column<DateOnly>(type: "date", nullable: false),
                period_end = table.Column<DateOnly>(type: "date", nullable: false),
                amount_minor = table.Column<long>(type: "bigint", nullable: false),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                pdf_object_key = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                provider_invoice_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                issued_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                paid_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_invoices", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_invoices_subscriptions_tenant_id_subscription_id",
                    columns: x => new { x.tenant_id, x.subscription_id },
                    principalSchema: "app",
                    principalTable: "subscriptions",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "login_attempts",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                phone_e164 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                device_id = table.Column<Guid>(type: "uuid", nullable: true),
                ip_address = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                succeeded = table.Column<bool>(type: "boolean", nullable: false),
                failure_reason = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_login_attempts", x => x.id);
                table.ForeignKey(
                    name: "fk_login_attempts_devices_device_id",
                    column: x => x.device_id,
                    principalSchema: "app",
                    principalTable: "devices",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "otp_challenges",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: true),
                phone_e164 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                purpose = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                code_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                attempt_count = table.Column<int>(type: "integer", nullable: false),
                max_attempts = table.Column<int>(type: "integer", nullable: false),
                device_id = table.Column<Guid>(type: "uuid", nullable: true),
                ip_address = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_otp_challenges", x => x.id);
                table.ForeignKey(
                    name: "fk_otp_challenges_devices_device_id",
                    column: x => x.device_id,
                    principalSchema: "app",
                    principalTable: "devices",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_otp_challenges_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "user_sessions",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                organization_id = table.Column<Guid>(type: "uuid", nullable: true),
                device_id = table.Column<Guid>(type: "uuid", nullable: true),
                user_agent = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                ip_address = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                last_seen_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                revoked_reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                revoked_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_sessions", x => x.id);
                table.ForeignKey(
                    name: "fk_user_sessions_devices_device_id",
                    column: x => x.device_id,
                    principalSchema: "app",
                    principalTable: "devices",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_user_sessions_organizations_organization_id",
                    column: x => x.organization_id,
                    principalSchema: "app",
                    principalTable: "organizations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_user_sessions_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "notification_deliveries",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                notification_id = table.Column<Guid>(type: "uuid", nullable: true),
                channel = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                destination = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                template_key = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                provider = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                provider_message_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                cost_minor = table.Column<long>(type: "bigint", nullable: false),
                cost_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                attempt_count = table.Column<int>(type: "integer", nullable: false),
                error_code = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_notification_deliveries", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_notification_deliveries_notifications_tenant_id_notificatio",
                    columns: x => new { x.tenant_id, x.notification_id },
                    principalSchema: "app",
                    principalTable: "notifications",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "absences",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                member_id = table.Column<Guid>(type: "uuid", nullable: false),
                from_date = table.Column<DateOnly>(type: "date", nullable: false),
                to_date = table.Column<DateOnly>(type: "date", nullable: false),
                reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                decided_by_member_id = table.Column<Guid>(type: "uuid", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_absences", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_absences_organization_members_tenant_id_decided_by_member_id",
                    columns: x => new { x.tenant_id, x.decided_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_absences_organization_members_tenant_id_member_id",
                    columns: x => new { x.tenant_id, x.member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "channel_members",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                member_id = table.Column<Guid>(type: "uuid", nullable: false),
                last_read_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_channel_members", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_channel_members_channels_tenant_id_channel_id",
                    columns: x => new { x.tenant_id, x.channel_id },
                    principalSchema: "app",
                    principalTable: "channels",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_channel_members_organization_members_tenant_id_member_id",
                    columns: x => new { x.tenant_id, x.member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "drive_connections",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                account_email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                folder_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                folder_path = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                refresh_token_encrypted = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                scopes = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                connected_by_member_id = table.Column<Guid>(type: "uuid", nullable: true),
                connected_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_checked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                error_code = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_drive_connections", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_drive_connections_organization_members_tenant_id_connected_",
                    columns: x => new { x.tenant_id, x.connected_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "export_jobs",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                requested_by_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                parameters_json = table.Column<string>(type: "jsonb", nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                object_key = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                row_count = table.Column<int>(type: "integer", nullable: true),
                completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                error_code = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_export_jobs", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_export_jobs_organization_members_tenant_id_requested_by_mem",
                    columns: x => new { x.tenant_id, x.requested_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "invitation_batches",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                created_by_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                team_id = table.Column<Guid>(type: "uuid", nullable: true),
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                total_count = table.Column<int>(type: "integer", nullable: false),
                accepted_count = table.Column<int>(type: "integer", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_invitation_batches", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_invitation_batches_organization_members_tenant_id_created_b",
                    columns: x => new { x.tenant_id, x.created_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_invitation_batches_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "app",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_invitation_batches_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "member_period_summaries",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                member_id = table.Column<Guid>(type: "uuid", nullable: false),
                period = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                period_start = table.Column<DateOnly>(type: "date", nullable: false),
                sessions_scheduled = table.Column<int>(type: "integer", nullable: false),
                sessions_attended = table.Column<int>(type: "integer", nullable: false),
                punctuality_percent = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                average_lateness_minutes = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                scheduled_seconds = table.Column<long>(type: "bigint", nullable: false),
                connected_seconds = table.Column<long>(type: "bigint", nullable: false),
                left_early_count = table.Column<int>(type: "integer", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_member_period_summaries", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_member_period_summaries_organization_members_tenant_id_memb",
                    columns: x => new { x.tenant_id, x.member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "mentor_assignments",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                team_id = table.Column<Guid>(type: "uuid", nullable: false),
                mentor_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                assigned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                unassigned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_mentor_assignments", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_mentor_assignments_organization_members_tenant_id_mentor_me",
                    columns: x => new { x.tenant_id, x.mentor_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_mentor_assignments_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "messages",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                channel_id = table.Column<Guid>(type: "uuid", nullable: false),
                sender_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                body = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                edited_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_messages", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_messages_channels_tenant_id_channel_id",
                    columns: x => new { x.tenant_id, x.channel_id },
                    principalSchema: "app",
                    principalTable: "channels",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_messages_organization_members_tenant_id_sender_member_id",
                    columns: x => new { x.tenant_id, x.sender_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "student_standings",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                member_id = table.Column<Guid>(type: "uuid", nullable: false),
                team_id = table.Column<Guid>(type: "uuid", nullable: true),
                period = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                period_start = table.Column<DateOnly>(type: "date", nullable: false),
                standing = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                attendance_percent = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                computed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_student_standings", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_student_standings_organization_members_tenant_id_member_id",
                    columns: x => new { x.tenant_id, x.member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_student_standings_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "team_members",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                team_id = table.Column<Guid>(type: "uuid", nullable: false),
                member_id = table.Column<Guid>(type: "uuid", nullable: false),
                joined_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                left_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_team_members", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_team_members_organization_members_tenant_id_member_id",
                    columns: x => new { x.tenant_id, x.member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_team_members_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "refresh_tokens",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                session_id = table.Column<Guid>(type: "uuid", nullable: false),
                family_id = table.Column<Guid>(type: "uuid", nullable: false),
                token_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                used_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                replaced_by_token_id = table.Column<Guid>(type: "uuid", nullable: true),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_refresh_tokens", x => x.id);
                table.ForeignKey(
                    name: "fk_refresh_tokens_user_session_session_id",
                    column: x => x.session_id,
                    principalSchema: "app",
                    principalTable: "user_sessions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "invitations",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                batch_id = table.Column<Guid>(type: "uuid", nullable: true),
                phone_e164 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                team_id = table.Column<Guid>(type: "uuid", nullable: true),
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                token_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                invited_by_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                last_sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                resend_count = table.Column<int>(type: "integer", nullable: false),
                accepted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                accepted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_invitations", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_invitations_invitation_batches_tenant_id_batch_id",
                    columns: x => new { x.tenant_id, x.batch_id },
                    principalSchema: "app",
                    principalTable: "invitation_batches",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_invitations_organization_members_tenant_id_invited_by_membe",
                    columns: x => new { x.tenant_id, x.invited_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_invitations_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "app",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_invitations_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_invitations_users_accepted_by_user_id",
                    column: x => x.accepted_by_user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "access_link_usages",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                link_id = table.Column<Guid>(type: "uuid", nullable: false),
                guest_identity_id = table.Column<Guid>(type: "uuid", nullable: true),
                user_id = table.Column<Guid>(type: "uuid", nullable: true),
                ip_address = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                user_agent = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                outcome = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                used_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_access_link_usages", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_access_link_usages_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "access_links",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                token_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                workspace_id = table.Column<Guid>(type: "uuid", nullable: true),
                room_id = table.Column<Guid>(type: "uuid", nullable: true),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                max_uses = table.Column<int>(type: "integer", nullable: true),
                use_count = table.Column<int>(type: "integer", nullable: false),
                host_approval_required = table.Column<bool>(type: "boolean", nullable: false),
                allow_microphone = table.Column<bool>(type: "boolean", nullable: false),
                allow_camera = table.Column<bool>(type: "boolean", nullable: false),
                allow_screen_share = table.Column<bool>(type: "boolean", nullable: false),
                allow_chat = table.Column<bool>(type: "boolean", nullable: false),
                bound_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                bound_phone_e164 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                created_by_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                used_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                revoked_by_member_id = table.Column<Guid>(type: "uuid", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_access_links", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_access_links_organization_members_tenant_id_created_by_memb",
                    columns: x => new { x.tenant_id, x.created_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_access_links_organization_members_tenant_id_revoked_by_memb",
                    columns: x => new { x.tenant_id, x.revoked_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_access_links_users_bound_user_id",
                    column: x => x.bound_user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "guest_identities",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                access_link_id = table.Column<Guid>(type: "uuid", nullable: false),
                display_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_guest_identities", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_guest_identities_access_links_tenant_id_access_link_id",
                    columns: x => new { x.tenant_id, x.access_link_id },
                    principalSchema: "app",
                    principalTable: "access_links",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "attendance_adjustments",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                attendance_session_id = table.Column<Guid>(type: "uuid", nullable: false),
                previous_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                new_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                adjusted_by_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                correction_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                before_json = table.Column<string>(type: "jsonb", nullable: false),
                after_json = table.Column<string>(type: "jsonb", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_attendance_adjustments", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_attendance_adjustments_organization_members_tenant_id_adjus",
                    columns: x => new { x.tenant_id, x.adjusted_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "attendance_events",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                scheduled_session_id = table.Column<Guid>(type: "uuid", nullable: false),
                member_id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                client_reported_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                connection_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                source = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                payload_json = table.Column<string>(type: "jsonb", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_attendance_events", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_attendance_events_organization_members_tenant_id_member_id",
                    columns: x => new { x.tenant_id, x.member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "attendance_sessions",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                scheduled_session_id = table.Column<Guid>(type: "uuid", nullable: false),
                member_id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                first_verified_join_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_left_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                raw_lateness_seconds = table.Column<int>(type: "integer", nullable: false),
                counted_lateness_seconds = table.Column<int>(type: "integer", nullable: false),
                connected_seconds = table.Column<int>(type: "integer", nullable: false),
                disconnected_seconds = table.Column<int>(type: "integer", nullable: false),
                break_seconds = table.Column<int>(type: "integer", nullable: false),
                idle_seconds = table.Column<int>(type: "integer", nullable: false),
                audio_seconds = table.Column<int>(type: "integer", nullable: false),
                video_seconds = table.Column<int>(type: "integer", nullable: false),
                disconnect_count = table.Column<int>(type: "integer", nullable: false),
                left_early_seconds = table.Column<int>(type: "integer", nullable: false),
                is_final = table.Column<bool>(type: "boolean", nullable: false),
                finalizes_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                finalized_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_attendance_sessions", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_attendance_sessions_organization_members_tenant_id_member_id",
                    columns: x => new { x.tenant_id, x.member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "connection_intervals",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                attendance_session_id = table.Column<Guid>(type: "uuid", nullable: false),
                kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ended_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                connection_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_connection_intervals", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_connection_intervals_attendance_sessions_tenant_id_attendan",
                    columns: x => new { x.tenant_id, x.attendance_session_id },
                    principalSchema: "app",
                    principalTable: "attendance_sessions",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "correction_requests",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                attendance_session_id = table.Column<Guid>(type: "uuid", nullable: false),
                requester_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                current_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                requested_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                state = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                reviewed_by_member_id = table.Column<Guid>(type: "uuid", nullable: true),
                reviewed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                review_note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_correction_requests", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_correction_requests_attendance_sessions_tenant_id_attendanc",
                    columns: x => new { x.tenant_id, x.attendance_session_id },
                    principalSchema: "app",
                    principalTable: "attendance_sessions",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_correction_requests_organization_members_tenant_id_requeste",
                    columns: x => new { x.tenant_id, x.requester_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_correction_requests_organization_members_tenant_id_reviewed",
                    columns: x => new { x.tenant_id, x.reviewed_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "guest_join_requests",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                link_id = table.Column<Guid>(type: "uuid", nullable: false),
                guest_identity_id = table.Column<Guid>(type: "uuid", nullable: false),
                room_id = table.Column<Guid>(type: "uuid", nullable: true),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                requested_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                decided_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                decided_by_member_id = table.Column<Guid>(type: "uuid", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_guest_join_requests", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_guest_join_requests_access_links_tenant_id_link_id",
                    columns: x => new { x.tenant_id, x.link_id },
                    principalSchema: "app",
                    principalTable: "access_links",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_guest_join_requests_guest_identities_tenant_id_guest_identi",
                    columns: x => new { x.tenant_id, x.guest_identity_id },
                    principalSchema: "app",
                    principalTable: "guest_identities",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_guest_join_requests_organization_members_tenant_id_decided_",
                    columns: x => new { x.tenant_id, x.decided_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "map_versions",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                workspace_id = table.Column<Guid>(type: "uuid", nullable: false),
                version_number = table.Column<int>(type: "integer", nullable: false),
                schema_version = table.Column<int>(type: "integer", nullable: false),
                grid_width = table.Column<int>(type: "integer", nullable: false),
                grid_height = table.Column<int>(type: "integer", nullable: false),
                data_json = table.Column<string>(type: "jsonb", nullable: false),
                published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                published_by_member_id = table.Column<Guid>(type: "uuid", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_map_versions", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_map_versions_organization_members_tenant_id_published_by_me",
                    columns: x => new { x.tenant_id, x.published_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "workspaces",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_default = table.Column<bool>(type: "boolean", nullable: false),
                current_map_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                archived_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_workspaces", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_workspaces_map_versions_tenant_id_current_map_version_id",
                    columns: x => new { x.tenant_id, x.current_map_version_id },
                    principalSchema: "app",
                    principalTable: "map_versions",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "rooms",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                workspace_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                capacity = table.Column<int>(type: "integer", nullable: true),
                boundary_json = table.Column<string>(type: "jsonb", nullable: false),
                sort_order = table.Column<int>(type: "integer", nullable: false),
                archived_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_rooms", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_rooms_workspaces_tenant_id_workspace_id",
                    columns: x => new { x.tenant_id, x.workspace_id },
                    principalSchema: "app",
                    principalTable: "workspaces",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "room_access_rules",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                room_id = table.Column<Guid>(type: "uuid", nullable: false),
                visibility = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                guests_allowed = table.Column<bool>(type: "boolean", nullable: false),
                allow_microphone = table.Column<bool>(type: "boolean", nullable: false),
                allow_camera = table.Column<bool>(type: "boolean", nullable: false),
                allow_screen_share = table.Column<bool>(type: "boolean", nullable: false),
                recording_allowed = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_room_access_rules", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_room_access_rules_rooms_tenant_id_room_id",
                    columns: x => new { x.tenant_id, x.room_id },
                    principalSchema: "app",
                    principalTable: "rooms",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "recording_access_logs",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                recording_id = table.Column<Guid>(type: "uuid", nullable: false),
                member_id = table.Column<Guid>(type: "uuid", nullable: false),
                action = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                ip_address = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                accessed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_recording_access_logs", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_recording_access_logs_organization_members_tenant_id_member",
                    columns: x => new { x.tenant_id, x.member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "recording_consents",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                recording_id = table.Column<Guid>(type: "uuid", nullable: false),
                member_id = table.Column<Guid>(type: "uuid", nullable: true),
                guest_identity_id = table.Column<Guid>(type: "uuid", nullable: true),
                notice_version = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                consented_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ip_address = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_recording_consents", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_recording_consents_guest_identities_tenant_id_guest_identit",
                    columns: x => new { x.tenant_id, x.guest_identity_id },
                    principalSchema: "app",
                    principalTable: "guest_identities",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_recording_consents_organization_members_tenant_id_member_id",
                    columns: x => new { x.tenant_id, x.member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "recordings",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                scheduled_session_id = table.Column<Guid>(type: "uuid", nullable: true),
                room_id = table.Column<Guid>(type: "uuid", nullable: true),
                team_id = table.Column<Guid>(type: "uuid", nullable: true),
                started_by_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                egress_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                temp_object_key = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                file_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ended_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                duration_seconds = table.Column<int>(type: "integer", nullable: true),
                size_bytes = table.Column<long>(type: "bigint", nullable: true),
                upload_session_uri = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                upload_progress_percent = table.Column<int>(type: "integer", nullable: false),
                attempt_count = table.Column<int>(type: "integer", nullable: false),
                max_attempts = table.Column<int>(type: "integer", nullable: false),
                next_retry_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                failure_code = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                failure_message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                drive_file_id = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                drive_web_link = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                uploaded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_recordings", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_recordings_organization_members_tenant_id_started_by_member",
                    columns: x => new { x.tenant_id, x.started_by_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_recordings_rooms_tenant_id_room_id",
                    columns: x => new { x.tenant_id, x.room_id },
                    principalSchema: "app",
                    principalTable: "rooms",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_recordings_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "upload_attempts",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                recording_id = table.Column<Guid>(type: "uuid", nullable: false),
                attempt_number = table.Column<int>(type: "integer", nullable: false),
                outcome = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                http_status = table.Column<int>(type: "integer", nullable: true),
                error_code = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                finished_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_upload_attempts", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_upload_attempts_recordings_tenant_id_recording_id",
                    columns: x => new { x.tenant_id, x.recording_id },
                    principalSchema: "app",
                    principalTable: "recordings",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "schedule_rule_members",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                rule_id = table.Column<Guid>(type: "uuid", nullable: false),
                member_id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_schedule_rule_members", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_schedule_rule_members_organization_members_tenant_id_member",
                    columns: x => new { x.tenant_id, x.member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "schedule_rule_versions",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                rule_id = table.Column<Guid>(type: "uuid", nullable: false),
                version_number = table.Column<int>(type: "integer", nullable: false),
                effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                days = table.Column<int>(type: "integer", nullable: false),
                start_local_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                end_local_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                time_zone_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                grace_minutes = table.Column<int>(type: "integer", nullable: false),
                counts_toward_attendance = table.Column<bool>(type: "boolean", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_schedule_rule_versions", x => new { x.tenant_id, x.id });
            });

        migrationBuilder.CreateTable(
            name: "schedule_rules",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                audience = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                team_id = table.Column<Guid>(type: "uuid", nullable: true),
                workspace_id = table.Column<Guid>(type: "uuid", nullable: true),
                room_id = table.Column<Guid>(type: "uuid", nullable: true),
                current_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                ended_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_schedule_rules", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_schedule_rules_rooms_tenant_id_room_id",
                    columns: x => new { x.tenant_id, x.room_id },
                    principalSchema: "app",
                    principalTable: "rooms",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_schedule_rules_schedule_rule_versions_tenant_id_current_ver",
                    columns: x => new { x.tenant_id, x.current_version_id },
                    principalSchema: "app",
                    principalTable: "schedule_rule_versions",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_schedule_rules_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_schedule_rules_workspaces_tenant_id_workspace_id",
                    columns: x => new { x.tenant_id, x.workspace_id },
                    principalSchema: "app",
                    principalTable: "workspaces",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "scheduled_sessions",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                rule_id = table.Column<Guid>(type: "uuid", nullable: true),
                rule_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                kind = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                team_id = table.Column<Guid>(type: "uuid", nullable: true),
                workspace_id = table.Column<Guid>(type: "uuid", nullable: true),
                room_id = table.Column<Guid>(type: "uuid", nullable: true),
                starts_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ends_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                time_zone_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                grace_minutes = table.Column<int>(type: "integer", nullable: false),
                counts_toward_attendance = table.Column<bool>(type: "boolean", nullable: false),
                policy_snapshot_json = table.Column<string>(type: "jsonb", nullable: false),
                status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                verification_window_ends_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                finalized_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                cancelled_reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_scheduled_sessions", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_scheduled_sessions_rooms_tenant_id_room_id",
                    columns: x => new { x.tenant_id, x.room_id },
                    principalSchema: "app",
                    principalTable: "rooms",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_scheduled_sessions_schedule_rule_versions_tenant_id_rule_ve",
                    columns: x => new { x.tenant_id, x.rule_version_id },
                    principalSchema: "app",
                    principalTable: "schedule_rule_versions",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_scheduled_sessions_schedule_rules_tenant_id_rule_id",
                    columns: x => new { x.tenant_id, x.rule_id },
                    principalSchema: "app",
                    principalTable: "schedule_rules",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_scheduled_sessions_teams_tenant_id_team_id",
                    columns: x => new { x.tenant_id, x.team_id },
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_scheduled_sessions_workspaces_tenant_id_workspace_id",
                    columns: x => new { x.tenant_id, x.workspace_id },
                    principalSchema: "app",
                    principalTable: "workspaces",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "session_notes",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                session_id = table.Column<Guid>(type: "uuid", nullable: false),
                author_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                body = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_session_notes", x => new { x.tenant_id, x.id });
                table.ForeignKey(
                    name: "fk_session_notes_organization_members_tenant_id_author_member_",
                    columns: x => new { x.tenant_id, x.author_member_id },
                    principalSchema: "app",
                    principalTable: "organization_members",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_session_notes_scheduled_sessions_tenant_id_session_id",
                    columns: x => new { x.tenant_id, x.session_id },
                    principalSchema: "app",
                    principalTable: "scheduled_sessions",
                    principalColumns: new[] { "tenant_id", "id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_absences_tenant_id_decided_by_member_id",
            schema: "app",
            table: "absences",
            columns: new[] { "tenant_id", "decided_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_absences_tenant_id_member_id_from_date",
            schema: "app",
            table: "absences",
            columns: new[] { "tenant_id", "member_id", "from_date" });

        migrationBuilder.CreateIndex(
            name: "ix_access_link_usages_tenant_id_guest_identity_id",
            schema: "app",
            table: "access_link_usages",
            columns: new[] { "tenant_id", "guest_identity_id" });

        migrationBuilder.CreateIndex(
            name: "ix_access_link_usages_tenant_id_link_id_used_at",
            schema: "app",
            table: "access_link_usages",
            columns: new[] { "tenant_id", "link_id", "used_at" });

        migrationBuilder.CreateIndex(
            name: "ix_access_link_usages_user_id",
            schema: "app",
            table: "access_link_usages",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_access_links_bound_user_id",
            schema: "app",
            table: "access_links",
            column: "bound_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_access_links_tenant_id_created_by_member_id",
            schema: "app",
            table: "access_links",
            columns: new[] { "tenant_id", "created_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_access_links_tenant_id_expires_at",
            schema: "app",
            table: "access_links",
            columns: new[] { "tenant_id", "expires_at" });

        migrationBuilder.CreateIndex(
            name: "ix_access_links_tenant_id_revoked_by_member_id",
            schema: "app",
            table: "access_links",
            columns: new[] { "tenant_id", "revoked_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_access_links_tenant_id_room_id",
            schema: "app",
            table: "access_links",
            columns: new[] { "tenant_id", "room_id" });

        migrationBuilder.CreateIndex(
            name: "ix_access_links_tenant_id_workspace_id",
            schema: "app",
            table: "access_links",
            columns: new[] { "tenant_id", "workspace_id" });

        migrationBuilder.CreateIndex(
            name: "ix_access_links_token_hash",
            schema: "app",
            table: "access_links",
            column: "token_hash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_attendance_adjustments_tenant_id_adjusted_by_member_id",
            schema: "app",
            table: "attendance_adjustments",
            columns: new[] { "tenant_id", "adjusted_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_attendance_adjustments_tenant_id_attendance_session_id",
            schema: "app",
            table: "attendance_adjustments",
            columns: new[] { "tenant_id", "attendance_session_id" });

        migrationBuilder.CreateIndex(
            name: "ix_attendance_adjustments_tenant_id_correction_request_id",
            schema: "app",
            table: "attendance_adjustments",
            columns: new[] { "tenant_id", "correction_request_id" });

        migrationBuilder.CreateIndex(
            name: "ix_attendance_events_tenant_id_member_id",
            schema: "app",
            table: "attendance_events",
            columns: new[] { "tenant_id", "member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_attendance_events_tenant_id_scheduled_session_id_member_id_",
            schema: "app",
            table: "attendance_events",
            columns: new[] { "tenant_id", "scheduled_session_id", "member_id", "occurred_at" });

        migrationBuilder.CreateIndex(
            name: "ix_attendance_policies_tenant_id_version",
            schema: "app",
            table: "attendance_policies",
            columns: new[] { "tenant_id", "version" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_attendance_sessions_tenant_id_is_final_finalizes_at",
            schema: "app",
            table: "attendance_sessions",
            columns: new[] { "tenant_id", "is_final", "finalizes_at" });

        migrationBuilder.CreateIndex(
            name: "ix_attendance_sessions_tenant_id_member_id_status",
            schema: "app",
            table: "attendance_sessions",
            columns: new[] { "tenant_id", "member_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_attendance_sessions_tenant_id_scheduled_session_id_member_id",
            schema: "app",
            table: "attendance_sessions",
            columns: new[] { "tenant_id", "scheduled_session_id", "member_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_audit_logs_actor_user_id",
            schema: "app",
            table: "audit_logs",
            column: "actor_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_audit_logs_tenant_id_occurred_at",
            schema: "app",
            table: "audit_logs",
            columns: new[] { "tenant_id", "occurred_at" });

        migrationBuilder.CreateIndex(
            name: "ix_audit_logs_tenant_id_target_type_target_id",
            schema: "app",
            table: "audit_logs",
            columns: new[] { "tenant_id", "target_type", "target_id" });

        migrationBuilder.CreateIndex(
            name: "ix_channel_members_tenant_id_channel_id_member_id",
            schema: "app",
            table: "channel_members",
            columns: new[] { "tenant_id", "channel_id", "member_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_channel_members_tenant_id_member_id",
            schema: "app",
            table: "channel_members",
            columns: new[] { "tenant_id", "member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_channels_tenant_id_team_id",
            schema: "app",
            table: "channels",
            columns: new[] { "tenant_id", "team_id" });

        migrationBuilder.CreateIndex(
            name: "ix_company_registration_requests_applicant_user_id",
            schema: "app",
            table: "company_registration_requests",
            column: "applicant_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_company_registration_requests_organization_id",
            schema: "app",
            table: "company_registration_requests",
            column: "organization_id");

        migrationBuilder.CreateIndex(
            name: "ix_company_registration_requests_phone_e164_status",
            schema: "app",
            table: "company_registration_requests",
            columns: new[] { "phone_e164", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_company_registration_requests_status",
            schema: "app",
            table: "company_registration_requests",
            column: "status");

        migrationBuilder.CreateIndex(
            name: "ix_connection_intervals_tenant_id_attendance_session_id_starte",
            schema: "app",
            table: "connection_intervals",
            columns: new[] { "tenant_id", "attendance_session_id", "started_at" });

        migrationBuilder.CreateIndex(
            name: "ix_contact_leads_status",
            schema: "app",
            table: "contact_leads",
            column: "status");

        migrationBuilder.CreateIndex(
            name: "ix_correction_requests_tenant_id_attendance_session_id",
            schema: "app",
            table: "correction_requests",
            columns: new[] { "tenant_id", "attendance_session_id" });

        migrationBuilder.CreateIndex(
            name: "ix_correction_requests_tenant_id_requester_member_id",
            schema: "app",
            table: "correction_requests",
            columns: new[] { "tenant_id", "requester_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_correction_requests_tenant_id_reviewed_by_member_id",
            schema: "app",
            table: "correction_requests",
            columns: new[] { "tenant_id", "reviewed_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_correction_requests_tenant_id_state",
            schema: "app",
            table: "correction_requests",
            columns: new[] { "tenant_id", "state" });

        migrationBuilder.CreateIndex(
            name: "ix_daily_attendance_summaries_tenant_id_date_team_id",
            schema: "app",
            table: "daily_attendance_summaries",
            columns: new[] { "tenant_id", "date", "team_id" });

        migrationBuilder.CreateIndex(
            name: "ix_daily_attendance_summaries_tenant_id_team_id",
            schema: "app",
            table: "daily_attendance_summaries",
            columns: new[] { "tenant_id", "team_id" });

        migrationBuilder.CreateIndex(
            name: "ix_devices_fingerprint_hash",
            schema: "app",
            table: "devices",
            column: "fingerprint_hash");

        migrationBuilder.CreateIndex(
            name: "ix_devices_user_id",
            schema: "app",
            table: "devices",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_drive_connections_tenant_id",
            schema: "app",
            table: "drive_connections",
            column: "tenant_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_drive_connections_tenant_id_connected_by_member_id",
            schema: "app",
            table: "drive_connections",
            columns: new[] { "tenant_id", "connected_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_export_jobs_tenant_id_requested_by_member_id",
            schema: "app",
            table: "export_jobs",
            columns: new[] { "tenant_id", "requested_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_export_jobs_tenant_id_status",
            schema: "app",
            table: "export_jobs",
            columns: new[] { "tenant_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_guest_identities_tenant_id_access_link_id",
            schema: "app",
            table: "guest_identities",
            columns: new[] { "tenant_id", "access_link_id" });

        migrationBuilder.CreateIndex(
            name: "ix_guest_join_requests_tenant_id_decided_by_member_id",
            schema: "app",
            table: "guest_join_requests",
            columns: new[] { "tenant_id", "decided_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_guest_join_requests_tenant_id_guest_identity_id",
            schema: "app",
            table: "guest_join_requests",
            columns: new[] { "tenant_id", "guest_identity_id" });

        migrationBuilder.CreateIndex(
            name: "ix_guest_join_requests_tenant_id_link_id",
            schema: "app",
            table: "guest_join_requests",
            columns: new[] { "tenant_id", "link_id" });

        migrationBuilder.CreateIndex(
            name: "ix_guest_join_requests_tenant_id_room_id",
            schema: "app",
            table: "guest_join_requests",
            columns: new[] { "tenant_id", "room_id" });

        migrationBuilder.CreateIndex(
            name: "ix_guest_join_requests_tenant_id_status",
            schema: "app",
            table: "guest_join_requests",
            columns: new[] { "tenant_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_guest_minute_usages_tenant_id_period_month",
            schema: "app",
            table: "guest_minute_usages",
            columns: new[] { "tenant_id", "period_month" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_help_articles_slug_language",
            schema: "app",
            table: "help_articles",
            columns: new[] { "slug", "language" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_holidays_tenant_id_date",
            schema: "app",
            table: "holidays",
            columns: new[] { "tenant_id", "date" });

        migrationBuilder.CreateIndex(
            name: "ix_holidays_tenant_id_team_id",
            schema: "app",
            table: "holidays",
            columns: new[] { "tenant_id", "team_id" });

        migrationBuilder.CreateIndex(
            name: "ix_invitation_batches_role_id",
            schema: "app",
            table: "invitation_batches",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_invitation_batches_tenant_id_created_by_member_id",
            schema: "app",
            table: "invitation_batches",
            columns: new[] { "tenant_id", "created_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_invitation_batches_tenant_id_team_id",
            schema: "app",
            table: "invitation_batches",
            columns: new[] { "tenant_id", "team_id" });

        migrationBuilder.CreateIndex(
            name: "ix_invitations_accepted_by_user_id",
            schema: "app",
            table: "invitations",
            column: "accepted_by_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_invitations_role_id",
            schema: "app",
            table: "invitations",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_invitations_tenant_id_batch_id",
            schema: "app",
            table: "invitations",
            columns: new[] { "tenant_id", "batch_id" });

        migrationBuilder.CreateIndex(
            name: "ix_invitations_tenant_id_invited_by_member_id",
            schema: "app",
            table: "invitations",
            columns: new[] { "tenant_id", "invited_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_invitations_tenant_id_phone_e164",
            schema: "app",
            table: "invitations",
            columns: new[] { "tenant_id", "phone_e164" },
            unique: true,
            filter: "status = 'Pending'");

        migrationBuilder.CreateIndex(
            name: "ix_invitations_tenant_id_team_id",
            schema: "app",
            table: "invitations",
            columns: new[] { "tenant_id", "team_id" });

        migrationBuilder.CreateIndex(
            name: "ix_invitations_token_hash",
            schema: "app",
            table: "invitations",
            column: "token_hash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_invoices_tenant_id_number",
            schema: "app",
            table: "invoices",
            columns: new[] { "tenant_id", "number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_invoices_tenant_id_subscription_id",
            schema: "app",
            table: "invoices",
            columns: new[] { "tenant_id", "subscription_id" });

        migrationBuilder.CreateIndex(
            name: "ix_login_attempts_device_id",
            schema: "app",
            table: "login_attempts",
            column: "device_id");

        migrationBuilder.CreateIndex(
            name: "ix_login_attempts_ip_address_occurred_at",
            schema: "app",
            table: "login_attempts",
            columns: new[] { "ip_address", "occurred_at" });

        migrationBuilder.CreateIndex(
            name: "ix_login_attempts_phone_e164_occurred_at",
            schema: "app",
            table: "login_attempts",
            columns: new[] { "phone_e164", "occurred_at" });

        migrationBuilder.CreateIndex(
            name: "ix_map_versions_tenant_id_published_by_member_id",
            schema: "app",
            table: "map_versions",
            columns: new[] { "tenant_id", "published_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_map_versions_tenant_id_workspace_id_version_number",
            schema: "app",
            table: "map_versions",
            columns: new[] { "tenant_id", "workspace_id", "version_number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_member_period_summaries_tenant_id_member_id_period_period_s",
            schema: "app",
            table: "member_period_summaries",
            columns: new[] { "tenant_id", "member_id", "period", "period_start" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_mentor_assignments_tenant_id_mentor_member_id",
            schema: "app",
            table: "mentor_assignments",
            columns: new[] { "tenant_id", "mentor_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_mentor_assignments_tenant_id_team_id_mentor_member_id",
            schema: "app",
            table: "mentor_assignments",
            columns: new[] { "tenant_id", "team_id", "mentor_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_messages_tenant_id_channel_id_sent_at",
            schema: "app",
            table: "messages",
            columns: new[] { "tenant_id", "channel_id", "sent_at" });

        migrationBuilder.CreateIndex(
            name: "ix_messages_tenant_id_sender_member_id",
            schema: "app",
            table: "messages",
            columns: new[] { "tenant_id", "sender_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_notification_deliveries_tenant_id_notification_id",
            schema: "app",
            table: "notification_deliveries",
            columns: new[] { "tenant_id", "notification_id" });

        migrationBuilder.CreateIndex(
            name: "ix_notification_deliveries_tenant_id_status",
            schema: "app",
            table: "notification_deliveries",
            columns: new[] { "tenant_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_notification_preferences_tenant_id_user_id_type",
            schema: "app",
            table: "notification_preferences",
            columns: new[] { "tenant_id", "user_id", "type" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_notification_preferences_user_id",
            schema: "app",
            table: "notification_preferences",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_notifications_recipient_user_id",
            schema: "app",
            table: "notifications",
            column: "recipient_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_notifications_tenant_id_recipient_user_id_read_at",
            schema: "app",
            table: "notifications",
            columns: new[] { "tenant_id", "recipient_user_id", "read_at" });

        migrationBuilder.CreateIndex(
            name: "ix_organization_members_role_id",
            schema: "app",
            table: "organization_members",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_organization_members_tenant_id_invited_by_member_id",
            schema: "app",
            table: "organization_members",
            columns: new[] { "tenant_id", "invited_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_organization_members_tenant_id_user_id",
            schema: "app",
            table: "organization_members",
            columns: new[] { "tenant_id", "user_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_organization_members_user_id",
            schema: "app",
            table: "organization_members",
            column: "user_id",
            unique: true,
            filter: "status <> 'Removed'");

        migrationBuilder.CreateIndex(
            name: "ix_organization_policies_default_guest_role_id",
            schema: "app",
            table: "organization_policies",
            column: "default_guest_role_id");

        migrationBuilder.CreateIndex(
            name: "ix_organization_policies_tenant_id",
            schema: "app",
            table: "organization_policies",
            column: "tenant_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_organizations_slug",
            schema: "app",
            table: "organizations",
            column: "slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_otp_challenges_device_id",
            schema: "app",
            table: "otp_challenges",
            column: "device_id");

        migrationBuilder.CreateIndex(
            name: "ix_otp_challenges_phone_e164_created_at",
            schema: "app",
            table: "otp_challenges",
            columns: new[] { "phone_e164", "created_at" });

        migrationBuilder.CreateIndex(
            name: "ix_otp_challenges_user_id",
            schema: "app",
            table: "otp_challenges",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_payment_methods_tenant_id_is_default",
            schema: "app",
            table: "payment_methods",
            columns: new[] { "tenant_id", "is_default" });

        migrationBuilder.CreateIndex(
            name: "ix_permissions_code",
            schema: "app",
            table: "permissions",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_plan_features_plan_id_feature_key",
            schema: "app",
            table: "plan_features",
            columns: new[] { "plan_id", "feature_key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_plans_code",
            schema: "app",
            table: "plans",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_platform_settings_key",
            schema: "app",
            table: "platform_settings",
            column: "key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_recording_access_logs_tenant_id_member_id",
            schema: "app",
            table: "recording_access_logs",
            columns: new[] { "tenant_id", "member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_recording_access_logs_tenant_id_recording_id_accessed_at",
            schema: "app",
            table: "recording_access_logs",
            columns: new[] { "tenant_id", "recording_id", "accessed_at" });

        migrationBuilder.CreateIndex(
            name: "ix_recording_consents_tenant_id_guest_identity_id",
            schema: "app",
            table: "recording_consents",
            columns: new[] { "tenant_id", "guest_identity_id" });

        migrationBuilder.CreateIndex(
            name: "ix_recording_consents_tenant_id_member_id",
            schema: "app",
            table: "recording_consents",
            columns: new[] { "tenant_id", "member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_recording_consents_tenant_id_recording_id",
            schema: "app",
            table: "recording_consents",
            columns: new[] { "tenant_id", "recording_id" });

        migrationBuilder.CreateIndex(
            name: "ix_recordings_drive_file_id",
            schema: "app",
            table: "recordings",
            column: "drive_file_id");

        migrationBuilder.CreateIndex(
            name: "ix_recordings_tenant_id_room_id",
            schema: "app",
            table: "recordings",
            columns: new[] { "tenant_id", "room_id" });

        migrationBuilder.CreateIndex(
            name: "ix_recordings_tenant_id_scheduled_session_id",
            schema: "app",
            table: "recordings",
            columns: new[] { "tenant_id", "scheduled_session_id" });

        migrationBuilder.CreateIndex(
            name: "ix_recordings_tenant_id_started_by_member_id",
            schema: "app",
            table: "recordings",
            columns: new[] { "tenant_id", "started_by_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_recordings_tenant_id_status",
            schema: "app",
            table: "recordings",
            columns: new[] { "tenant_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_recordings_tenant_id_team_id",
            schema: "app",
            table: "recordings",
            columns: new[] { "tenant_id", "team_id" });

        migrationBuilder.CreateIndex(
            name: "ix_refresh_tokens_family_id",
            schema: "app",
            table: "refresh_tokens",
            column: "family_id");

        migrationBuilder.CreateIndex(
            name: "ix_refresh_tokens_session_id",
            schema: "app",
            table: "refresh_tokens",
            column: "session_id");

        migrationBuilder.CreateIndex(
            name: "ix_refresh_tokens_token_hash",
            schema: "app",
            table: "refresh_tokens",
            column: "token_hash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_report_schedules_tenant_id_enabled",
            schema: "app",
            table: "report_schedules",
            columns: new[] { "tenant_id", "enabled" });

        migrationBuilder.CreateIndex(
            name: "ix_role_permissions_permission_id",
            schema: "app",
            table: "role_permissions",
            column: "permission_id");

        migrationBuilder.CreateIndex(
            name: "ix_roles_code",
            schema: "app",
            table: "roles",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_room_access_rules_tenant_id_room_id",
            schema: "app",
            table: "room_access_rules",
            columns: new[] { "tenant_id", "room_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_rooms_tenant_id_workspace_id_name",
            schema: "app",
            table: "rooms",
            columns: new[] { "tenant_id", "workspace_id", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_sales_leads_organization_id",
            schema: "app",
            table: "sales_leads",
            column: "organization_id");

        migrationBuilder.CreateIndex(
            name: "ix_schedule_rule_members_tenant_id_member_id",
            schema: "app",
            table: "schedule_rule_members",
            columns: new[] { "tenant_id", "member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_schedule_rule_members_tenant_id_rule_id_member_id",
            schema: "app",
            table: "schedule_rule_members",
            columns: new[] { "tenant_id", "rule_id", "member_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_schedule_rule_versions_tenant_id_rule_id_version_number",
            schema: "app",
            table: "schedule_rule_versions",
            columns: new[] { "tenant_id", "rule_id", "version_number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_schedule_rules_tenant_id_current_version_id",
            schema: "app",
            table: "schedule_rules",
            columns: new[] { "tenant_id", "current_version_id" });

        migrationBuilder.CreateIndex(
            name: "ix_schedule_rules_tenant_id_room_id",
            schema: "app",
            table: "schedule_rules",
            columns: new[] { "tenant_id", "room_id" });

        migrationBuilder.CreateIndex(
            name: "ix_schedule_rules_tenant_id_team_id",
            schema: "app",
            table: "schedule_rules",
            columns: new[] { "tenant_id", "team_id" });

        migrationBuilder.CreateIndex(
            name: "ix_schedule_rules_tenant_id_workspace_id",
            schema: "app",
            table: "schedule_rules",
            columns: new[] { "tenant_id", "workspace_id" });

        migrationBuilder.CreateIndex(
            name: "ix_scheduled_sessions_tenant_id_room_id",
            schema: "app",
            table: "scheduled_sessions",
            columns: new[] { "tenant_id", "room_id" });

        migrationBuilder.CreateIndex(
            name: "ix_scheduled_sessions_tenant_id_rule_id",
            schema: "app",
            table: "scheduled_sessions",
            columns: new[] { "tenant_id", "rule_id" });

        migrationBuilder.CreateIndex(
            name: "ix_scheduled_sessions_tenant_id_rule_version_id",
            schema: "app",
            table: "scheduled_sessions",
            columns: new[] { "tenant_id", "rule_version_id" });

        migrationBuilder.CreateIndex(
            name: "ix_scheduled_sessions_tenant_id_starts_at_utc",
            schema: "app",
            table: "scheduled_sessions",
            columns: new[] { "tenant_id", "starts_at_utc" });

        migrationBuilder.CreateIndex(
            name: "ix_scheduled_sessions_tenant_id_status_verification_window_end",
            schema: "app",
            table: "scheduled_sessions",
            columns: new[] { "tenant_id", "status", "verification_window_ends_at_utc" });

        migrationBuilder.CreateIndex(
            name: "ix_scheduled_sessions_tenant_id_team_id",
            schema: "app",
            table: "scheduled_sessions",
            columns: new[] { "tenant_id", "team_id" });

        migrationBuilder.CreateIndex(
            name: "ix_scheduled_sessions_tenant_id_workspace_id",
            schema: "app",
            table: "scheduled_sessions",
            columns: new[] { "tenant_id", "workspace_id" });

        migrationBuilder.CreateIndex(
            name: "ix_session_notes_tenant_id_author_member_id",
            schema: "app",
            table: "session_notes",
            columns: new[] { "tenant_id", "author_member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_session_notes_tenant_id_session_id",
            schema: "app",
            table: "session_notes",
            columns: new[] { "tenant_id", "session_id" });

        migrationBuilder.CreateIndex(
            name: "ix_student_standings_tenant_id_member_id_period_period_start",
            schema: "app",
            table: "student_standings",
            columns: new[] { "tenant_id", "member_id", "period", "period_start" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_student_standings_tenant_id_team_id",
            schema: "app",
            table: "student_standings",
            columns: new[] { "tenant_id", "team_id" });

        migrationBuilder.CreateIndex(
            name: "ix_subscriptions_plan_id",
            schema: "app",
            table: "subscriptions",
            column: "plan_id");

        migrationBuilder.CreateIndex(
            name: "ix_subscriptions_provider_subscription_id",
            schema: "app",
            table: "subscriptions",
            column: "provider_subscription_id");

        migrationBuilder.CreateIndex(
            name: "ix_subscriptions_tenant_id",
            schema: "app",
            table: "subscriptions",
            column: "tenant_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_support_access_grants_organization_id",
            schema: "app",
            table: "support_access_grants",
            column: "organization_id");

        migrationBuilder.CreateIndex(
            name: "ix_support_access_grants_staff_user_id",
            schema: "app",
            table: "support_access_grants",
            column: "staff_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_team_members_tenant_id_member_id",
            schema: "app",
            table: "team_members",
            columns: new[] { "tenant_id", "member_id" });

        migrationBuilder.CreateIndex(
            name: "ix_team_members_tenant_id_team_id_member_id",
            schema: "app",
            table: "team_members",
            columns: new[] { "tenant_id", "team_id", "member_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_teams_tenant_id_name",
            schema: "app",
            table: "teams",
            columns: new[] { "tenant_id", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_tenant_feature_flags_tenant_id_key",
            schema: "app",
            table: "tenant_feature_flags",
            columns: new[] { "tenant_id", "key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_totp_credentials_user_id",
            schema: "app",
            table: "totp_credentials",
            column: "user_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_upload_attempts_tenant_id_recording_id_attempt_number",
            schema: "app",
            table: "upload_attempts",
            columns: new[] { "tenant_id", "recording_id", "attempt_number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_usage_meters_tenant_id_key_period_start",
            schema: "app",
            table: "usage_meters",
            columns: new[] { "tenant_id", "key", "period_start" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_sessions_device_id",
            schema: "app",
            table: "user_sessions",
            column: "device_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_sessions_organization_id",
            schema: "app",
            table: "user_sessions",
            column: "organization_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_sessions_user_id_revoked_at",
            schema: "app",
            table: "user_sessions",
            columns: new[] { "user_id", "revoked_at" });

        migrationBuilder.CreateIndex(
            name: "ix_users_phone_e164",
            schema: "app",
            table: "users",
            column: "phone_e164",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_webhook_events_organization_id",
            schema: "app",
            table: "webhook_events",
            column: "organization_id");

        migrationBuilder.CreateIndex(
            name: "ix_webhook_events_provider_external_event_id",
            schema: "app",
            table: "webhook_events",
            columns: new[] { "provider", "external_event_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_webhook_events_status_received_at",
            schema: "app",
            table: "webhook_events",
            columns: new[] { "status", "received_at" });

        migrationBuilder.CreateIndex(
            name: "ix_workspaces_tenant_id_current_map_version_id",
            schema: "app",
            table: "workspaces",
            columns: new[] { "tenant_id", "current_map_version_id" });

        migrationBuilder.CreateIndex(
            name: "ix_workspaces_tenant_id_slug",
            schema: "app",
            table: "workspaces",
            columns: new[] { "tenant_id", "slug" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "fk_access_link_usages_access_links_tenant_id_link_id",
            schema: "app",
            table: "access_link_usages",
            columns: new[] { "tenant_id", "link_id" },
            principalSchema: "app",
            principalTable: "access_links",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_access_link_usages_guest_identities_tenant_id_guest_identit",
            schema: "app",
            table: "access_link_usages",
            columns: new[] { "tenant_id", "guest_identity_id" },
            principalSchema: "app",
            principalTable: "guest_identities",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_access_links_rooms_tenant_id_room_id",
            schema: "app",
            table: "access_links",
            columns: new[] { "tenant_id", "room_id" },
            principalSchema: "app",
            principalTable: "rooms",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_access_links_workspaces_tenant_id_workspace_id",
            schema: "app",
            table: "access_links",
            columns: new[] { "tenant_id", "workspace_id" },
            principalSchema: "app",
            principalTable: "workspaces",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_attendance_adjustments_attendance_sessions_tenant_id_attend",
            schema: "app",
            table: "attendance_adjustments",
            columns: new[] { "tenant_id", "attendance_session_id" },
            principalSchema: "app",
            principalTable: "attendance_sessions",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_attendance_adjustments_correction_requests_tenant_id_correc",
            schema: "app",
            table: "attendance_adjustments",
            columns: new[] { "tenant_id", "correction_request_id" },
            principalSchema: "app",
            principalTable: "correction_requests",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_attendance_events_scheduled_sessions_tenant_id_scheduled_se",
            schema: "app",
            table: "attendance_events",
            columns: new[] { "tenant_id", "scheduled_session_id" },
            principalSchema: "app",
            principalTable: "scheduled_sessions",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_attendance_sessions_scheduled_sessions_tenant_id_scheduled_",
            schema: "app",
            table: "attendance_sessions",
            columns: new[] { "tenant_id", "scheduled_session_id" },
            principalSchema: "app",
            principalTable: "scheduled_sessions",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_guest_join_requests_rooms_tenant_id_room_id",
            schema: "app",
            table: "guest_join_requests",
            columns: new[] { "tenant_id", "room_id" },
            principalSchema: "app",
            principalTable: "rooms",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_map_versions_workspaces_tenant_id_workspace_id",
            schema: "app",
            table: "map_versions",
            columns: new[] { "tenant_id", "workspace_id" },
            principalSchema: "app",
            principalTable: "workspaces",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_recording_access_logs_recordings_tenant_id_recording_id",
            schema: "app",
            table: "recording_access_logs",
            columns: new[] { "tenant_id", "recording_id" },
            principalSchema: "app",
            principalTable: "recordings",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_recording_consents_recordings_tenant_id_recording_id",
            schema: "app",
            table: "recording_consents",
            columns: new[] { "tenant_id", "recording_id" },
            principalSchema: "app",
            principalTable: "recordings",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_recordings_scheduled_sessions_tenant_id_scheduled_session_id",
            schema: "app",
            table: "recordings",
            columns: new[] { "tenant_id", "scheduled_session_id" },
            principalSchema: "app",
            principalTable: "scheduled_sessions",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_schedule_rule_members_schedule_rules_tenant_id_rule_id",
            schema: "app",
            table: "schedule_rule_members",
            columns: new[] { "tenant_id", "rule_id" },
            principalSchema: "app",
            principalTable: "schedule_rules",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_schedule_rule_versions_schedule_rules_tenant_id_rule_id",
            schema: "app",
            table: "schedule_rule_versions",
            columns: new[] { "tenant_id", "rule_id" },
            principalSchema: "app",
            principalTable: "schedule_rules",
            principalColumns: new[] { "tenant_id", "id" },
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_map_versions_organization_members_tenant_id_published_by_me",
            schema: "app",
            table: "map_versions");

        migrationBuilder.DropForeignKey(
            name: "fk_schedule_rules_rooms_tenant_id_room_id",
            schema: "app",
            table: "schedule_rules");

        migrationBuilder.DropForeignKey(
            name: "fk_map_versions_workspaces_tenant_id_workspace_id",
            schema: "app",
            table: "map_versions");

        migrationBuilder.DropForeignKey(
            name: "fk_schedule_rules_workspaces_tenant_id_workspace_id",
            schema: "app",
            table: "schedule_rules");

        migrationBuilder.DropForeignKey(
            name: "fk_schedule_rules_teams_tenant_id_team_id",
            schema: "app",
            table: "schedule_rules");

        migrationBuilder.DropForeignKey(
            name: "fk_schedule_rule_versions_schedule_rules_tenant_id_rule_id",
            schema: "app",
            table: "schedule_rule_versions");

        migrationBuilder.DropTable(
            name: "absences",
            schema: "app");

        migrationBuilder.DropTable(
            name: "access_link_usages",
            schema: "app");

        migrationBuilder.DropTable(
            name: "attendance_adjustments",
            schema: "app");

        migrationBuilder.DropTable(
            name: "attendance_events",
            schema: "app");

        migrationBuilder.DropTable(
            name: "attendance_policies",
            schema: "app");

        migrationBuilder.DropTable(
            name: "audit_logs",
            schema: "app");

        migrationBuilder.DropTable(
            name: "channel_members",
            schema: "app");

        migrationBuilder.DropTable(
            name: "company_registration_requests",
            schema: "app");

        migrationBuilder.DropTable(
            name: "connection_intervals",
            schema: "app");

        migrationBuilder.DropTable(
            name: "contact_leads",
            schema: "app");

        migrationBuilder.DropTable(
            name: "daily_attendance_summaries",
            schema: "app");

        migrationBuilder.DropTable(
            name: "drive_connections",
            schema: "app");

        migrationBuilder.DropTable(
            name: "export_jobs",
            schema: "app");

        migrationBuilder.DropTable(
            name: "guest_join_requests",
            schema: "app");

        migrationBuilder.DropTable(
            name: "guest_minute_usages",
            schema: "app");

        migrationBuilder.DropTable(
            name: "help_articles",
            schema: "app");

        migrationBuilder.DropTable(
            name: "holidays",
            schema: "app");

        migrationBuilder.DropTable(
            name: "invitations",
            schema: "app");

        migrationBuilder.DropTable(
            name: "invoices",
            schema: "app");

        migrationBuilder.DropTable(
            name: "login_attempts",
            schema: "app");

        migrationBuilder.DropTable(
            name: "member_period_summaries",
            schema: "app");

        migrationBuilder.DropTable(
            name: "mentor_assignments",
            schema: "app");

        migrationBuilder.DropTable(
            name: "messages",
            schema: "app");

        migrationBuilder.DropTable(
            name: "notification_deliveries",
            schema: "app");

        migrationBuilder.DropTable(
            name: "notification_preferences",
            schema: "app");

        migrationBuilder.DropTable(
            name: "organization_policies",
            schema: "app");

        migrationBuilder.DropTable(
            name: "otp_challenges",
            schema: "app");

        migrationBuilder.DropTable(
            name: "payment_methods",
            schema: "app");

        migrationBuilder.DropTable(
            name: "ping_records",
            schema: "app");

        migrationBuilder.DropTable(
            name: "plan_features",
            schema: "app");

        migrationBuilder.DropTable(
            name: "platform_settings",
            schema: "app");

        migrationBuilder.DropTable(
            name: "recording_access_logs",
            schema: "app");

        migrationBuilder.DropTable(
            name: "recording_consents",
            schema: "app");

        migrationBuilder.DropTable(
            name: "refresh_tokens",
            schema: "app");

        migrationBuilder.DropTable(
            name: "report_schedules",
            schema: "app");

        migrationBuilder.DropTable(
            name: "role_permissions",
            schema: "app");

        migrationBuilder.DropTable(
            name: "room_access_rules",
            schema: "app");

        migrationBuilder.DropTable(
            name: "sales_leads",
            schema: "app");

        migrationBuilder.DropTable(
            name: "schedule_rule_members",
            schema: "app");

        migrationBuilder.DropTable(
            name: "session_notes",
            schema: "app");

        migrationBuilder.DropTable(
            name: "student_standings",
            schema: "app");

        migrationBuilder.DropTable(
            name: "support_access_grants",
            schema: "app");

        migrationBuilder.DropTable(
            name: "team_members",
            schema: "app");

        migrationBuilder.DropTable(
            name: "tenant_feature_flags",
            schema: "app");

        migrationBuilder.DropTable(
            name: "totp_credentials",
            schema: "app");

        migrationBuilder.DropTable(
            name: "upload_attempts",
            schema: "app");

        migrationBuilder.DropTable(
            name: "usage_meters",
            schema: "app");

        migrationBuilder.DropTable(
            name: "webhook_events",
            schema: "app");

        migrationBuilder.DropTable(
            name: "correction_requests",
            schema: "app");

        migrationBuilder.DropTable(
            name: "invitation_batches",
            schema: "app");

        migrationBuilder.DropTable(
            name: "subscriptions",
            schema: "app");

        migrationBuilder.DropTable(
            name: "channels",
            schema: "app");

        migrationBuilder.DropTable(
            name: "notifications",
            schema: "app");

        migrationBuilder.DropTable(
            name: "guest_identities",
            schema: "app");

        migrationBuilder.DropTable(
            name: "user_sessions",
            schema: "app");

        migrationBuilder.DropTable(
            name: "permissions",
            schema: "app");

        migrationBuilder.DropTable(
            name: "recordings",
            schema: "app");

        migrationBuilder.DropTable(
            name: "attendance_sessions",
            schema: "app");

        migrationBuilder.DropTable(
            name: "plans",
            schema: "app");

        migrationBuilder.DropTable(
            name: "access_links",
            schema: "app");

        migrationBuilder.DropTable(
            name: "devices",
            schema: "app");

        migrationBuilder.DropTable(
            name: "organizations",
            schema: "app");

        migrationBuilder.DropTable(
            name: "scheduled_sessions",
            schema: "app");

        migrationBuilder.DropTable(
            name: "organization_members",
            schema: "app");

        migrationBuilder.DropTable(
            name: "roles",
            schema: "app");

        migrationBuilder.DropTable(
            name: "users",
            schema: "app");

        migrationBuilder.DropTable(
            name: "rooms",
            schema: "app");

        migrationBuilder.DropTable(
            name: "workspaces",
            schema: "app");

        migrationBuilder.DropTable(
            name: "map_versions",
            schema: "app");

        migrationBuilder.DropTable(
            name: "teams",
            schema: "app");

        migrationBuilder.DropTable(
            name: "schedule_rules",
            schema: "app");

        migrationBuilder.DropTable(
            name: "schedule_rule_versions",
            schema: "app");
    }
}
