using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace salesReportBackend.Migrations
{
    /// <inheritdoc />
    public partial class UserIdToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DO $$ BEGIN IF EXISTS (SELECT 1 FROM \"SalesManagementData\") THEN RAISE EXCEPTION 'Cannot change UserId from uuid to integer while SalesManagementData contains rows; map existing user IDs first.'; END IF; END $$;");

            migrationBuilder.DropIndex(
                name: "IX_SalesManagementData_UserId_CreatedAt",
                table: "SalesManagementData");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "SalesManagementData");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "SalesManagementData",
                type: "integer",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_SalesManagementData_UserId_CreatedAt",
                table: "SalesManagementData",
                columns: new[] { "UserId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DO $$ BEGIN IF EXISTS (SELECT 1 FROM \"SalesManagementData\") THEN RAISE EXCEPTION 'Cannot change UserId from integer to uuid while SalesManagementData contains rows; map existing user IDs first.'; END IF; END $$;");

            migrationBuilder.DropIndex(
                name: "IX_SalesManagementData_UserId_CreatedAt",
                table: "SalesManagementData");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "SalesManagementData");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "SalesManagementData",
                type: "uuid",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_SalesManagementData_UserId_CreatedAt",
                table: "SalesManagementData",
                columns: new[] { "UserId", "CreatedAt" });
        }
    }
}
