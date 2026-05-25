using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieAppTp2.Migrations
{
    /// <inheritdoc />
    public partial class SeedNouveauxFilms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("0389537c-ce9a-4ee3-bfbf-3c70d4a27b79"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("0f603159-8f77-49c4-ad58-12e745e6ca5a"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("a92a81fe-29fe-4999-91b2-ff543bad6556"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("db920b5e-cb0a-4f3e-9eb2-bfdd8399b926"));

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("6b4bff6c-4cf8-40ed-a94b-1cb95b99bbc5"), "Action" },
                    { new Guid("8f1e5116-e1cc-4f8f-b145-e459a9ebd231"), "Family" },
                    { new Guid("cdc6332b-9978-4067-9b39-6165f8ef10ec"), "Romance" },
                    { new Guid("e93eb740-668d-459a-b7fc-eea0251483c6"), "Thriller" }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 3, "Inception" },
                    { 4, "The Dark Knight" },
                    { 5, "Interstellar" },
                    { 6, "Pulp Fiction" },
                    { 7, "The Matrix" },
                    { 8, "Forrest Gump" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("6b4bff6c-4cf8-40ed-a94b-1cb95b99bbc5"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("8f1e5116-e1cc-4f8f-b145-e459a9ebd231"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("cdc6332b-9978-4067-9b39-6165f8ef10ec"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("e93eb740-668d-459a-b7fc-eea0251483c6"));

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("0389537c-ce9a-4ee3-bfbf-3c70d4a27b79"), "Thriller" },
                    { new Guid("0f603159-8f77-49c4-ad58-12e745e6ca5a"), "Romance" },
                    { new Guid("a92a81fe-29fe-4999-91b2-ff543bad6556"), "Action" },
                    { new Guid("db920b5e-cb0a-4f3e-9eb2-bfdd8399b926"), "Family" }
                });
        }
    }
}
