using PatientInformationSystem.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using PatientInformationSystem.Models;
namespace PatientInformationSystem.Controller
{
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost]
        [Route("auth/login")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(UserLogin userLogin)
        {
            var result=await authService.LoginAsync(userLogin);
            if(result == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }
            return Ok(result);
        }
    }
}
