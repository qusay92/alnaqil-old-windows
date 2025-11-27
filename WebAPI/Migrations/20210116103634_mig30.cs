using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPI.Migrations
{
    public partial class mig30 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentDetails_LookupValues_BuyTypeId",
                table: "PaymentDetails");

            migrationBuilder.DropIndex(
                name: "IX_PaymentDetails_BuyTypeId",
                table: "PaymentDetails");

            migrationBuilder.DropColumn(
                name: "BuyTypeId",
                table: "PaymentDetails");

            migrationBuilder.AddColumn<int>(
                name: "BuyType",
                table: "PaymentDetails",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BuyType",
                table: "PaymentDetails");

            migrationBuilder.AddColumn<long>(
                name: "BuyTypeId",
                table: "PaymentDetails",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentDetails_BuyTypeId",
                table: "PaymentDetails",
                column: "BuyTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentDetails_LookupValues_BuyTypeId",
                table: "PaymentDetails",
                column: "BuyTypeId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
