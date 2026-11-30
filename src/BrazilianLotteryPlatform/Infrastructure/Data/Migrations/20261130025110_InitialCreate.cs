using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BrazilianLotteryPlatform.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LotteryConfigs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    MinNumbersPerGame = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxNumbersPerGame = table.Column<int>(type: "INTEGER", nullable: false),
                    MinValue = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxValue = table.Column<int>(type: "INTEGER", nullable: false),
                    BasePrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    MinBins = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxBins = table.Column<int>(type: "INTEGER", nullable: false),
                    MinParity = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxParity = table.Column<int>(type: "INTEGER", nullable: false),
                    MinRepetition = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxRepetition = table.Column<int>(type: "INTEGER", nullable: false),
                    MinSum = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxSum = table.Column<int>(type: "INTEGER", nullable: false),
                    RecentWindowSize = table.Column<int>(type: "INTEGER", nullable: false),
                    Lambda = table.Column<double>(type: "REAL", nullable: false),
                    Alpha = table.Column<double>(type: "REAL", nullable: false),
                    Beta = table.Column<double>(type: "REAL", nullable: false),
                    Gamma = table.Column<double>(type: "REAL", nullable: false),
                    GapEpsilon = table.Column<double>(type: "REAL", nullable: false),
                    Delta = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LotteryConfigs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LotteryHistories",
                columns: table => new
                {
                    LotteryConfigId = table.Column<string>(type: "TEXT", nullable: false),
                    Draw = table.Column<int>(type: "INTEGER", nullable: false),
                    Numbers = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LotteryHistories", x => new { x.LotteryConfigId, x.Draw });
                    table.ForeignKey(
                        name: "FK_LotteryHistories_LotteryConfigs_LotteryConfigId",
                        column: x => x.LotteryConfigId,
                        principalTable: "LotteryConfigs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "LotteryConfigs",
                columns: new[] { "Id", "Alpha", "BasePrice", "Beta", "Delta", "Gamma", "GapEpsilon", "Lambda", "MaxBins", "MaxNumbersPerGame", "MaxParity", "MaxRepetition", "MaxSum", "MaxValue", "MinBins", "MinNumbersPerGame", "MinParity", "MinRepetition", "MinSum", "MinValue", "Name", "RecentWindowSize" },
                values: new object[,]
                {
                    { "lotofacil", 1.5874999999999999, 3.50m, 0.80000000000000004, 1.0, 2.2000000000000002, 1.27, 0.65000000000000002, 1, 20, 8, 10, 213, 25, 1, 15, 7, 8, 177, 1, "Loto Facil", 588 },
                    { "mega-sena", 1.6000000000000001, 6.00m, 1.3999999999999999, 1.0, 1.3, 1.2, 0.76000000000000001, 5, 20, 4, 1, 223, 60, 4, 6, 2, 0, 143, 1, "Mega-Sena", 296 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LotteryHistories");

            migrationBuilder.DropTable(
                name: "LotteryConfigs");
        }
    }
}
