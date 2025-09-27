using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace myshop.Migrations
{
    /// <inheritdoc />
    public partial class newtabale4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Imag",
                table: "Product");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Imag",
                table: "Product",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
