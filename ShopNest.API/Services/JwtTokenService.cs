using Microsoft.IdentityModel.Tokens;
using ShopNest.API.Models.Domain;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ShopNest.API.Services
{
    public class JwtTokenService : ITokenService
    {
        private readonly IConfiguration configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public string CreateAccessToken(User user)
        {
            var minutes = configuration.GetValue<int>("Jwt:AccessTokenMinutes");
            var expires = DateTime.UtcNow.AddMinutes(minutes);
            return CreateToken(user, configuration["Jwt:Secret"]!, expires);
        }

        public (string Token, long ExpiresAt) CreateRefreshToken(User user)
        {
            var days = configuration.GetValue<int>("Jwt:RefreshTokenDays");
            var expires = DateTime.UtcNow.AddDays(days);
            var token = CreateToken(user, configuration["Jwt:RefreshSecret"]!, expires);
            return (token, new DateTimeOffset(expires).ToUnixTimeMilliseconds());
        }

        public Guid? ValidateRefreshToken(string refreshToken)
        {
            var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
            try
            {
                var principal = handler.ValidateToken(refreshToken, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = GetKey(configuration["Jwt:RefreshSecret"]!),
                    ClockSkew = TimeSpan.Zero
                }, out _);

                var sub = principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
                return Guid.TryParse(sub, out var userId) ? userId : null;
            }
            catch
            {
                return null;
            }
        }

        private string CreateToken(User user, string secret, DateTime expires)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("role", user.Role.ToString())
            };

            var credentials = new SigningCredentials(GetKey(secret), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static SymmetricSecurityKey GetKey(string secret)
        {
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        }
    }
}
