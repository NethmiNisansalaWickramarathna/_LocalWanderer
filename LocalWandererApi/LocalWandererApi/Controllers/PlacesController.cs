using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LocalWandererApi.Data;
using LocalWandererApi.Models;

namespace LocalWandererApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlacesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PlacesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/places 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TouristPlace>>> GetPlaces([FromQuery] int? categoryId)
        {
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                return await _context.TouristPlaces
                    .Where(p => p.CategoryId == categoryId.Value)
                    .ToListAsync();
            }

            return await _context.TouristPlaces.ToListAsync();
        }

        // 2. GET: api/places/5 
        [HttpGet("{id}")]
        public async Task<ActionResult<TouristPlace>> GetPlace(int id)
        {
            var place = await _context.TouristPlaces.FindAsync(id);

            if (place == null)
            {
                return NotFound(new { message = "Place not found." });
            }

            return place;
        }
    

        // 3. GET: api/places/categories 
        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        // 4. POST: api/places 
        [HttpPost]
        public async Task<ActionResult<TouristPlace>> CreatePlace([FromBody] TouristPlace newPlace)
        {
            if (string.IsNullOrWhiteSpace(newPlace.Name))
            {
                return BadRequest(new { message = "Place name is required." });
            }

            _context.TouristPlaces.Add(newPlace);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPlace), new { id = newPlace.PlaceId }, newPlace);
        }

        // 5. DELETE: api/places/5 
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlace(int id)
        {
            var place = await _context.TouristPlaces.FindAsync(id);
            if (place == null)
            {
                return NotFound(new { message = "Place not found." });
            }

            _context.TouristPlaces.Remove(place);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"'{place.Name}' deleted successfully." });
        }
    }
}
    