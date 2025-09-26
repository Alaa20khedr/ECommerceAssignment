using ECommerce.Data.DTOs;
using ECommerce.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(int id);
        Task<UserDto> GetUserByUsernameAsync(string username);
        Task<UserDto> CreateUserAsync(RegisterDto registerRequest);
        Task<UserDto> UpdateUserAsync(int id, UserDto userDto);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> UsernameExistsAsync(string username);
        Task<bool> EmailExistsAsync(string email);
        Task UpdateLastLoginAsync(string username);
        Task<UserDto> AuthenticateUserAsync(string username, string password);
        Task<bool> ValidateRefreshTokenAsync(string username, string refreshToken);
        Task<bool> RevokeRefreshTokenAsync(string username);
        Task SaveRefreshTokenAsync(string username, string refreshToken);
    }
}
