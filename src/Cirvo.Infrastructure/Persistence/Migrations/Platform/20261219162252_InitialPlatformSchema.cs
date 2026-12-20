using System;
using Cirvo.Infrastructure.Idempotency;
using Cirvo.Infrastructure.Persistence.Context;
using Cirvo.Infrastructure.Persistence.Converters;
using Cirvo.Infrastructure.Persistence.Entities;
using Cirvo.Infrastructure.Persistence.Factories;
using Cirvo.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cirvo.Infrastructure.Persistence.Migrations.Platform;

/// <inheritdoc />
public partial class _20261219162252_InitialPlatformSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "platform");

        migrationBuilder.CreateTable(
            name: "idempotency_keys",
            schema: "platform",
            columns: table => new
            {
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                request_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                response_json = table.Column<string>(type: "text", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_idempotency_keys", x => new { x.tenant_id, x.key, x.request_name });
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "idempotency_keys",
            schema: "platform");
    }
}
