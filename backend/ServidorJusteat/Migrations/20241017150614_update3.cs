using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServidorJusteat.Migrations
{
    /// <inheritdoc />
    public partial class update3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Dish_number",
                table: "Menus",
                newName: "DishNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DishNumber",
                table: "Menus",
                newName: "Dish_number");
        }
    }
}
