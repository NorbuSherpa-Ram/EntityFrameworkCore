using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EntityFrameworkCore.Data.Migrations;

/// <inheritdoc />
public partial class _20261226143437_DefaultDataMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Coaches",
            columns: new[] { "Id", "Name", "TeamId" },
            values: new object[,]
            {
                { 1, "Jurgen Klopp", null },
                { 2, "Pep Guardiola", null },
                { 3, "Carlo Ancelotti", null },
                { 4, "Zinedine Zidane", null },
                { 5, "Jose Mourinho", null }
            });

        migrationBuilder.InsertData(
            table: "Leagues",
            columns: new[] { "Id", "LeagueName" },
            values: new object[,]
            {
                { 1, "English Premier League" },
                { 2, "La Liga" },
                { 3, "Bundesliga" }
            });

        migrationBuilder.InsertData(
            table: "Teams",
            columns: new[] { "Id", "LeagueId", "TeamName" },
            values: new object[,]
            {
                { 1, 1, "Manchester United" },
                { 2, 1, "Liverpool" },
                { 3, 2, "Real Madrid" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Coaches",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Coaches",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Coaches",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Coaches",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Coaches",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Leagues",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Teams",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Teams",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Teams",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Leagues",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Leagues",
            keyColumn: "Id",
            keyValue: 2);
    }
}
