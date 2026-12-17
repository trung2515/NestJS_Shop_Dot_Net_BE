using ShopNest.API.Models.Domain;

namespace ShopNest.API.Services
{
    public interface ITokenService
    {
        string CreateAccessToken(User user);
        (string Token, long ExpiresAt) CreateRefreshToken(User user);
        Guid? ValidateRefreshToken(string refreshToken);
    }
}