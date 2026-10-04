using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Advertisement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedTransferedByUserCoulumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_WalkInPurchaseTransferLogs_TransferredBy",
                table: "WalkInPurchaseTransferLogs",
                column: "TransferredBy");

            migrationBuilder.AddForeignKey(
                name: "FK_WalkInPurchaseTransferLogs_Users_TransferredBy",
                table: "WalkInPurchaseTransferLogs",
                column: "TransferredBy",
                principalSchema: "usr",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WalkInPurchaseTransferLogs_Users_TransferredBy",
                table: "WalkInPurchaseTransferLogs");

            migrationBuilder.DropIndex(
                name: "IX_WalkInPurchaseTransferLogs_TransferredBy",
                table: "WalkInPurchaseTransferLogs");
        }
    }
}
