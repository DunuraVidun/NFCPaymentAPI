using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/routes/{routeID}")]
    [ApiController]
    public class RouteDetails : ControllerBase
    {
        private readonly RouteDataService _service;
        public RouteDetails(RouteDataService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetRouteDetails(int routeID)
        {
            var result = await _service.GetRouteDataAsync(routeID);

            if (result == null)
                return NotFound(new { Message = "Route not found." });

            return Ok(result);
        }
    }
}
