using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace salesReportBackend.Migrations
{
    /// <inheritdoc />
    public partial class productdetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductCategory",
                table: "ProductDataModels",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductDescription",
                table: "ProductDataModels",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductImage",
                table: "ProductDataModels",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductPrice",
                table: "ProductDataModels",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductCategory",
                table: "ProductDataModels");

            migrationBuilder.DropColumn(
                name: "ProductDescription",
                table: "ProductDataModels");

            migrationBuilder.DropColumn(
                name: "ProductImage",
                table: "ProductDataModels");

            migrationBuilder.DropColumn(
                name: "ProductPrice",
                table: "ProductDataModels");
        }
    }
}
