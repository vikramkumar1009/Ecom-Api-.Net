using DapperDemoApi.Services;
using DapperDemoInterface.LoginInterface;
using DapperDemoModel.Model;
using KrayinModel.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DapperDemoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly Ilogin _loginRepository;
        private readonly JwtTokenService _jwtTokenService;

        public LoginController(Ilogin loginRepository, JwtTokenService jwtTokenService)
        {
            _loginRepository = loginRepository;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid input.");

            var result = await _loginRepository.Login(model.Email, model.Password);

            if (result.status != "success")
                return Unauthorized(new { message = "Invalid credentials." });

        
            var user = new User
            {
                Name = result.userName,
                Email = result.userEmail,
                Role = result.userRoleId
            };


            result.token = _jwtTokenService.GenerateToken(user);

            return Ok(result);
        }
    }
}
