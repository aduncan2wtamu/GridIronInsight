using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GridIronInsight.App.Migrations
{
    /// <inheritdoc />
    public partial class AddGamePlayerStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Touchdowns",
                table: "GamePlayerStats",
                newName: "RushingTouchdowns");

            migrationBuilder.AddColumn<int>(
                name: "ForcedFumbles",
                table: "GamePlayerStats",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Interceptions",
                table: "GamePlayerStats",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Interceptions_Defense",
                table: "GamePlayerStats",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PassingTouchdowns",
                table: "GamePlayerStats",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ReceivingTouchdowns",
                table: "GamePlayerStats",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Receptions",
                table: "GamePlayerStats",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RushingAttempts",
                table: "GamePlayerStats",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Sacks",
                table: "GamePlayerStats",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ForcedFumbles",
                table: "GamePlayerStats");

            migrationBuilder.DropColumn(
                name: "Interceptions",
                table: "GamePlayerStats");

            migrationBuilder.DropColumn(
                name: "Interceptions_Defense",
                table: "GamePlayerStats");

            migrationBuilder.DropColumn(
                name: "PassingTouchdowns",
                table: "GamePlayerStats");

            migrationBuilder.DropColumn(
                name: "ReceivingTouchdowns",
                table: "GamePlayerStats");

            migrationBuilder.DropColumn(
                name: "Receptions",
                table: "GamePlayerStats");

            migrationBuilder.DropColumn(
                name: "RushingAttempts",
                table: "GamePlayerStats");

            migrationBuilder.DropColumn(
                name: "Sacks",
                table: "GamePlayerStats");

            migrationBuilder.RenameColumn(
                name: "RushingTouchdowns",
                table: "GamePlayerStats",
                newName: "Touchdowns");
        }
    }
}
