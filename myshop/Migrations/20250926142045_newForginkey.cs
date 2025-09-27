using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace myshop.Migrations
{
    /// <inheritdoc />
    public partial class newForginkey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "AdminUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdminUsers_DepartmentId",
                table: "AdminUsers",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdminUsers_Departments_DepartmentId",
                table: "AdminUsers",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdminUsers_Departments_DepartmentId",
                table: "AdminUsers");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_AdminUsers_DepartmentId",
                table: "AdminUsers");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "AdminUsers");
        }
    }
}
