using System.ComponentModel.DataAnnotations;

namespace LocalWandererApi.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;
        public string? BadgeColor { get; set; }
    }
}