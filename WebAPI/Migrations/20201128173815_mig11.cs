using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPI.Migrations
{
    public partial class mig11 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                table: "Users",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CreationUserId",
                table: "Users",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModificationDate",
                table: "Users",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ModificationUserId",
                table: "Users",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_CreationUserId",
                table: "Users",
                column: "CreationUserId",
                unique: true,
                filter: "[CreationUserId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Users_CreationUserId",
                table: "Users",
                column: "CreationUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Users_CreationUserId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_CreationUserId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreationUserId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ModificationDate",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ModificationUserId",
                table: "Users");
        }
    }
}
