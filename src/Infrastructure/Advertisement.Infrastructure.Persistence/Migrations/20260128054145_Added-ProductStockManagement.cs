using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Advertisement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedProductStockManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductStocks_Transactions_TransactionId",
                table: "ProductStocks");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_ProductId",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_ProductStocks_ProductId",
                table: "ProductStocks");

            migrationBuilder.DropIndex(
                name: "IX_ProductStocks_TransactionId",
                table: "ProductStocks");

            migrationBuilder.DropColumn(
                name: "SellingPrice",
                table: "ProductStocks");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                table: "ProductStocks");

            migrationBuilder.AddColumn<int>(
                name: "ProductStockId",
                table: "StockAdjustments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "StockAdjustments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TargetPurchaseDate",
                table: "StockAdjustments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                table: "ProductStocks",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PurchaseDate",
                table: "DeviceLogs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_ProductId_AdjustmentDateTime",
                table: "StockAdjustments",
                columns: new[] { "ProductId", "AdjustmentDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_ProductStockId",
                table: "StockAdjustments",
                column: "ProductStockId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_TargetPurchaseDate",
                table: "StockAdjustments",
                column: "TargetPurchaseDate");

            migrationBuilder.CreateIndex(
                name: "IX_ProductStocks_InvoiceNumber",
                table: "ProductStocks",
                column: "InvoiceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ProductStocks_ProductId_PurchasedDate",
                table: "ProductStocks",
                columns: new[] { "ProductId", "PurchasedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_DeviceLogs_PurchaseDate",
                table: "DeviceLogs",
                column: "PurchaseDate");

            migrationBuilder.AddForeignKey(
                name: "FK_StockAdjustments_ProductStocks_ProductStockId",
                table: "StockAdjustments",
                column: "ProductStockId",
                principalTable: "ProductStocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockAdjustments_ProductStocks_ProductStockId",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_ProductId_AdjustmentDateTime",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_ProductStockId",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_TargetPurchaseDate",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_ProductStocks_InvoiceNumber",
                table: "ProductStocks");

            migrationBuilder.DropIndex(
                name: "IX_ProductStocks_ProductId_PurchasedDate",
                table: "ProductStocks");

            migrationBuilder.DropIndex(
                name: "IX_DeviceLogs_PurchaseDate",
                table: "DeviceLogs");

            migrationBuilder.DropColumn(
                name: "ProductStockId",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "TargetPurchaseDate",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "InvoiceNumber",
                table: "ProductStocks");

            migrationBuilder.DropColumn(
                name: "PurchaseDate",
                table: "DeviceLogs");

            migrationBuilder.AddColumn<decimal>(
                name: "SellingPrice",
                table: "ProductStocks",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TransactionId",
                table: "ProductStocks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_ProductId",
                table: "StockAdjustments",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductStocks_ProductId",
                table: "ProductStocks",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductStocks_TransactionId",
                table: "ProductStocks",
                column: "TransactionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductStocks_Transactions_TransactionId",
                table: "ProductStocks",
                column: "TransactionId",
                principalTable: "Transactions",
                principalColumn: "Id");
        }
    }
}
