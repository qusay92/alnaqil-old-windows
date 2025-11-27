using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPI.Migrations
{
    public partial class mig8 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Containers_LookupValues_DeparturePortId",
                table: "Containers");

            migrationBuilder.DropForeignKey(
                name: "FK_Containers_LookupValues_DestinationId",
                table: "Containers");

            migrationBuilder.DropForeignKey(
                name: "FK_Containers_LookupValues_ShippingCompanyId",
                table: "Containers");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Containers",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<long>(
                name: "ShippingCompanyId",
                table: "Containers",
                nullable: true,
                oldClrType: typeof(long));

            migrationBuilder.AlterColumn<byte>(
                name: "IsArchive",
                table: "Containers",
                nullable: true,
                oldClrType: typeof(byte));

            migrationBuilder.AlterColumn<long>(
                name: "DestinationId",
                table: "Containers",
                nullable: true,
                oldClrType: typeof(long));

            migrationBuilder.AlterColumn<long>(
                name: "DeparturePortId",
                table: "Containers",
                nullable: true,
                oldClrType: typeof(long));

            migrationBuilder.CreateTable(
                name: "ContainerAutos",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ContainerId = table.Column<long>(nullable: false),
                    AutoId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContainerAutos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContainerAutos_Autos_AutoId",
                        column: x => x.AutoId,
                        principalTable: "Autos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContainerAutos_Containers_ContainerId",
                        column: x => x.ContainerId,
                        principalTable: "Containers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContainerAutos_AutoId",
                table: "ContainerAutos",
                column: "AutoId");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerAutos_ContainerId",
                table: "ContainerAutos",
                column: "ContainerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Containers_LookupValues_DeparturePortId",
                table: "Containers",
                column: "DeparturePortId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Containers_LookupValues_DestinationId",
                table: "Containers",
                column: "DestinationId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Containers_LookupValues_ShippingCompanyId",
                table: "Containers",
                column: "ShippingCompanyId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Containers_LookupValues_DeparturePortId",
                table: "Containers");

            migrationBuilder.DropForeignKey(
                name: "FK_Containers_LookupValues_DestinationId",
                table: "Containers");

            migrationBuilder.DropForeignKey(
                name: "FK_Containers_LookupValues_ShippingCompanyId",
                table: "Containers");

            migrationBuilder.DropTable(
                name: "ContainerAutos");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Containers",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "ShippingCompanyId",
                table: "Containers",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);

            migrationBuilder.AlterColumn<byte>(
                name: "IsArchive",
                table: "Containers",
                nullable: false,
                oldClrType: typeof(byte),
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "DestinationId",
                table: "Containers",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "DeparturePortId",
                table: "Containers",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Containers_LookupValues_DeparturePortId",
                table: "Containers",
                column: "DeparturePortId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Containers_LookupValues_DestinationId",
                table: "Containers",
                column: "DestinationId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Containers_LookupValues_ShippingCompanyId",
                table: "Containers",
                column: "ShippingCompanyId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
