using Auction.Api.DTOs;
using Auction.Core.Services;
using Auction.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Auction.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            try
            {
                await _userService.Register(user);
                return Ok();
            }
            catch (Exception)
            {
                return Conflict("Email redan registrerad");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            try
            {
                var user = new User { Email = loginDto.Email, Password = loginDto.Password };
                var token = await _userService.Login(user);
                var loggedInUser = await _userService.GetByEmail(loginDto.Email);
                return Ok(new { token = token, name = loggedInUser.Name, id = loggedInUser.Id });
            }
            catch (Exception)
            {
                return Unauthorized("Fel email eller lösenord");
            }
        }
    }

}