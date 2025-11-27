using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPI.Migrations
{
    public partial class mig28 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentDetails_LookupValues_BuyTypeId",
                table: "PaymentDetails");

            migrationBuilder.AlterColumn<long>(
                name: "BuyTypeId",
                table: "PaymentDetails",
                nullable: true,
                oldClrType: typeof(long));

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentDetails_LookupValues_BuyTypeId",
                table: "PaymentDetails",
                column: "BuyTypeId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentDetails_LookupValues_BuyTypeId",
                table: "PaymentDetails");

            migrationBuilder.AlterColumn<long>(
                name: "BuyTypeId",
                table: "PaymentDetails",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentDetails_LookupValues_BuyTypeId",
                table: "PaymentDetails",
                column: "BuyTypeId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
