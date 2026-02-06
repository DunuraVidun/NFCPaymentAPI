using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConductorController : ControllerBase
    {
        private readonly ConductorService _service;

        public ConductorController(ConductorService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetConductors()
        {
            var result = _service.GetAllConductors();
            return Ok(result);
        }
    }
}
