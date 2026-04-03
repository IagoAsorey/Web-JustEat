using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServidorJusteat.Migrations
{
    /// <inheritdoc />
    public partial class update4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Pedidos");

            migrationBuilder.AddColumn<int>(
                name: "Price",
                table: "Pedidos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "Pedidos");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Pedidos",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
