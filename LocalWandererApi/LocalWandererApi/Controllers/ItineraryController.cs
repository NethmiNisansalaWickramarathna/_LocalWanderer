using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LocalWandererApi.Data;
using LocalWandererApi.Models;

namespace LocalWandererApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItineraryController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Pallebedda Town Center Coordinates
        private const double BaseLatitude = 6.5367;
        private const double BaseLongitude = 80.6972;

        public ItineraryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("plan")]
        public async Task<ActionResult<ItineraryResponse>> PlanTrip([FromBody] ItineraryRequest request)
        {
            // Edge Case Validation
            if (request.PlaceIds == null || !request.PlaceIds.Any())
            {
                return BadRequest(new { message = "Please select at least one destination to generate your day itinerary." });
            }

            
            var selectedPlaces = await _context.TouristPlaces
                .Where(p => request.PlaceIds.Contains(p.PlaceId))
                .ToListAsync();

            if (!selectedPlaces.Any())
            {
                return NotFound(new { message = "No valid places found for the selected IDs." });
            }

            // Nearest-Neighbor Route Optimization 
            var orderedList = new List<TouristPlace>();
            var unvisited = new List<TouristPlace>(selectedPlaces);

            double currentLat = BaseLatitude;
            double currentLon = BaseLongitude;
            double totalDistance = 0.0;

            while (unvisited.Any())
            {
               
                var nearest = unvisited
                    .OrderBy(p => CalculateHaversineDistance(currentLat, currentLon, p.Latitude, p.Longitude))
                    .First();

                double stepDistance = CalculateHaversineDistance(currentLat, currentLon, nearest.Latitude, nearest.Longitude);
                totalDistance += stepDistance;

                orderedList.Add(nearest);
                currentLat = nearest.Latitude;
                currentLon = nearest.Longitude;
                unvisited.Remove(nearest);
            }

            return Ok(new ItineraryResponse
            {
                OrderedPlaces = orderedList,
                TotalDistanceKm = Math.Round(totalDistance, 2),
                Message = "Optimized 1-day route generated successfully starting from Pallebedda."
            });
        }

        // Haversine Formula: Coordinate 
        private static double CalculateHaversineDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double EarthRadiusKm = 6371.0;

            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return EarthRadiusKm * c;
        }

        private static double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180.0);
        }
    }
}