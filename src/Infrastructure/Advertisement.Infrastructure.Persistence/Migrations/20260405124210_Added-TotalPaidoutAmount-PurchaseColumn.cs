using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Advertisement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedTotalPaidoutAmountPurchaseColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TotalPaidOutAmount",
                table: "WalkInPurchases",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "PurchaseId",
                table: "PaidOuts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaidOuts_PurchaseId",
                table: "PaidOuts",
                column: "PurchaseId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaidOuts_WalkInPurchases_PurchaseId",
                table: "PaidOuts",
                column: "PurchaseId",
                principalTable: "WalkInPurchases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaidOuts_WalkInPurchases_PurchaseId",
                table: "PaidOuts");

            migrationBuilder.DropIndex(
                name: "IX_PaidOuts_PurchaseId",
                table: "PaidOuts");

            migrationBuilder.DropColumn(
                name: "TotalPaidOutAmount",
                table: "WalkInPurchases");

            migrationBuilder.DropColumn(
                name: "PurchaseId",
                table: "PaidOuts");
        }
    }
}
