using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GridIronInsight.App.Migrations
{
    /// <inheritdoc />
    public partial class AddGamesAndStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    GameId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GameDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Opponent = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    HomeOrAway = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    TeamScore = table.Column<int>(type: "INTEGER", nullable: false),
                    OpponentScore = table.Column<int>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    TeamId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.GameId);
                    table.ForeignKey(
                        name: "FK_Games_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "TeamId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlayerStats",
                columns: table => new
                {
                    PlayerStatsId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Season = table.Column<string>(type: "TEXT", nullable: false),
                    PassingYards = table.Column<int>(type: "INTEGER", nullable: false),
                    PassingTouchdowns = table.Column<int>(type: "INTEGER", nullable: false),
                    Interceptions = table.Column<int>(type: "INTEGER", nullable: false),
                    RushingYards = table.Column<int>(type: "INTEGER", nullable: false),
                    RushingTouchdowns = table.Column<int>(type: "INTEGER", nullable: false),
                    ReceivingYards = table.Column<int>(type: "INTEGER", nullable: false),
                    ReceivingTouchdowns = table.Column<int>(type: "INTEGER", nullable: false),
                    Receptions = table.Column<int>(type: "INTEGER", nullable: false),
                    Tackles = table.Column<int>(type: "INTEGER", nullable: false),
                    Sacks = table.Column<int>(type: "INTEGER", nullable: false),
                    ForcedFumbles = table.Column<int>(type: "INTEGER", nullable: false),
                    Interceptions_Defense = table.Column<int>(type: "INTEGER", nullable: false),
                    FieldGoalsMade = table.Column<int>(type: "INTEGER", nullable: false),
                    FieldGoalsAttempted = table.Column<int>(type: "INTEGER", nullable: false),
                    ExtraPointsMade = table.Column<int>(type: "INTEGER", nullable: false),
                    ExtraPointsAttempted = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerStats", x => x.PlayerStatsId);
                    table.ForeignKey(
                        name: "FK_PlayerStats_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "PlayerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GamePlayerStats",
                columns: table => new
                {
                    GamePlayerStatsId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GameId = table.Column<int>(type: "INTEGER", nullable: false),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    PassingYards = table.Column<int>(type: "INTEGER", nullable: false),
                    RushingYards = table.Column<int>(type: "INTEGER", nullable: false),
                    ReceivingYards = table.Column<int>(type: "INTEGER", nullable: false),
                    Touchdowns = table.Column<int>(type: "INTEGER", nullable: false),
                    Tackles = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GamePlayerStats", x => x.GamePlayerStatsId);
                    table.ForeignKey(
                        name: "FK_GamePlayerStats_Games_GameId",
                        column: x => x.GameId,
                        principalTable: "Games",
                        principalColumn: "GameId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GamePlayerStats_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "PlayerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GamePlayerStats_GameId",
                table: "GamePlayerStats",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_GamePlayerStats_PlayerId",
                table: "GamePlayerStats",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_Games_TeamId",
                table: "Games",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerStats_PlayerId",
                table: "PlayerStats",
                column: "PlayerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GamePlayerStats");

            migrationBuilder.DropTable(
                name: "PlayerStats");

            migrationBuilder.DropTable(
                name: "Games");
        }
    }
}
