using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LocalWandererApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CategoryName = table.Column<string>(type: "TEXT", nullable: false),
                    BadgeColor = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "TouristPlaces",
                columns: table => new
                {
                    PlaceId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    DistanceKm = table.Column<double>(type: "REAL", nullable: false),
                    OpeningHours = table.Column<string>(type: "TEXT", nullable: false),
                    DressCode = table.Column<string>(type: "TEXT", nullable: true),
                    SafetyTips = table.Column<string>(type: "TEXT", nullable: true),
                    Latitude = table.Column<double>(type: "REAL", nullable: false),
                    Longitude = table.Column<double>(type: "REAL", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TouristPlaces", x => x.PlaceId);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "BadgeColor", "CategoryName" },
                values: new object[,]
                {
                    { 1, "#28a745", "Natural & Recreational" },
                    { 2, "#ffc107", "Heritage & Religious" },
                    { 3, "#17a2b8", "Sightseeing & Adventure" }
                });

            migrationBuilder.InsertData(
                table: "TouristPlaces",
                columns: new[] { "PlaceId", "CategoryId", "Description", "DistanceKm", "DressCode", "ImageUrl", "Latitude", "Longitude", "Name", "OpeningHours", "SafetyTips" },
                values: new object[,]
                {
                    { 1, 1, "Serene natural river pool surrounded by tropical forest, ideal for freshwater swimming.", 3.8999999999999999, "Comfortable swimwear", "https://images.unsplash.com/photo-1511497584788-87676104235f?w=600", 6.5449999999999999, 80.682000000000002, "Sudugala (Jungle Pool)", "06:00 AM - 05:30 PM", "Exercise caution on slippery rocks; avoid deep areas during heavy rains." },
                    { 2, 3, "Prehistoric limestone cave system featuring an internal natural waterfall and unique bat colonies.", 14.0, "Sturdy hiking shoes, practical outdoor clothing", "https://images.unsplash.com/photo-1506744038136-46273834b3fb?w=600", 6.4682000000000004, 80.751099999999994, "Wavulpane Limestone Cave", "08:00 AM - 04:30 PM", "Guide assistance recommended; carry a torch and wear non-slip footwear." },
                    { 3, 3, "Picturesque cascading waterfall surrounded by dense foliage and rich biodiversity.", 9.3000000000000007, "Casual outdoor attire", "https://images.unsplash.com/photo-1432405972618-c60b0225b8f9?w=600", 6.5119999999999996, 80.734999999999999, "Duwili Ella Falls (Udagama)", "06:30 AM - 05:30 PM", "Trail can be muddy after rains; stay within designated viewing viewpoints." },
                    { 4, 3, "Scenic local waterfall offering peaceful views, photography opportunities, and lush greenery.", 10.0, "Casual comfortable clothing", "https://images.unsplash.com/photo-1470071459604-3b5ec3a7fe05?w=600", 6.5199999999999996, 80.742000000000004, "Masimbula Ella Falls", "07:00 AM - 05:00 PM", "Watch your footing along the rocky descents." },
                    { 5, 2, "Historic ancient stupa dedicated to King Dutugemunu's famed general Phussadeva.", 10.0, "Modest white attire covering shoulders and knees", "https://images.unsplash.com/photo-1544735716-392fe2489ffa?w=600", 6.5049999999999999, 80.709999999999994, "Phussadeva Stupa", "06:00 AM - 06:30 PM", "Remove footwear and headwear before entering sacred stupa grounds." },
                    { 6, 2, "Ancient rock cave monastery complex featuring historic inscriptions, murals, and royal heritage.", 12.0, "White respectful temple attire", "https://images.unsplash.com/photo-1590076212579-a1b7e45ee8b1?w=600", 6.4779999999999998, 80.728999999999999, "Sankapala Raja Maha Viharaya", "06:00 AM - 07:00 PM", "Maintain silence in meditation zones; observe signage on photography rules." },
                    { 7, 3, "Captivating waterfall along the Rakwana foothills offering fresh mountain breezes.", 16.0, "Outdoor trekking wear", "https://images.unsplash.com/photo-1441974231531-c6227db76b6e?w=600", 6.4619999999999997, 80.620999999999995, "Galdola Ella Falls (Rakwana)", "07:00 AM - 05:00 PM", "Sudden water currents possible; avoid swimming near cascading falls." },
                    { 8, 2, "Peaceful forest hermitage tucked away in nature, dedicated to quiet Buddhist meditation.", 11.0, "Strict white attire covering shoulders and knees", "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=600", 6.5510000000000002, 80.745000000000005, "Bambaragala Aranya Senasanaya", "06:30 AM - 05:00 PM", "Strict silence required; avoid disturbing resident monks." },
                    { 9, 3, "High-altitude scenic lookout offering panoramic misty views across the Sabaragamuwa valley.", 22.0, "Warm jacket and windbreakers", "https://images.unsplash.com/photo-1464822759023-fed622ff2c3b?w=600", 6.4349999999999996, 80.638000000000005, "Suriyakanda Viewpoint", "05:30 AM - 06:00 PM", "Stay behind viewpoint safety railings; misty conditions reduce road visibility." },
                    { 10, 2, "Quiet forest monastery nestled amidst highland tea hills and mountain wilderness.", 20.0, "Respectful temple clothing (White preferred)", "https://images.unsplash.com/photo-1473448912268-2022ce9509d8?w=600", 6.4420000000000002, 80.644999999999996, "Suriyakanda Aranya Senasanaya", "06:30 AM - 05:00 PM", "Respectful decorum expected; road has sharp uphill bends." }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "TouristPlaces");
        }
    }
}
