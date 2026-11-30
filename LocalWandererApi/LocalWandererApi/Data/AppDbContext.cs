using Microsoft.EntityFrameworkCore;
using LocalWandererApi.Models;

namespace LocalWandererApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<TouristPlace> TouristPlaces { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Categories Seed Data
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Natural & Recreational", BadgeColor = "#28a745" },
                new Category { CategoryId = 2, CategoryName = "Heritage & Religious", BadgeColor = "#ffc107" },
                new Category { CategoryId = 3, CategoryName = "Sightseeing & Adventure", BadgeColor = "#17a2b8" }
            );

            // 2. Curated 10 Places around Pallebedda (Within 25 km)
            modelBuilder.Entity<TouristPlace>().HasData(
     new TouristPlace
     {
         PlaceId = 1,
         CategoryId = 1,
         Name = "Sudugala (Jungle Pool)",
         Description = "Serene natural river pool surrounded by tropical forest, ideal for freshwater swimming.",
         DistanceKm = 3.9,
         OpeningHours = "06:00 AM - 05:30 PM",
         DressCode = "Comfortable swimwear",
         SafetyTips = "Exercise caution on slippery rocks; avoid deep areas during heavy rains.",
         Latitude = 6.5450,
         Longitude = 80.6820,
         ImageUrl = "images/place1_1.jpg",
         ImageUrl2 = "images/place1_2.jpg",
         ImageUrl3 = "images/place1_3.jpg"
     },
     new TouristPlace
     {
         PlaceId = 2,
         CategoryId = 3,
         Name = "Wavulpane Limestone Cave",
         Description = "Prehistoric limestone cave system featuring an internal natural waterfall and unique bat colonies.",
         DistanceKm = 14.0,
         OpeningHours = "08:00 AM - 04:30 PM",
         DressCode = "Sturdy hiking shoes, practical outdoor clothing",
         SafetyTips = "Guide assistance recommended; carry a torch and wear non-slip footwear.",
         Latitude = 6.4682,
         Longitude = 80.7511,
         ImageUrl = "images/place2_1.jpg",
         ImageUrl2 = "images/place2_2.jpg",
         ImageUrl3 = "images/place2_3.jpg"
     },
     new TouristPlace
     {
         PlaceId = 3,
         CategoryId = 3,
         Name = "Duwili Ella Falls (Udagama)",
         Description = "Picturesque cascading waterfall surrounded by dense foliage and rich biodiversity.",
         DistanceKm = 9.3,
         OpeningHours = "06:30 AM - 05:30 PM",
         DressCode = "Casual outdoor attire",
         SafetyTips = "Trail can be muddy after rains; stay within designated viewing viewpoints.",
         Latitude = 6.5120,
         Longitude = 80.7350,
         ImageUrl = "images/place3_1.jpg",
         ImageUrl2 = "images/place3_2.jpg",
         ImageUrl3 = "images/place3_3.jpg"
     },
     new TouristPlace
     {
         PlaceId = 4,
         CategoryId = 3,
         Name = "Masimbula Ella Falls",
         Description = "Scenic local waterfall offering peaceful views, photography opportunities, and lush greenery.",
         DistanceKm = 10.0,
         OpeningHours = "07:00 AM - 05:00 PM",
         DressCode = "Casual comfortable clothing",
         SafetyTips = "Watch your footing along the rocky descents.",
         Latitude = 6.5200,
         Longitude = 80.7420,
         ImageUrl = "images/place4_1.jpg",
         ImageUrl2 = "images/place4_2.jpg",
         ImageUrl3 = "images/place4_3.jpg"
     },
     new TouristPlace
     {
         PlaceId = 5,
         CategoryId = 2,
         Name = "Phussadeva Stupa",
         Description = "Historic ancient stupa dedicated to King Dutugemunu's famed general Phussadeva.",
         DistanceKm = 10.0,
         OpeningHours = "06:00 AM - 06:30 PM",
         DressCode = "Modest white attire covering shoulders and knees",
         SafetyTips = "Remove footwear and headwear before entering sacred stupa grounds.",
         Latitude = 6.5050,
         Longitude = 80.7100,
         ImageUrl = "images/place5_1.jpg",
         ImageUrl2 = "images/place5_2.jpg",
         ImageUrl3 = "images/place5_3.jpg"
     },
     new TouristPlace
     {
         PlaceId = 6,
         CategoryId = 2,
         Name = "Sankapala Raja Maha Viharaya",
         Description = "Ancient rock cave monastery complex featuring historic inscriptions, murals, and royal heritage.",
         DistanceKm = 12.0,
         OpeningHours = "06:00 AM - 07:00 PM",
         DressCode = "White respectful temple attire",
         SafetyTips = "Maintain silence in meditation zones; observe signage on photography rules.",
         Latitude = 6.4780,
         Longitude = 80.7290,
         ImageUrl = "images/place6_1.jpg",
         ImageUrl2 = "images/place6_2.jpg",
         ImageUrl3 = "images/place6_3.jpg"
     },
     new TouristPlace
     {
         PlaceId = 7,
         CategoryId = 3,
         Name = "Galdola Ella Falls (Rakwana)",
         Description = "Captivating waterfall along the Rakwana foothills offering fresh mountain breezes.",
         DistanceKm = 16.0,
         OpeningHours = "07:00 AM - 05:00 PM",
         DressCode = "Outdoor trekking wear",
         SafetyTips = "Sudden water currents possible; avoid swimming near cascading falls.",
         Latitude = 6.4620,
         Longitude = 80.6210,
         ImageUrl = "images/place7_1.jpg",
         ImageUrl2 = "images/place7_2.jpg",
         ImageUrl3 = "images/place7_3.jpg"
     },
     new TouristPlace
     {
         PlaceId = 8,
         CategoryId = 2,
         Name = "Bambaragala Aranya Senasanaya",
         Description = "Peaceful forest hermitage tucked away in nature, dedicated to quiet Buddhist meditation.",
         DistanceKm = 11.0,
         OpeningHours = "06:30 AM - 05:00 PM",
         DressCode = "Strict white attire covering shoulders and knees",
         SafetyTips = "Strict silence required; avoid disturbing resident monks.",
         Latitude = 6.5510,
         Longitude = 80.7450,
         ImageUrl = "images/place8_1.jpg",
         ImageUrl2 = "images/place8_2.jpg",
         ImageUrl3 = "images/place8_3.jpg"
     },
     new TouristPlace
     {
         PlaceId = 9,
         CategoryId = 3,
         Name = "Suriyakanda Viewpoint",
         Description = "High-altitude scenic lookout offering panoramic misty views across the Sabaragamuwa valley.",
         DistanceKm = 22.0,
         OpeningHours = "05:30 AM - 06:00 PM",
         DressCode = "Warm jacket and windbreakers",
         SafetyTips = "Stay behind viewpoint safety railings; misty conditions reduce road visibility.",
         Latitude = 6.4350,
         Longitude = 80.6380,
         ImageUrl = "images/place9_1.jpg",
         ImageUrl2 = "images/place9_2.jpg",
         ImageUrl3 = "images/place9_3.jpg"
     },
     new TouristPlace
     {
         PlaceId = 10,
         CategoryId = 2,
         Name = "Suriyakanda Aranya Senasanaya",
         Description = "Quiet forest monastery nestled amidst highland tea hills and mountain wilderness.",
         DistanceKm = 20.0,
         OpeningHours = "06:30 AM - 05:00 PM",
         DressCode = "Respectful temple clothing (White preferred)",
         SafetyTips = "Respectful decorum expected; road has sharp uphill bends.",
         Latitude = 6.4420,
         Longitude = 80.6450,
         ImageUrl = "images/place10_1.jpg",
         ImageUrl2 = "images/place10_2.jpg",
         ImageUrl3 = "images/place10_3.jpg"
     }
 );
        }
    }
}