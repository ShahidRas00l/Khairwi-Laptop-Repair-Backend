using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Advertisement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedPurchasesLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TransferredFromStoreId",
                table: "WalkInPurchases",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Discount",
                table: "OrderItems",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalDiscount",
                table: "OrderItems",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "WalkInPurchaseTransferLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WalkInPurchaseId = table.Column<int>(type: "int", nullable: false),
                    FromStoreId = table.Column<int>(type: "int", nullable: false),
                    ToStoreId = table.Column<int>(type: "int", nullable: false),
                    TransferredBy = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    StoreId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalkInPurchaseTransferLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalkInPurchaseTransferLogs_Stores_FromStoreId",
                        column: x => x.FromStoreId,
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WalkInPurchaseTransferLogs_Stores_ToStoreId",
                        column: x => x.ToStoreId,
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WalkInPurchaseTransferLogs_WalkInPurchases_WalkInPurchaseId",
                        column: x => x.WalkInPurchaseId,
                        principalTable: "WalkInPurchases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WalkInPurchases_TransferredFromStoreId",
                table: "WalkInPurchases",
                column: "TransferredFromStoreId");

            migrationBuilder.CreateIndex(
                name: "IX_WalkInPurchaseTransferLogs_FromStoreId_CreatedTime",
                table: "WalkInPurchaseTransferLogs",
                columns: new[] { "FromStoreId", "CreatedTime" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_WalkInPurchaseTransferLogs_ToStoreId_CreatedTime",
                table: "WalkInPurchaseTransferLogs",
                columns: new[] { "ToStoreId", "CreatedTime" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_WalkInPurchaseTransferLogs_WalkInPurchaseId_CreatedTime",
                table: "WalkInPurchaseTransferLogs",
                columns: new[] { "WalkInPurchaseId", "CreatedTime" },
                descending: new[] { false, true });

            migrationBuilder.AddForeignKey(
                name: "FK_WalkInPurchases_Stores_TransferredFromStoreId",
                table: "WalkInPurchases",
                column: "TransferredFromStoreId",
                principalTable: "Stores",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WalkInPurchases_Stores_TransferredFromStoreId",
                table: "WalkInPurchases");

            migrationBuilder.DropTable(
                name: "WalkInPurchaseTransferLogs");

            migrationBuilder.DropIndex(
                name: "IX_WalkInPurchases_TransferredFromStoreId",
                table: "WalkInPurchases");

            migrationBuilder.DropColumn(
                name: "TransferredFromStoreId",
                table: "WalkInPurchases");

            migrationBuilder.DropColumn(
                name: "Discount",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "TotalDiscount",
                table: "OrderItems");
        }
    }
}
