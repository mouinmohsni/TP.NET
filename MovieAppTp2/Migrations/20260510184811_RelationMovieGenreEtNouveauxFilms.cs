using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieAppTp2.Migrations
{
    /// <inheritdoc />
    public partial class RelationMovieGenreEtNouveauxFilms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<Guid>(
                name: "GenreId",
                table: "Movies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("22c2d211-b11c-4c4b-7788-e112cb925333"), "Animation" },
                    { new Guid("55d5e532-a22d-4d5c-8899-f112cb925444"), "Drame" },
                    { new Guid("79e6f638-d7e7-4f63-8365-f172cb925381"), "Science Fiction" },
                    { new Guid("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285"), "Action" }
                });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "GenreId", "Name" },
                values: new object[] { new Guid("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285"), "Gladiator" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "GenreId", "Name" },
                values: new object[] { new Guid("79e6f638-d7e7-4f63-8365-f172cb925381"), "Inception" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "GenreId", "Name" },
                values: new object[] { new Guid("55d5e532-a22d-4d5c-8899-f112cb925444"), "The Godfather" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "GenreId", "Name" },
                values: new object[] { new Guid("22c2d211-b11c-4c4b-7788-e112cb925333"), "Toy Story" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "GenreId", "Name" },
                values: new object[] { new Guid("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285"), "The Dark Knight" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "GenreId", "Name" },
                values: new object[] { new Guid("79e6f638-d7e7-4f63-8365-f172cb925381"), "Interstellar" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "GenreId", "Name" },
                values: new object[] { new Guid("55d5e532-a22d-4d5c-8899-f112cb925444"), "Parasite" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "GenreId", "Name" },
                values: new object[] { new Guid("22c2d211-b11c-4c4b-7788-e112cb925333"), "Spider-Man: Into the Spider-Verse" });

            migrationBuilder.CreateIndex(
                name: "IX_Movies_GenreId",
                table: "Movies",
                column: "GenreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies");

            migrationBuilder.DropIndex(
                name: "IX_Movies_GenreId",
                table: "Movies");

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("22c2d211-b11c-4c4b-7788-e112cb925333"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("55d5e532-a22d-4d5c-8899-f112cb925444"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("79e6f638-d7e7-4f63-8365-f172cb925381"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285"));

            migrationBuilder.DropColumn(
                name: "GenreId",
                table: "Movies");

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

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Inception");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "The Matrix");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Inception");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "The Dark Knight");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Interstellar");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Pulp Fiction");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "The Matrix");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "Forrest Gump");
        }
    }
}
