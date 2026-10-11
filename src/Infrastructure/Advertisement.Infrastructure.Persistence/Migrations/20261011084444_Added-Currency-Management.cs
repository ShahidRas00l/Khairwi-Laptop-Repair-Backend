using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Advertisement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedCurrencyManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrencyId",
                table: "Stores",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Currencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Symbol = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currencies", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Currencies",
                columns: new[] { "Id", "Code", "IsActive", "Name", "Symbol" },
                values: new object[,]
                {
                    { 1, "GBP", true, "British Pound", "£" },
                    { 2, "PKR", true, "Pakistani Rupee", "Rs" },
                    { 3, "USD", true, "US Dollar", "$" },
                    { 4, "EUR", true, "Euro", "€" },
                    { 5, "AED", true, "UAE Dirham", "AED" },
                    { 6, "SAR", true, "Saudi Riyal", "SAR" },
                    { 7, "INR", true, "Indian Rupee", "₹" },
                    { 8, "CAD", true, "Canadian Dollar", "CA$" },
                    { 9, "AUD", true, "Australian Dollar", "A$" },
                    { 10, "TRY", true, "Turkish Lira", "₺" },
                    { 11, "BDT", true, "Bangladeshi Taka", "৳" },
                    { 12, "NPR", true, "Nepalese Rupee", "Rs" }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Name" },
                values: new object[] { 19, "Currencies" });

            migrationBuilder.CreateIndex(
                name: "IX_Stores_CurrencyId",
                table: "Stores",
                column: "CurrencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Stores_Currencies_CurrencyId",
                table: "Stores",
                column: "CurrencyId",
                principalTable: "Currencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stores_Currencies_CurrencyId",
                table: "Stores");

            migrationBuilder.DropTable(
                name: "Currencies");

            migrationBuilder.DropIndex(
                name: "IX_Stores_CurrencyId",
                table: "Stores");

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DropColumn(
                name: "CurrencyId",
                table: "Stores");
        }
    }
}
