using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace salesReportBackend.Migrations
{
    /// <inheritdoc />
    public partial class intial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesManagementData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    DocumentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    VoucherNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Narration = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesManagementData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SalesManagementRows",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SalesManagementDataId = table.Column<Guid>(type: "uuid", nullable: false),
                    LineNo = table.Column<int>(type: "integer", nullable: false),
                    ItemDetail = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Qty = table.Column<decimal>(type: "numeric(14,3)", precision: 14, scale: 3, nullable: false),
                    Uom = table.Column<string>(type: "text", nullable: true),
                    Rate = table.Column<decimal>(type: "numeric(14,4)", precision: 14, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesManagementRows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesManagementRows_SalesManagementData_SalesManagementData~",
                        column: x => x.SalesManagementDataId,
                        principalTable: "SalesManagementData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesManagementData_UserId_CreatedAt",
                table: "SalesManagementData",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesManagementRows_SalesManagementDataId_LineNo",
                table: "SalesManagementRows",
                columns: new[] { "SalesManagementDataId", "LineNo" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesManagementRows");

            migrationBuilder.DropTable(
                name: "SalesManagementData");
        }
    }
}
