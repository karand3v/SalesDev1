using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace salesReportBackend.Migrations
{
    /// <inheritdoc />
    public partial class ser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "UserLoginCredentials",
                newName: "ID");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "UserLoginCredentials",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserName",
                table: "UserLoginCredentials");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "UserLoginCredentials",
                newName: "UserId");
        }
    }
}
