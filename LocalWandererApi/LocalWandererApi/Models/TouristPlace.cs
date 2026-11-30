using System.ComponentModel.DataAnnotations;

namespace LocalWandererApi.Models
{
    public class TouristPlace
    {
        [Key]
        public int PlaceId { get; set; }

        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string Description { get; set; } = string.Empty;
        public double DistanceKm { get; set; }
        public string OpeningHours { get; set; } = string.Empty;
        public string? DressCode { get; set; }
        public string? SafetyTips { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageUrl2 { get; set; }
        public string? ImageUrl3 { get; set; }
    }
}