namespace LocalWandererApi.Models
{
    // Frontend 
    public class ItineraryRequest
    {
        public List<int> PlaceIds { get; set; } = new List<int>();
    }

    // Backend 
    public class ItineraryResponse
    {
        public List<TouristPlace> OrderedPlaces { get; set; } = new List<TouristPlace>();
        public double TotalDistanceKm { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}