using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApnaSathi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class VoiceFirstLedgerWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanRepayments_Loans_LoanId",
                table: "LoanRepayments");

            migrationBuilder.AddColumn<Guid>(
                name: "AssistantActionId",
                table: "Transactions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SourceReminderId",
                table: "Notifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DueDate",
                table: "Loans",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "AssistantActionId",
                table: "Loans",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssistantActionId",
                table: "LifeReminders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "LifeReminders",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "Pending");

            migrationBuilder.CreateTable(
                name: "AIActionApprovals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Decision = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    DecisionAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIActionApprovals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AIActionApprovals_AIActionRequests_ActionRequestId",
                        column: x => x.ActionRequestId,
                        principalTable: "AIActionRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AIActionApprovals_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_AssistantActionId",
                table: "Transactions",
                column: "AssistantActionId",
                unique: true,
                filter: "[AssistantActionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_SourceReminderId",
                table: "Notifications",
                column: "SourceReminderId",
                unique: true,
                filter: "[SourceReminderId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Loans_AssistantActionId",
                table: "Loans",
                column: "AssistantActionId",
                unique: true,
                filter: "[AssistantActionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LifeReminders_AssistantActionId",
                table: "LifeReminders",
                column: "AssistantActionId",
                unique: true,
                filter: "[AssistantActionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AIActionApprovals_ActionRequestId",
                table: "AIActionApprovals",
                column: "ActionRequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AIActionApprovals_UserId",
                table: "AIActionApprovals",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanRepayments_Loans_LoanId",
                table: "LoanRepayments",
                column: "LoanId",
                principalTable: "Loans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanRepayments_Loans_LoanId",
                table: "LoanRepayments");

            migrationBuilder.DropTable(
                name: "AIActionApprovals");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_AssistantActionId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_SourceReminderId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Loans_AssistantActionId",
                table: "Loans");

            migrationBuilder.DropIndex(
                name: "IX_LifeReminders_AssistantActionId",
                table: "LifeReminders");

            migrationBuilder.DropColumn(
                name: "AssistantActionId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "SourceReminderId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "AssistantActionId",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "AssistantActionId",
                table: "LifeReminders");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "LifeReminders");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DueDate",
                table: "Loans",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LoanRepayments_Loans_LoanId",
                table: "LoanRepayments",
                column: "LoanId",
                principalTable: "Loans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
