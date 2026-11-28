using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _31241023054_PhanNhatHuy.Migrations
{
    /// <inheritdoc />
    public partial class Shipping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ShippingDetailID",
                table: "HoaDons",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ShippingDetails",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShippingDetails", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HoaDons_ShippingDetailID",
                table: "HoaDons",
                column: "ShippingDetailID");

            migrationBuilder.AddForeignKey(
                name: "FK_HoaDons_ShippingDetails_ShippingDetailID",
                table: "HoaDons",
                column: "ShippingDetailID",
                principalTable: "ShippingDetails",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HoaDons_ShippingDetails_ShippingDetailID",
                table: "HoaDons");

            migrationBuilder.DropTable(
                name: "ShippingDetails");

            migrationBuilder.DropIndex(
                name: "IX_HoaDons_ShippingDetailID",
                table: "HoaDons");

            migrationBuilder.DropColumn(
                name: "ShippingDetailID",
                table: "HoaDons");
        }
    }
}
