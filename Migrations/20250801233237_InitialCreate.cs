using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebAppHabitudesModeAgent.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Habitudes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Frequence = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DerniereSaisie = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habitudes", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Habitudes",
                columns: new[] { "Id", "DerniereSaisie", "Frequence", "Nom", "Notes" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 7, 31, 19, 32, 35, 683, DateTimeKind.Local).AddTicks(6354), "Quotidien", "Faire du sport", "30 minutes d'exercice minimum" },
                    { 2, new DateTime(2025, 7, 30, 19, 32, 35, 683, DateTimeKind.Local).AddTicks(6422), "Quotidien", "Méditation", "10 minutes de méditation le matin" },
                    { 3, new DateTime(2025, 7, 31, 19, 32, 35, 683, DateTimeKind.Local).AddTicks(6425), "Quotidien", "Lecture", "Lire au moins 20 pages par jour" },
                    { 4, new DateTime(2025, 8, 1, 19, 32, 35, 683, DateTimeKind.Local).AddTicks(6427), "Quotidien", "Boire de l'eau", "8 verres d'eau par jour" },
                    { 5, new DateTime(2025, 7, 29, 19, 32, 35, 683, DateTimeKind.Local).AddTicks(6429), "Hebdomadaire", "Apprendre une langue", "Pratiquer 30 minutes de français" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Habitudes");
        }
    }
}
