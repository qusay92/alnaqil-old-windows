using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPI.Migrations
{
    public partial class mig20 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Value",
                table: "Resources",
                newName: "B");

            migrationBuilder.RenameColumn(
                name: "Key",
                table: "Resources",
                newName: "A");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "B",
                table: "Resources",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "A",
                table: "Resources",
                newName: "Key");
        }
    }
}
