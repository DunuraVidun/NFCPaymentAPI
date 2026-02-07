using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Models.FareCalculate;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/fareCalculate")]
    [ApiController]
    public class FareCalculateController : ControllerBase
    {
        private readonly Services.FareCalculateService _service;
        public FareCalculateController(FareCalculateService service) // Add this
        {
            _service = service;
        }

        [HttpPost("fare")]
        public IActionResult CalculateFare(CalculateFareRequestDTO dto)
        {
            var result = _service.CalculateFare(dto);

            return result.StatusCode switch
            {
                200 => Ok(result.Data),
                400 => BadRequest(result.ErrorMessage),
                403 => StatusCode(403, result.ErrorMessage),
                404 => NotFound(result.ErrorMessage),
                _ => StatusCode(500, "An unexpected error occurred.")
            };
        }
    }
}
