using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DolceStar.Migrations
{
    /// <inheritdoc />
    public partial class CorrectionInSomeModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Pos",
                table: "ProductCategories",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Pos",
                table: "ProductCategories");
        }
    }
}
