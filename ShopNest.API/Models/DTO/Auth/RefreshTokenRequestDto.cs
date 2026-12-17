using System.ComponentModel.DataAnnotations;

namespace ShopNest.API.Models.DTO.Auth
{
    public class RefreshTokenRequestDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
