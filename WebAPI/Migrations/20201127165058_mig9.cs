using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPI.Migrations
{
    public partial class mig9 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContainerAutos");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_BuyingAccountId",
                table: "Autos",
                column: "BuyingAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_Autos_LookupValues_BuyingAccountId",
                table: "Autos",
                column: "BuyingAccountId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Autos_LookupValues_BuyingAccountId",
                table: "Autos");

            migrationBuilder.DropIndex(
                name: "IX_Autos_BuyingAccountId",
                table: "Autos");

            migrationBuilder.CreateTable(
                name: "ContainerAutos",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AutoId = table.Column<long>(nullable: false),
                    ContainerId = table.Column<long>(nullable: false)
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
        }
    }
}
