using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PrescriptionApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Prescriptions",
                columns: table => new
                {
                    PrescriptionId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MedicationName = table.Column<string>(type: "TEXT", nullable: false),
                    FillStatus = table.Column<string>(type: "TEXT", nullable: false),
                    Cost = table.Column<double>(type: "REAL", nullable: false),
                    RequestTime = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescriptions", x => x.PrescriptionId);
                });

            migrationBuilder.InsertData(
                table: "Prescriptions",
                columns: new[] { "PrescriptionId", "Cost", "FillStatus", "MedicationName", "RequestTime" },
                values: new object[,]
                {
                    { 1, 12.06, "Filled", "Atorvastatin", new DateTime(2025, 1, 8, 18, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 8.8800000000000008, "Pending", "Simvastatin", new DateTime(2025, 2, 12, 4, 20, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 9.3399999999999999, "New", "Omeprazole", new DateTime(2025, 3, 11, 7, 25, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 13.109999999999999, "Pending", "Losartan", new DateTime(2025, 1, 21, 3, 10, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 11.109999999999999, "Filled", "Sertraline", new DateTime(2025, 3, 11, 4, 15, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Prescriptions");
        }
    }
}
