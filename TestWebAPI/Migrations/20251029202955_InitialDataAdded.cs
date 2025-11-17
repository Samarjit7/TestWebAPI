using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TestWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialDataAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Title", "YearPublished" },
                values: new object[,]
                {
                    { 1, "Harper Lee", "To Kill a Mockingbird", 1960 },
                    { 2, "George Orwell", "1984", 1949 },
                    { 3, "Jane Austen", "Pride and Prejudice", 1813 },
                    { 4, "F. Scott Fitzgerald", "The Great Gatsby", 1925 },
                    { 5, "Herman Melville", "Moby-Dick", 1851 },
                    { 6, "Aldous Huxley", "Brave New World", 1932 },
                    { 7, "J.D. Salinger", "The Catcher in the Rye", 1951 },
                    { 8, "J.R.R. Tolkien", "The Hobbit", 1937 },
                    { 9, "Ray Bradbury", "Fahrenheit 451", 1953 },
                    { 10, "Fyodor Dostoevsky", "Crime and Punishment", 1866 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
