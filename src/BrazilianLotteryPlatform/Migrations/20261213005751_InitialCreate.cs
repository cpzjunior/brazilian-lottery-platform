using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrazilianLotteryPlatform.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "LotteryConfigs",
                keyColumn: "Id",
                keyValue: "lotofacil",
                columns: new[] { "Lambda", "MinRepetition", "RecentWindowSize" },
                values: new object[] { 0.45000000000000001, 6, 400 });

            migrationBuilder.UpdateData(
                table: "LotteryConfigs",
                keyColumn: "Id",
                keyValue: "mega-sena",
                columns: new[] { "Lambda", "RecentWindowSize" },
                values: new object[] { 0.55000000000000004, 270 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "LotteryConfigs",
                keyColumn: "Id",
                keyValue: "lotofacil",
                columns: new[] { "Lambda", "MinRepetition", "RecentWindowSize" },
                values: new object[] { 0.65000000000000002, 8, 300 });

            migrationBuilder.UpdateData(
                table: "LotteryConfigs",
                keyColumn: "Id",
                keyValue: "mega-sena",
                columns: new[] { "Lambda", "RecentWindowSize" },
                values: new object[] { 0.75, 300 });
        }
    }
}
