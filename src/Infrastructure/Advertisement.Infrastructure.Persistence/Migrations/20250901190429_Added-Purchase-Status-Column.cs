using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Advertisement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedPurchaseStatusColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "WalkInPurchases",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "WalkInPurchases");
        }
    }
}
