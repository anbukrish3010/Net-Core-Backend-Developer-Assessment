using BookStore.DTOs;
using BookStore.TokenService.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly ITokenService tokenService;

        public AuthController(ITokenService tokenService)

        {
            this.tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login(
            [FromBody] LoginDto request)
        { 

            if (request.Username != "admin" ||
                request.Password != "admin123")
            {
                return Unauthorized();
            }

            var token =
                tokenService.GenerateToken(
                    request.Username);

            return Ok(new
            {
                token
            });
        }
    }
}
