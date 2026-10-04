using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Advertisement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedDeviceLogsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DeviceLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<int>(type: "int", nullable: false),
                    ReferenceId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LoggedBy = table.Column<int>(type: "int", nullable: false),
                    LoggedByName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LoggedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    StoreId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceLogs_Products_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeviceLogs_Users_LoggedBy",
                        column: x => x.LoggedBy,
                        principalSchema: "usr",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeviceLogs_DeviceId_LoggedAt",
                table: "DeviceLogs",
                columns: new[] { "DeviceId", "LoggedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_DeviceLogs_LoggedBy",
                table: "DeviceLogs",
                column: "LoggedBy");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceLogs_StoreId",
                table: "DeviceLogs",
                column: "StoreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeviceLogs");
        }
    }
}
