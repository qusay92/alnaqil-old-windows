using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPI.Migrations
{
    public partial class mig7 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Containers",
                newName: "BookNo");

            migrationBuilder.AddColumn<DateTime>(
                name: "ArrivalDate",
                table: "Containers",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DepartureDate",
                table: "Containers",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeparturePortId",
                table: "Containers",
                nullable: true,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "DestinationId",
                table: "Containers",
                nullable: true,
                defaultValue: 0L);

            migrationBuilder.AddColumn<byte>(
                name: "IsArchive",
                table: "Containers",
                nullable: true,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<long>(
                name: "ShippingCompanyId",
                table: "Containers",
                nullable: true,
                defaultValue: 0L);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Containers",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ContainerImages",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreationUserId = table.Column<long>(nullable: true),
                    CreationDate = table.Column<DateTime>(nullable: true),
                    ModificationUserId = table.Column<long>(nullable: true),
                    ModificationDate = table.Column<DateTime>(nullable: true),
                    PreviewImageSrc = table.Column<string>(nullable: true),
                    ThumbnailImageSrc = table.Column<string>(nullable: true),
                    Alt = table.Column<string>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    Path = table.Column<string>(nullable: true),
                    Extintion = table.Column<string>(nullable: true),
                    ContainerId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContainerImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContainerImages_Containers_ContainerId",
                        column: x => x.ContainerId,
                        principalTable: "Containers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ContainerImages_Users_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContainerImages_Users_ModificationUserId",
                        column: x => x.ModificationUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Containers_DeparturePortId",
                table: "Containers",
                column: "DeparturePortId");

            migrationBuilder.CreateIndex(
                name: "IX_Containers_DestinationId",
                table: "Containers",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_Containers_ShippingCompanyId",
                table: "Containers",
                column: "ShippingCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerImages_ContainerId",
                table: "ContainerImages",
                column: "ContainerId");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerImages_CreationUserId",
                table: "ContainerImages",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerImages_ModificationUserId",
                table: "ContainerImages",
                column: "ModificationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Containers_LookupValues_DeparturePortId",
                table: "Containers",
                column: "DeparturePortId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Containers_LookupValues_DestinationId",
                table: "Containers",
                column: "DestinationId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Containers_LookupValues_ShippingCompanyId",
                table: "Containers",
                column: "ShippingCompanyId",
                principalTable: "LookupValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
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
                name: "ContainerImages");

            migrationBuilder.DropIndex(
                name: "IX_Containers_DeparturePortId",
                table: "Containers");

            migrationBuilder.DropIndex(
                name: "IX_Containers_DestinationId",
                table: "Containers");

            migrationBuilder.DropIndex(
                name: "IX_Containers_ShippingCompanyId",
                table: "Containers");

            migrationBuilder.DropColumn(
                name: "ArrivalDate",
                table: "Containers");

            migrationBuilder.DropColumn(
                name: "DepartureDate",
                table: "Containers");

            migrationBuilder.DropColumn(
                name: "DeparturePortId",
                table: "Containers");

            migrationBuilder.DropColumn(
                name: "DestinationId",
                table: "Containers");

            migrationBuilder.DropColumn(
                name: "IsArchive",
                table: "Containers");

            migrationBuilder.DropColumn(
                name: "ShippingCompanyId",
                table: "Containers");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Containers");

            migrationBuilder.RenameColumn(
                name: "BookNo",
                table: "Containers",
                newName: "Description");
        }
    }
}
