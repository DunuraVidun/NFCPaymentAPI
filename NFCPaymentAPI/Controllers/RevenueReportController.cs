using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RevenueReportController : ControllerBase
    {
        private readonly ReportService _service;

        public RevenueReportController(ReportService service)
        {
            _service = service;
        }

        [HttpGet("{ownerId}")]
        public IActionResult GetRevenueReport(int ownerId) {
            var result = _service.GetRevenueReport(ownerId);
            return Ok(result);
        }
    }
}
