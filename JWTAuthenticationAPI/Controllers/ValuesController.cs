using JWTAuthenticationAPI.Entity;
using JWTAuthenticationAPI.Models;
using JWTAuthenticationAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace JWTAuthenticationAPI {

    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController(IAuthenticationAPI service) : ControllerBase {

        [HttpPost("register")]

        public async Task<ActionResult<User>> Register(UserDto request) {
            User user = await service.Register(request);
            if(user is null) {
                return BadRequest("User name is already exists");
            }
            return Ok(user);
        }

        [HttpPost("login")]

        public async Task<ActionResult<TokenResponceDto>> Login(UserDto request) {

            var result = await service.Login(request);

            if (result is null) {
                return BadRequest("Invalid username or password");
            }

                return Ok(result);
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponceDto>> RefreshToken(RefreshTokenRequestDto request) {
            var result = await service.RefreshTokensAsync(request);
            if (result is null || result.AccesToken is null || result.RefreshToken is null)
                return Unauthorized("Invalid Refresh Token.");

            return Ok(result);
        }

        [Authorize]
        [HttpGet]

        public IActionResult AuthenticatedOnlyEndpoint() {
            return Ok("You are authenticated!");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only")]

        public IActionResult AdminOnlyEndpoint() {
            return Ok("You are moderator!");
        }


    }
}
