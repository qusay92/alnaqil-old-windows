using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPI.Migrations
{
    public partial class mig1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Lookups",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: false),
                    Code = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lookups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LookupValues",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: false),
                    Code = table.Column<string>(nullable: true),
                    LookupId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LookupValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LookupValues_Lookups_LookupId",
                        column: x => x.LookupId,
                        principalTable: "Lookups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "AutoImages",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreationUserId = table.Column<long>(nullable: true),
                    CreationDate = table.Column<DateTime>(nullable: true),
                    ModificationUserId = table.Column<long>(nullable: true),
                    ModificationDate = table.Column<DateTime>(nullable: true),
                    Image = table.Column<byte[]>(nullable: false),
                    AutoId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutoImages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Autos",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreationUserId = table.Column<long>(nullable: true),
                    CreationDate = table.Column<DateTime>(nullable: true),
                    ModificationUserId = table.Column<long>(nullable: true),
                    ModificationDate = table.Column<DateTime>(nullable: true),
                    Name = table.Column<string>(nullable: false),
                    BrandId = table.Column<long>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    Model = table.Column<string>(nullable: true),
                    VinNo = table.Column<string>(nullable: true),
                    Type = table.Column<int>(nullable: false),
                    Color = table.Column<string>(nullable: true),
                    Engine = table.Column<string>(nullable: true),
                    Lot = table.Column<string>(nullable: true),
                    CarType = table.Column<int>(nullable: false),
                    CarName = table.Column<string>(nullable: true),
                    BuyingAccountId = table.Column<long>(nullable: true),
                    RemainingPayment = table.Column<decimal>(nullable: true),
                    BuyerId = table.Column<long>(nullable: true),
                    LoadPortId = table.Column<long>(nullable: false),
                    AuctionId = table.Column<long>(nullable: false),
                    CityId = table.Column<long>(nullable: false),
                    DestinationId = table.Column<long>(nullable: false),
                    ContainerId = table.Column<long>(nullable: true),
                    BuyDate = table.Column<DateTime>(nullable: false),
                    ArrivalDate = table.Column<DateTime>(nullable: true),
                    CarStatus = table.Column<int>(nullable: false),
                    PaperStatus = table.Column<int>(nullable: true),
                    DisplayStatus = table.Column<int>(nullable: false),
                    IsArchive = table.Column<byte>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Autos_LookupValues_AuctionId",
                        column: x => x.AuctionId,
                        principalTable: "LookupValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Autos_LookupValues_BrandId",
                        column: x => x.BrandId,
                        principalTable: "LookupValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Autos_LookupValues_CityId",
                        column: x => x.CityId,
                        principalTable: "LookupValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Autos_LookupValues_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "LookupValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Autos_LookupValues_LoadPortId",
                        column: x => x.LoadPortId,
                        principalTable: "LookupValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: false),
                    Password = table.Column<string>(nullable: false),
                    Type = table.Column<int>(nullable: false),
                    GroupId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Containers",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreationUserId = table.Column<long>(nullable: true),
                    CreationDate = table.Column<DateTime>(nullable: true),
                    ModificationUserId = table.Column<long>(nullable: true),
                    ModificationDate = table.Column<DateTime>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    SerialNumber = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Containers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Containers_Users_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Containers_Users_ModificationUserId",
                        column: x => x.ModificationUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Programs",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreationUserId = table.Column<long>(nullable: true),
                    CreationDate = table.Column<DateTime>(nullable: true),
                    ModificationUserId = table.Column<long>(nullable: true),
                    ModificationDate = table.Column<DateTime>(nullable: true),
                    Name = table.Column<string>(nullable: false),
                    Type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Programs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Programs_Users_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Programs_Users_ModificationUserId",
                        column: x => x.ModificationUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: false),
                    Type = table.Column<int>(nullable: false),
                    ProgramId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Groups_Programs_ProgramId",
                        column: x => x.ProgramId,
                        principalTable: "Programs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AutoImages_AutoId",
                table: "AutoImages",
                column: "AutoId");

            migrationBuilder.CreateIndex(
                name: "IX_AutoImages_CreationUserId",
                table: "AutoImages",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AutoImages_ModificationUserId",
                table: "AutoImages",
                column: "ModificationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_AuctionId",
                table: "Autos",
                column: "AuctionId");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_BrandId",
                table: "Autos",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_BuyerId",
                table: "Autos",
                column: "BuyerId");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_CityId",
                table: "Autos",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_ContainerId",
                table: "Autos",
                column: "ContainerId");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_CreationUserId",
                table: "Autos",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_DestinationId",
                table: "Autos",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_LoadPortId",
                table: "Autos",
                column: "LoadPortId");

            migrationBuilder.CreateIndex(
                name: "IX_Autos_ModificationUserId",
                table: "Autos",
                column: "ModificationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Containers_CreationUserId",
                table: "Containers",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Containers_ModificationUserId",
                table: "Containers",
                column: "ModificationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_ProgramId",
                table: "Groups",
                column: "ProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_LookupValues_LookupId",
                table: "LookupValues",
                column: "LookupId");

            migrationBuilder.CreateIndex(
                name: "IX_Programs_CreationUserId",
                table: "Programs",
                column: "CreationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Programs_ModificationUserId",
                table: "Programs",
                column: "ModificationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_GroupId",
                table: "Users",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_AutoImages_Autos_AutoId",
                table: "AutoImages",
                column: "AutoId",
                principalTable: "Autos",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_AutoImages_Users_CreationUserId",
                table: "AutoImages",
                column: "CreationUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AutoImages_Users_ModificationUserId",
                table: "AutoImages",
                column: "ModificationUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Autos_Users_BuyerId",
                table: "Autos",
                column: "BuyerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Autos_Users_CreationUserId",
                table: "Autos",
                column: "CreationUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Autos_Users_ModificationUserId",
                table: "Autos",
                column: "ModificationUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Autos_Containers_ContainerId",
                table: "Autos",
                column: "ContainerId",
                principalTable: "Containers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Groups_GroupId",
                table: "Users",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Programs_Users_CreationUserId",
                table: "Programs");

            migrationBuilder.DropForeignKey(
                name: "FK_Programs_Users_ModificationUserId",
                table: "Programs");

            migrationBuilder.DropTable(
                name: "AutoImages");

            migrationBuilder.DropTable(
                name: "Autos");

            migrationBuilder.DropTable(
                name: "LookupValues");

            migrationBuilder.DropTable(
                name: "Containers");

            migrationBuilder.DropTable(
                name: "Lookups");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "Programs");
        }
    }
}
