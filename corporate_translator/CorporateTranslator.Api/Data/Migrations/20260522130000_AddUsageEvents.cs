using System;
using CorporateTranslator.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CorporateTranslator.Api.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260522130000_AddUsageEvents")]
public partial class AddUsageEvents : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "UsageEvents",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                OccurredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UserId = table.Column<string>(type: "text", nullable: true),
                IpAddress = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Endpoint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                PromptKey = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                Client = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                InputLength = table.Column<int>(type: "integer", nullable: true),
                AudioBytes = table.Column<long>(type: "bigint", nullable: true),
                DurationMs = table.Column<long>(type: "bigint", nullable: false),
                StatusCode = table.Column<int>(type: "integer", nullable: false),
                Succeeded = table.Column<bool>(type: "boolean", nullable: false),
                ErrorCategory = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                OpenAiModel = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                OpenAiAudioModel = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UsageEvents", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_UsageEvents_Client",
            table: "UsageEvents",
            column: "Client");

        migrationBuilder.CreateIndex(
            name: "IX_UsageEvents_Endpoint",
            table: "UsageEvents",
            column: "Endpoint");

        migrationBuilder.CreateIndex(
            name: "IX_UsageEvents_ErrorCategory",
            table: "UsageEvents",
            column: "ErrorCategory");

        migrationBuilder.CreateIndex(
            name: "IX_UsageEvents_OccurredAtUtc",
            table: "UsageEvents",
            column: "OccurredAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_UsageEvents_PromptKey",
            table: "UsageEvents",
            column: "PromptKey");

        migrationBuilder.CreateIndex(
            name: "IX_UsageEvents_UserId",
            table: "UsageEvents",
            column: "UserId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "UsageEvents");
    }
}
