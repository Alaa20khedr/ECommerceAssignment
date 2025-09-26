using AutoMapper;
using ECommerce.Data.DTOs;
using ECommerce.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {

            private readonly IUserService _userService;
            private readonly IMapper _mapper;
        private readonly ILogger<UserController> logg;

        public UserController(IUserService userService, IMapper mapper , ILogger<UserController> logger)
            {
                _userService = userService;
                _mapper = mapper;
            logg = logger;
        }

            [HttpGet("{id}")]
            public async Task<ActionResult<UserDto>> GetUser(int id)
            {
                var user = await _userService.GetUserByIdAsync(id);
                if (user == null) return NotFound();
                return Ok(user);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> UpdateUser(int id, UserDto userDto)
            {
                try
                {
                   
                    var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    if (id != currentUserId)
                        return Unauthorized(new { message = "You can only update your own profile" });

                    var updatedUser = await _userService.UpdateUserAsync(id, userDto);
                    return Ok(updatedUser);
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteUser(int id)
            {
                
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                if (id != currentUserId)
                    return Unauthorized(new { message = "You can only delete your own profile" });

                var result = await _userService.DeleteUserAsync(id);
                if (!result) return NotFound();
                return NoContent();
            }

        [HttpGet("profile")]
        public async Task<ActionResult<UserDto>> GetProfile()
        {
            try
            {
                var username = User.Identity?.Name;
                if (string.IsNullOrEmpty(username))
                    return Unauthorized("Username not found in token");

                var user = await _userService.GetUserByUsernameAsync(username);
                if (user == null)
                    return NotFound("User profile not found");

                return Ok(user);
            }
            catch (Exception ex)
            {
                logg?.LogError(ex, "Error retrieving user profile");
                return StatusCode(500, new { message = "Error retrieving profile" });
            }
        }
    }
    }



