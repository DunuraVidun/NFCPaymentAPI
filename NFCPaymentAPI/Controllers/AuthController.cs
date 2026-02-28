using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Models.Auth;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _service;

        public AuthController(AuthService service)
        {
            _service = service;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequestDTO dto)
        {
            var user = _service.ValidateUser(dto.Username, dto.Password);
            if (user == null)
                return Unauthorized(new { message = "Invalid credentials." });

            var result = _service.Login(user);
            if (result == null)
                return NotFound(new
                {
                    status = "FAILED",
                    message = "Account exists but profile data is missing."
                });

            return Ok(result);
        }
    }
}
