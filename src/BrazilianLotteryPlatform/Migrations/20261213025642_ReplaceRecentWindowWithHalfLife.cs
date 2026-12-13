using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrazilianLotteryPlatform.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceRecentWindowWithHalfLife : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RecentWindowSize",
                table: "LotteryConfigs",
                newName: "RecentHalfLife");

            migrationBuilder.UpdateData(
                table: "LotteryConfigs",
                keyColumn: "Id",
                keyValue: "lotofacil",
                column: "RecentHalfLife",
                value: 140);

            migrationBuilder.UpdateData(
                table: "LotteryConfigs",
                keyColumn: "Id",
                keyValue: "mega-sena",
                column: "RecentHalfLife",
                value: 300);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RecentHalfLife",
                table: "LotteryConfigs",
                newName: "RecentWindowSize");

            migrationBuilder.UpdateData(
                table: "LotteryConfigs",
                keyColumn: "Id",
                keyValue: "lotofacil",
                column: "RecentWindowSize",
                value: 400);

            migrationBuilder.UpdateData(
                table: "LotteryConfigs",
                keyColumn: "Id",
                keyValue: "mega-sena",
                column: "RecentWindowSize",
                value: 270);
        }
    }
}
