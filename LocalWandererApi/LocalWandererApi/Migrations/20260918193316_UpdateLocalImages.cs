using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocalWandererApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLocalImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl2",
                table: "TouristPlaces",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl3",
                table: "TouristPlaces",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 1,
                columns: new[] { "ImageUrl", "ImageUrl2", "ImageUrl3" },
                values: new object[] { "images/place1_1.jpg", "images/place1_2.jpg", "images/place1_3.jpg" });

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 2,
                columns: new[] { "ImageUrl", "ImageUrl2", "ImageUrl3" },
                values: new object[] { "images/place2_1.jpg", "images/place2_2.jpg", "images/place2_3.jpg" });

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 3,
                columns: new[] { "ImageUrl", "ImageUrl2", "ImageUrl3" },
                values: new object[] { "images/place3_1.jpg", "images/place3_2.jpg", "images/place3_3.jpg" });

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 4,
                columns: new[] { "ImageUrl", "ImageUrl2", "ImageUrl3" },
                values: new object[] { "images/place4_1.jpg", "images/place4_2.jpg", "images/place4_3.jpg" });

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 5,
                columns: new[] { "ImageUrl", "ImageUrl2", "ImageUrl3" },
                values: new object[] { "images/place5_1.jpg", "images/place5_2.jpg", "images/place5_3.jpg" });

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 6,
                columns: new[] { "ImageUrl", "ImageUrl2", "ImageUrl3" },
                values: new object[] { "images/place6_1.jpg", "images/place6_2.jpg", "images/place6_3.jpg" });

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 7,
                columns: new[] { "ImageUrl", "ImageUrl2", "ImageUrl3" },
                values: new object[] { "images/place7_1.jpg", "images/place7_2.jpg", "images/place7_3.jpg" });

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 8,
                columns: new[] { "ImageUrl", "ImageUrl2", "ImageUrl3" },
                values: new object[] { "images/place8_1.jpg", "images/place8_2.jpg", "images/place8_3.jpg" });

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 9,
                columns: new[] { "ImageUrl", "ImageUrl2", "ImageUrl3" },
                values: new object[] { "images/place9_1.jpg", "images/place9_2.jpg", "images/place9_3.jpg" });

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 10,
                columns: new[] { "ImageUrl", "ImageUrl2", "ImageUrl3" },
                values: new object[] { "images/place10_1.jpg", "images/place10_2.jpg", "images/place10_3.jpg" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl2",
                table: "TouristPlaces");

            migrationBuilder.DropColumn(
                name: "ImageUrl3",
                table: "TouristPlaces");

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1511497584788-87676104235f?w=600");

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1506744038136-46273834b3fb?w=600");

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1432405972618-c60b0225b8f9?w=600");

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1470071459604-3b5ec3a7fe05?w=600");

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1544735716-392fe2489ffa?w=600");

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 6,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1590076212579-a1b7e45ee8b1?w=600");

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 7,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1441974231531-c6227db76b6e?w=600");

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 8,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=600");

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 9,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1464822759023-fed622ff2c3b?w=600");

            migrationBuilder.UpdateData(
                table: "TouristPlaces",
                keyColumn: "PlaceId",
                keyValue: 10,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1473448912268-2022ce9509d8?w=600");
        }
    }
}
