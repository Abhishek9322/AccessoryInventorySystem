using Application.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtservice _jwtService;
        public AuthController(IJwtservice jwtservice)
        {
            _jwtService = jwtservice;
        }

        [HttpGet("GenerteToken")]
        public IActionResult generateToekn()
        {
            string userId=Guid.NewGuid().ToString();
            string email = "shree12@gmail.com";
            string userName = "Abhishek@123";
            string role = "Admin";

            var token=_jwtService.GenerateToken(userId, userName, role,email);

            return Ok(new { token=token });
        }


    }
}
