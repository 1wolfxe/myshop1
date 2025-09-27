using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace myshop.Migrations
{
    /// <inheritdoc />
    public partial class newForginkey2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategroyId",
                table: "Product",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_CategroyId",
                table: "Product",
                column: "CategroyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Categroys_CategroyId",
                table: "Product",
                column: "CategroyId",
                principalTable: "Categroys",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Categroys_CategroyId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_CategroyId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "CategroyId",
                table: "Product");
        }
    }
}
