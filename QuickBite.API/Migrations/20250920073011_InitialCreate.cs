using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuickBite.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "NVARCHAR(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR(500)", maxLength: 500, nullable: true),
                    Price = table.Column<decimal>(type: "DECIMAL(10,2)", precision: 10, scale: 2, nullable: false),
                    Category = table.Column<string>(type: "NVARCHAR(50)", maxLength: 50, nullable: false),
                    DietaryTag = table.Column<string>(type: "NVARCHAR(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "DATETIME", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "DATETIME", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    IsAvailable = table.Column<bool>(type: "BOOLEAN", nullable: false, defaultValue: true),
                    OrderCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    AverageRating = table.Column<decimal>(type: "DECIMAL(2,1)", precision: 2, scale: 1, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "AverageRating", "Category", "CreatedAt", "Description", "DietaryTag", "IsAvailable", "Name", "OrderCount", "Price", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 4.2m, "Main Course", new DateTime(2025, 8, 21, 7, 30, 10, 249, DateTimeKind.Utc).AddTicks(98), "Juicy beef patty with lettuce, tomato, cheese, and special sauce", null, true, "Classic Burger", 45, 12.99m, new DateTime(2025, 9, 15, 7, 30, 10, 249, DateTimeKind.Utc).AddTicks(107) },
                    { 2, 4.5m, "Salad", new DateTime(2025, 8, 26, 7, 30, 10, 249, DateTimeKind.Utc).AddTicks(121), "Fresh romaine lettuce with parmesan cheese, croutons, and caesar dressing", "Vegetarian", true, "Caesar Salad", 32, 9.99m, new DateTime(2025, 9, 18, 7, 30, 10, 249, DateTimeKind.Utc).AddTicks(122) },
                    { 3, 4.7m, "Main Course", new DateTime(2025, 8, 31, 7, 30, 10, 249, DateTimeKind.Utc).AddTicks(128), "Quinoa, roasted vegetables, avocado, and tahini dressing", "Vegan", true, "Vegan Buddha Bowl", 28, 14.99m, new DateTime(2025, 9, 19, 7, 30, 10, 249, DateTimeKind.Utc).AddTicks(129) },
                    { 4, 4.3m, "Pizza", new DateTime(2025, 9, 5, 7, 30, 10, 249, DateTimeKind.Utc).AddTicks(135), "Wood-fired pizza with gluten-free crust, fresh mozzarella, and basil", "Gluten-Free", true, "Gluten-Free Pizza", 19, 16.99m, new DateTime(2025, 9, 20, 7, 30, 10, 249, DateTimeKind.Utc).AddTicks(136) }
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "AverageRating", "Category", "CreatedAt", "Description", "DietaryTag", "Name", "OrderCount", "Price", "UpdatedAt" },
                values: new object[] { 5, 4.6m, "Main Course", new DateTime(2025, 8, 16, 7, 30, 10, 249, DateTimeKind.Utc).AddTicks(140), "Aromatic red curry with coconut milk, vegetables, and jasmine rice", "Spicy", "Spicy Thai Curry", 41, 13.99m, new DateTime(2025, 9, 17, 7, 30, 10, 249, DateTimeKind.Utc).AddTicks(142) });

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_Category",
                table: "MenuItems",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_Category_IsAvailable",
                table: "MenuItems",
                columns: new[] { "Category", "IsAvailable" });

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_DietaryTag",
                table: "MenuItems",
                column: "DietaryTag");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_IsAvailable",
                table: "MenuItems",
                column: "IsAvailable");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_Name_Unique",
                table: "MenuItems",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_Price",
                table: "MenuItems",
                column: "Price");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MenuItems");
        }
    }
}
