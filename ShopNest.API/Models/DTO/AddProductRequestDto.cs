using System.ComponentModel.DataAnnotations;

namespace ShopNest.API.Models.DTO
{
    public class AddProductRequestDto
    {
        [Required]
        [MaxLength(180)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Slug { get; set; } = string.Empty;

        [Required]
        public string Brand { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Range(1, 1_000_000_000, ErrorMessage = "Price must be at least 1")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        public List<string>? ImageUrls { get; set; }
        public bool? IsActive { get; set; }
    }
}