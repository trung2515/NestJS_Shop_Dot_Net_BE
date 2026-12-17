namespace ShopNest.API.Models.DTO.Auth
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public long RefreshTokenExpiresAt { get; set; }
        public AuthUserDto User { get; set; } = new();
    }
}
