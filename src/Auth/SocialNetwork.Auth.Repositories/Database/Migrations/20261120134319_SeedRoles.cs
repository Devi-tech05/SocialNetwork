using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SocialNetwork.Auth.Repositories.Database.Migrations
{
    /// <inheritdoc />
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "auth",
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("6f1c8a52-3b7e-4d0a-9c41-2e5a7b9d1f01"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Regular user", "User", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("6f1c8a52-3b7e-4d0a-9c41-2e5a7b9d1f02"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Super administrator", "SuperAdmin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "auth",
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("6f1c8a52-3b7e-4d0a-9c41-2e5a7b9d1f01"));

            migrationBuilder.DeleteData(
                schema: "auth",
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("6f1c8a52-3b7e-4d0a-9c41-2e5a7b9d1f02"));
        }
    }
}
