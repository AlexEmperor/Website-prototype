using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WEBtest.Db.Migrations
{
    /// <inheritdoc />
    public partial class Arhive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Jpeg",
                table: "Products");

            migrationBuilder.AddColumn<bool>(
                name: "Arhive",
                table: "Products",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Arhive",
                table: "Products");

            migrationBuilder.AddColumn<byte[]>(
                name: "Jpeg",
                table: "Products",
                type: "bytea",
                nullable: true);
        }
    }
}
