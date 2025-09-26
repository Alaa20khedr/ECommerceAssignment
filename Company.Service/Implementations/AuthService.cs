using AutoMapper;
using ECommerce.Data.DTOs;
using ECommerce.Data.Entities;
using ECommerce.Service.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly IConfigurationSection _jwtSettings;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public AuthService(IConfiguration configuration, IUserService userService, IMapper mapper)
        {
            _configuration = configuration;
            _jwtSettings = _configuration.GetSection("JwtSettings");
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginRequest)
        {
        
            var userDto = await _userService.AuthenticateUserAsync(loginRequest.UserName, loginRequest.Password);
            if (userDto == null)
                throw new UnauthorizedAccessException("Invalid username or password");

            await _userService.UpdateLastLoginAsync(loginRequest.UserName);

            var tokens = await GenerateJWTTokensAsync(loginRequest.UserName);

            return new AuthResponseDto
            {
                Tokens = tokens,
                User = userDto
            };
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerRequest)
        {
        
            var userDto = await _userService.CreateUserAsync(registerRequest);

      
            var tokens = await GenerateJWTTokensAsync(registerRequest.UserName);

            return new AuthResponseDto
            {
                Tokens = tokens,
                User = userDto
            };
        }
        
        public async Task<Token> RefreshTokenAsync(string token, string refreshToken)
        {
            var principal = GetPrincipalFromExpiredToken(token);
            var userName = principal.Identity.Name;

        
            var isValid = await _userService.ValidateRefreshTokenAsync(userName, refreshToken);
            if (!isValid)
                throw new SecurityTokenException("Invalid refresh token");

        
            return await GenerateJWTTokensAsync(userName);
        }

        public async Task<bool> RevokeTokenAsync(string userName)
        {
            return await _userService.RevokeRefreshTokenAsync(userName);
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                var principal = GetPrincipalFromExpiredToken(token);
                var userName = principal.Identity.Name;

                var user = await _userService.GetUserByUsernameAsync(userName);
                return user != null;
            }
            catch
            {
                return false;
            }
        }

        private async Task<Token> GenerateJWTTokensAsync(string userName)
        {
            var userDto = await _userService.GetUserByUsernameAsync(userName);
            if (userDto == null)
                throw new ArgumentException("User not found");

            var tokenHandler = new JwtSecurityTokenHandler();
            var signingCredentials = GetSigningCredentials();
            var claims = GetClaims(userDto); 
            var tokenOptions = GenerateTokenOptions(signingCredentials, claims);

            var accessToken = tokenHandler.WriteToken(tokenOptions);
            var refreshToken = GenerateRefreshToken();
            var expiration = tokenOptions.ValidTo;

         
            await _userService.SaveRefreshTokenAsync(userName, refreshToken);

            return new Token
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Expiration = expiration
            };
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var key = Encoding.UTF8.GetBytes(_jwtSettings["SecurityKey"]);

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtSettings["ValidIssuer"],
                ValidAudience = _jwtSettings["ValidAudience"],
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ClockSkew = TimeSpan.Zero
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token");
            }

            return principal;
        }

        private SigningCredentials GetSigningCredentials()
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings["SecurityKey"]));
            return new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        }

        private List<Claim> GetClaims(UserDto userDto) 
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userDto.Id.ToString()),
                new Claim(ClaimTypes.Name, userDto.UserName),
                new Claim(ClaimTypes.Email, userDto.Email),
                new Claim("LastLoginTime", userDto.LastLoginTime.ToString("yyyy-MM-ddTHH:mm:ss")),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            return claims;
        }

        private JwtSecurityToken GenerateTokenOptions(SigningCredentials signingCredentials, List<Claim> claims)
        {
            var tokenOptions = new JwtSecurityToken(
                issuer: _jwtSettings["ValidIssuer"],
                audience: _jwtSettings["ValidAudience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_jwtSettings["DurationInMinutes"])),
                signingCredentials: signingCredentials
            );
            return tokenOptions;
        }

        public bool IsTokenValid(string token)
        {
            try
            {
                var key = Encoding.UTF8.GetBytes(_jwtSettings["SecurityKey"]);
                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _jwtSettings["ValidIssuer"],
                    ValidAudience = _jwtSettings["ValidAudience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                return securityToken is JwtSecurityToken jwtSecurityToken &&
                       jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public TokenClaims DecodeToken(string authorizationValue)
        {
            var headerValue = AuthenticationHeaderValue.Parse(authorizationValue);
            var parameter = headerValue.Parameter;
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(parameter);

            return new TokenClaims
            {
                UserId = int.Parse(token.Claims.First(x => x.Type == ClaimTypes.NameIdentifier).Value),
                UserName = token.Claims.First(x => x.Type == ClaimTypes.Name).Value,
                Email = token.Claims.First(x => x.Type == ClaimTypes.Email).Value,
                LastLoginTime = DateTime.Parse(token.Claims.First(x => x.Type == "LastLoginTime").Value)
            };
        }
    }
}