using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PearlPetal.Web.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CategoryId", "Description", "ImageUrl", "Name", "PlatformId", "Price", "StockQuantity" },
                values: new object[] { 2, "A classic choker of freshwater pearls on a gold clasp.", "/images/products/pearl-choker.svg", "Freshwater Pearl Choker", 1, 110m, 15 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CategoryId", "Description", "ImageUrl", "Name", "PlatformId", "Price", "StockQuantity" },
                values: new object[] { 3, "A statement ring with a large pearl set in sterling silver.", "/images/products/pearl-cocktail-ring.svg", "Pearl Cocktail Ring", 3, 135m, 10 });

            // Delete the category only after its products have moved
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { 5, "Pearl Petal gift cards for any purchase.", "Gift Cards" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CategoryId", "Description", "ImageUrl", "Name", "PlatformId", "Price", "StockQuantity" },
                values: new object[] { 5, "Digital gift card delivered by email.", "/images/products/gift-card-25.svg", "Pearl Petal Gift Card $25", null, 25m, 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CategoryId", "Description", "ImageUrl", "Name", "PlatformId", "Price", "StockQuantity" },
                values: new object[] { 5, "Digital gift card delivered by email.", "/images/products/gift-card-50.svg", "Pearl Petal Gift Card $50", null, 50m, 100 });
        }
    }
}