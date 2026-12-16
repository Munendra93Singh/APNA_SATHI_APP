using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApnaSathi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixFamilyGroupOwnerRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FamilyGroups_Users_OwnerId",
                table: "FamilyGroups");

            migrationBuilder.DropIndex(
                name: "IX_FamilyGroups_OwnerId",
                table: "FamilyGroups");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "FamilyGroups");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyGroups_OwnerUserId",
                table: "FamilyGroups",
                column: "OwnerUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_FamilyGroups_Users_OwnerUserId",
                table: "FamilyGroups",
                column: "OwnerUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FamilyGroups_Users_OwnerUserId",
                table: "FamilyGroups");

            migrationBuilder.DropIndex(
                name: "IX_FamilyGroups_OwnerUserId",
                table: "FamilyGroups");

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                table: "FamilyGroups",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_FamilyGroups_OwnerId",
                table: "FamilyGroups",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_FamilyGroups_Users_OwnerId",
                table: "FamilyGroups",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
