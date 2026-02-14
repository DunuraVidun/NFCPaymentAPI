using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/ticket")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly TransactionService _service;

        public TicketController(TransactionService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        public IActionResult GetLatestTicket(int userId)
        {
            var ticket = _service.GetLatestTicketByUser(userId);

            if (ticket == null)
                return NotFound(new { message = "No tickets found." });

            return Ok(ticket);
        }

    }
}
