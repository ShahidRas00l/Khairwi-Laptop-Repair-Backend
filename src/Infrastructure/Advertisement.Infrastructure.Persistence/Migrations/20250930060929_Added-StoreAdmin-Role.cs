using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Advertisement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedStoreAdminRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "usr",
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedDate", "DisplayName", "Name", "NormalizedName" },
                values: new object[] { 1, null, new DateTime(2025, 6, 29, 11, 0, 22, 58, DateTimeKind.Utc), "StoreAdmin", "StoreAdmin", "StoreAdmin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "usr",
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
