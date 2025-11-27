using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPI.Migrations
{
    public partial class mig2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Alt",
                table: "AutoImages",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Extintion",
                table: "AutoImages",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Path",
                table: "AutoImages",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviewImageSrc",
                table: "AutoImages",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThumbnailImageSrc",
                table: "AutoImages",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "AutoImages",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Alt",
                table: "AutoImages");

            migrationBuilder.DropColumn(
                name: "Extintion",
                table: "AutoImages");

            migrationBuilder.DropColumn(
                name: "Path",
                table: "AutoImages");

            migrationBuilder.DropColumn(
                name: "PreviewImageSrc",
                table: "AutoImages");

            migrationBuilder.DropColumn(
                name: "ThumbnailImageSrc",
                table: "AutoImages");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "AutoImages");
        }
    }
}
