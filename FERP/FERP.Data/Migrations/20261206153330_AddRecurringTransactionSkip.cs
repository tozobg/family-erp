using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FERP.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRecurringTransactionSkip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RecurringTransactionSkips",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecurringTransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OccurrenceDate = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecurringTransactionSkips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecurringTransactionSkips_RecurringTransactions_RecurringTransactionId",
                        column: x => x.RecurringTransactionId,
                        principalTable: "RecurringTransactions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecurringTransactionSkips_RecurringTransactionId_OccurrenceDate",
                table: "RecurringTransactionSkips",
                columns: new[] { "RecurringTransactionId", "OccurrenceDate" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecurringTransactionSkips");
        }
    }
}
