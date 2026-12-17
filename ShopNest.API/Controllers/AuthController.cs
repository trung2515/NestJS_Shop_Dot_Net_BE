using Microsoft.AspNetCore.Mvc;
using ShopNest.API.CustomActionFilters;
using ShopNest.API.Exceptions;
using ShopNest.API.Models.Domain;
using ShopNest.API.Models.DTO.Auth;
using ShopNest.API.Repositories;
using ShopNest.API.Services;

namespace ShopNest.API.Controllers
{
    [Route("auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository userRepository;
        private readonly IPasswordHasher passwordHasher;
        private readonly ITokenService tokenService;

        public AuthController(IUserRepository userRepository,
            IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            this.userRepository = userRepository;
            this.passwordHasher = passwordHasher;
            this.tokenService = tokenService;
        }

        // POST /auth/register
        [HttpPost("register")]
        [ValidateModel]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var user = new User
            {
                FullName = request.FullName.Trim(),
                Email = request.Email,
                PasswordHash = passwordHasher.Hash(request.Password),
                Role = UserRole.CUSTOMER
            };

            user = await userRepository.CreateAsync(user);
            return Ok(BuildAuthResponse(user));
        }

        [HttpPost("login")]
        [ValidateModel]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var user = await userRepository.GetByEmailAsync(request.Email);

            if (user == null || !passwordHasher.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedException("Invalid credentials");

            return Ok(BuildAuthResponse(user));
        }

        [HttpPost("refresh")]
        [ValidateModel]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto request)
        {
            var userId = tokenService.ValidateRefreshToken(request.RefreshToken)
                ?? throw new UnauthorizedException("Invalid refresh token");

            var user = await userRepository.GetByIdAsync(userId)
                ?? throw new UnauthorizedException("Invalid refresh token");

            return Ok(BuildAuthResponse(user));
        }

        private AuthResponseDto BuildAuthResponse(User user)
        {
            var (refreshToken, expiresAt) = tokenService.CreateRefreshToken(user);

            return new AuthResponseDto
            {
                AccessToken = tokenService.CreateAccessToken(user),
                RefreshToken = refreshToken,
                RefreshTokenExpiresAt = expiresAt,
                User = new AuthUserDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    Role = user.Role.ToString()
                }
            };
        }
    }
}
