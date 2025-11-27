using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPI.Migrations
{
    public partial class mig21 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "B",
                table: "Resources",
                newName: "Text");

            migrationBuilder.RenameColumn(
                name: "A",
                table: "Resources",
                newName: "Key");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Text",
                table: "Resources",
                newName: "B");

            migrationBuilder.RenameColumn(
                name: "Key",
                table: "Resources",
                newName: "A");
        }
    }
}
