using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/tripdetails")]
    [ApiController]
    public class TripDetailsController : ControllerBase
    {
        private readonly ReportService _service;

        public TripDetailsController(ReportService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        public IActionResult GetTrips(int userId)
        {
            var trips = _service.GetTripDetailsByUser(userId);

            if (trips == null || trips.Count == 0)
                return NotFound(new { message = "No trips found." });

            return Ok(trips);
        }
    }
}
