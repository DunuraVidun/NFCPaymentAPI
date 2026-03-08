using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Models.PassengerRegistration;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/registerPassenger")]
    [ApiController]
    public class RegisterPassengerController : ControllerBase
    {
        private readonly RegisterPassengerService _service;

        public RegisterPassengerController(RegisterPassengerService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult RegisterPassengers(RegisterPassengerRequestDTO dto)
        {
            try
            {
                var message = _service.RegisterPassengers(dto);
                return Ok(new { message });
            }
            catch (BusinessValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Passenger registration failed due to a system error."
                });
            }
        }
    }
}
