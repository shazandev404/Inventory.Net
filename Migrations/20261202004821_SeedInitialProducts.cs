using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InventoryApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "CreatedAt", "Name", "Price", "QuantityInStock", "ReorderLevel", "SKU" },
                values: new object[,]
                {
                    { 1, "Electronics", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Flag", 9.9900000000000002, 50, 10, "SKU001" },
                    { 2, "Accessories", new DateTime(2026, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "USB-c Cable", 19.989999999999998, 30, 5, "SKU002" },
                    { 3, "Home", new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Desk Lamp", 29.989999999999998, 20, 2, "SKU003" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
