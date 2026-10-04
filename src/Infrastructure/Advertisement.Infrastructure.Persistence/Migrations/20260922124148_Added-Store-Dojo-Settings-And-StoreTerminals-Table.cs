using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Advertisement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedStoreDojoSettingsAndStoreTerminalsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApiKey",
                table: "Stores",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResellerId",
                table: "Stores",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoftwareHouseId",
                table: "Stores",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "StoreTerminals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DojoTerminalId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    StoreId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreTerminals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StoreTerminals_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_StoreTerminals_DojoTerminalId",
                table: "StoreTerminals",
                column: "DojoTerminalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StoreTerminals_StoreId",
                table: "StoreTerminals",
                column: "StoreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StoreTerminals");

            migrationBuilder.DropColumn(
                name: "ApiKey",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "ResellerId",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "SoftwareHouseId",
                table: "Stores");
        }
    }
}
