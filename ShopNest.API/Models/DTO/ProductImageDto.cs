using ShopNest.API.Models.Domain;

namespace ShopNest.API.Models.DTO
{
    public class ProductImageDto
    {
        public Guid Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }
}
