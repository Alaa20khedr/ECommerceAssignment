using ECommerce.Data.DTOs;
using ECommerce.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
    
            private readonly IAuthService _authService;
            private readonly ILogger<AuthController> _logger;


            public AuthController(IAuthService authService, ILogger<AuthController> logger)
            {
                _authService = authService;
                _logger = logger;
            }

            [HttpPost("login")]
            [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status401Unauthorized)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
            {
                try
                {
                    _logger.LogInformation("Login attempt for user: {UserName}", loginDto.UserName);

                    var authResponse = await _authService.LoginAsync(loginDto);
                    _logger.LogInformation("User {UserName} logged in successfully", loginDto.UserName);

                    return Ok(authResponse);
                }
                catch (UnauthorizedAccessException ex)
                {
                    _logger.LogWarning("Failed login attempt for user: {UserName}", loginDto.UserName);
                    return Unauthorized(new { message = ex.Message });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during login for user: {UserName}", loginDto.UserName);
                    return BadRequest(new { message = "An error occurred during login", error = ex.Message });
                }
            }

            [HttpPost("register")]
            [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
            {
                try
                {
                    _logger.LogInformation("Registration attempt for user: {UserName}", registerDto.UserName);

                    var authResponse = await _authService.RegisterAsync(registerDto);
                    _logger.LogInformation("User {UserName} registered successfully", registerDto.UserName);

                    return Ok(authResponse);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during registration for user: {UserName}", registerDto.UserName);
                    return BadRequest(new { message = "An error occurred during registration", error = ex.Message });
                }
            }

            [HttpPost("refresh-token")]
            [ProducesResponseType(typeof(Token), StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status401Unauthorized)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
            {
                try
                {
                    _logger.LogInformation("Token refresh attempt");

                    var newToken = await _authService.RefreshTokenAsync(request.Token, request.RefreshToken);
                    _logger.LogInformation("Token refreshed successfully");

                    return Ok(newToken);
                }
                catch (SecurityTokenException ex)
                {
                    _logger.LogWarning("Invalid refresh token attempt");
                    return Unauthorized(new { message = ex.Message });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during token refresh");
                    return BadRequest(new { message = "An error occurred during token refresh", error = ex.Message });
                }
            }

            [HttpPost("revoke-token")]
            [Authorize]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status401Unauthorized)]
            public async Task<IActionResult> RevokeToken()
            {
                try
                {
                    var userName = User.Identity?.Name;
                    if (string.IsNullOrEmpty(userName))
                        return Unauthorized();

                    _logger.LogInformation("Token revocation attempt for user: {UserName}", userName);

                    var result = await _authService.RevokeTokenAsync(userName);

                    if (result)
                    {
                        _logger.LogInformation("Token revoked successfully for user: {UserName}", userName);
                        return Ok(new { message = "Token revoked successfully" });
                    }
                    else
                    {
                        _logger.LogWarning("Failed to revoke token for user: {UserName}", userName);
                        return BadRequest(new { message = "Failed to revoke token" });
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during token revocation");
                    return BadRequest(new { message = "An error occurred during token revocation", error = ex.Message });
                }
            }

            [HttpPost("validate-token")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public async Task<IActionResult> ValidateToken([FromBody] ValidateTokenRequestDto request)
            {
                try
                {
                    var isValid = await _authService.ValidateTokenAsync(request.Token);
                    return Ok(new { isValid = isValid });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during token validation");
                    return BadRequest(new { message = "An error occurred during token validation", error = ex.Message });
                }
            }

            [HttpGet("profile")]
            [Authorize]
            [ProducesResponseType(typeof(TokenClaims), StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status401Unauthorized)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public IActionResult GetProfile()
            {
                try
                {
                    var authorizationHeader = Request.Headers.Authorization.ToString();
                    if (string.IsNullOrEmpty(authorizationHeader))
                        return Unauthorized();

                    var tokenClaims = _authService.DecodeToken(authorizationHeader);
                    return Ok(tokenClaims);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while fetching profile");
                    return BadRequest(new { message = "An error occurred while fetching profile", error = ex.Message });
                }
            }

            [HttpGet("check-auth")]
            [Authorize]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status401Unauthorized)]
            public IActionResult CheckAuth()
            {
                var userName = User.Identity?.Name;
                return Ok(new
                {
                    message = "Authenticated successfully",
                    userName = userName,
                    isAuthenticated = User.Identity?.IsAuthenticated ?? false
                });
            }
        }

        // DTOs for requests
        public class RefreshTokenRequestDto
        {
            public string Token { get; set; } = string.Empty;
            public string RefreshToken { get; set; } = string.Empty;
        }

        public class ValidateTokenRequestDto
        {
            public string Token { get; set; } = string.Empty;
        }
    }

