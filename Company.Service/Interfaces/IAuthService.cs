using ECommerce.Data.DTOs;
using ECommerce.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto loginRequest);
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerRequest);
        Task<Token> RefreshTokenAsync(string token, string refreshToken);
        Task<bool> RevokeTokenAsync(string userName);
        Task<bool> ValidateTokenAsync(string token);
        TokenClaims DecodeToken(string authorizationValue);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
