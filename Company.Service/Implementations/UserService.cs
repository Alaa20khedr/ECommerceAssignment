using AutoMapper;
using ECommerce.Data.DTOs;
using ECommerce.Data.Entities;
using ECommerce.Repository.Interfaces;
using ECommerce.Service.Interfaces;
using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using ECommerce.Data.Context;

namespace ECommerce.Service.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly EcommerceDBContext _context;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper , EcommerceDBContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _context = context;

        }



  
        public async Task<bool> ValidateRefreshTokenAsync(string username, string refreshToken)
        {
            var user = await GetUserEntityByUsernameAsync(username);
            return user != null &&
                   user.RefreshToken == refreshToken &&
                   user.RefreshTokenExpiryTime > DateTime.UtcNow;
        }

        public async Task<bool> RevokeRefreshTokenAsync(string username)
        {
            var user = await GetUserEntityByUsernameAsync(username);
            if (user == null) return false;

            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = DateTime.UtcNow;

            await _unitOfWork.GetRepository<User>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task SaveRefreshTokenAsync(string username, string refreshToken)
        {
            var user = await GetUserEntityByUsernameAsync(username);
            if (user != null)
            {
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

                await _unitOfWork.GetRepository<User>().UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        // دالة مساعدة للحصول على الـ User Entity
        private async Task<User> GetUserEntityByUsernameAsync(string username)
        {
            var users = await _unitOfWork.GetRepository<User>()
                .FindAsync(u => u.UserName == username);
            return users.FirstOrDefault();
        }

        public async Task<UserDto> AuthenticateUserAsync(string username, string password)
        {
            var users = await _unitOfWork.GetRepository<User>()
                .FindAsync(u => u.UserName == username);
            var user = users.FirstOrDefault();

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
                return null;

            return _mapper.Map<UserDto>(user);
        }


        public async Task<UserDto> CreateUserAsync(RegisterDto registerRequest)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(registerRequest.UserName) ||
                string.IsNullOrWhiteSpace(registerRequest.Email) ||
                string.IsNullOrWhiteSpace(registerRequest.Password))
            {
                throw new ArgumentException("Username, email, and password are required");
            }

            // Clear previous tracking (optional but helps)
            _context.ChangeTracker.Clear();

            // Check if user exists (no tracking)
            var exists = await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.UserName == registerRequest.UserName || u.Email == registerRequest.Email);

            if (exists)
                throw new ArgumentException("User already exists");

            // Create new user
            var user = new User
            {
                UserName = registerRequest.UserName.Trim(),
                Email = registerRequest.Email.Trim().ToLower(),
                Password = BCrypt.Net.BCrypt.HashPassword(registerRequest.Password),
                LastLoginTime = DateTime.UtcNow,
                RefreshToken = string.Empty,
                RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7),
                Products = null // prevent tracking through navigation
            };

            // Add and save
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Return DTO
            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                LastLoginTime = user.LastLoginTime
            };
        }





        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            var user = await _unitOfWork.GetRepository<User>().GetByIdAsync(id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> GetUserByUsernameAsync(string username)
        {
            var users = await _unitOfWork.GetRepository<User>()
                .FindAsync(u => u.UserName == username);
            var user = users.FirstOrDefault();
            return _mapper.Map<UserDto>(user);
        }



        public async Task<UserDto> UpdateUserAsync(int id, UserDto userDto)
        {
            var existingUser = await _unitOfWork.GetRepository<User>().GetByIdAsync(id);
            if (existingUser == null)
                throw new ArgumentException("User not found");

            if (existingUser.UserName != userDto.UserName && await UsernameExistsAsync(userDto.UserName))
                throw new ArgumentException("Username already exists");

            if (existingUser.Email != userDto.Email && await EmailExistsAsync(userDto.Email))
                throw new ArgumentException("Email already exists");

            existingUser.UserName = userDto.UserName;
            existingUser.Email = userDto.Email;


            await _unitOfWork.GetRepository<User>().UpdateAsync(existingUser);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<UserDto>(existingUser);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _unitOfWork.GetRepository<User>().GetByIdAsync(id);
            if (user == null) return false;

            await _unitOfWork.GetRepository<User>().DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            var users = await _unitOfWork.GetRepository<User>()
                .FindAsync(u => u.UserName == username);
            return users.Any();
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            var users = await _unitOfWork.GetRepository<User>()
                .FindAsync(u => u.Email == email);
            return users.Any();
        }

        public async Task UpdateLastLoginAsync(string username)
        {
            var users = await _unitOfWork.GetRepository<User>()
                .FindAsync(u => u.UserName == username);
            var user = users.FirstOrDefault();

            if (user != null)
            {
                user.LastLoginTime = DateTime.UtcNow;
                await _unitOfWork.GetRepository<User>().UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();
            }
        }


        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

    }
}
