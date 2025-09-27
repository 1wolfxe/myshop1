using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace myshop.Migrations
{
    /// <inheritdoc />
    public partial class newForginkey1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Categroy",
                table: "Categroy");

            migrationBuilder.RenameTable(
                name: "Categroy",
                newName: "Categroys");

            migrationBuilder.AddColumn<int>(
                name: "AdminCategroyId",
                table: "AdminUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categroys",
                table: "Categroys",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ADCC",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ADCC", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdminUsers_AdminCategroyId",
                table: "AdminUsers",
                column: "AdminCategroyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdminUsers_ADCC_AdminCategroyId",
                table: "AdminUsers",
                column: "AdminCategroyId",
                principalTable: "ADCC",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdminUsers_ADCC_AdminCategroyId",
                table: "AdminUsers");

            migrationBuilder.DropTable(
                name: "ADCC");

            migrationBuilder.DropIndex(
                name: "IX_AdminUsers_AdminCategroyId",
                table: "AdminUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categroys",
                table: "Categroys");

            migrationBuilder.DropColumn(
                name: "AdminCategroyId",
                table: "AdminUsers");

            migrationBuilder.RenameTable(
                name: "Categroys",
                newName: "Categroy");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categroy",
                table: "Categroy",
                column: "Id");
        }
    }
}
