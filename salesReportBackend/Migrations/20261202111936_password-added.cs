using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace salesReportBackend.Migrations
{
    /// <inheritdoc />
    public partial class passwordadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserPassword",
                table: "SalesManagementData",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserPassword",
                table: "SalesManagementData");
        }
    }
}
