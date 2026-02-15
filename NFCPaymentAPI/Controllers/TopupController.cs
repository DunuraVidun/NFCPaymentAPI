using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Models.Transaction;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/topup")]
    [ApiController]
    public class TopupController : ControllerBase
    {
        private readonly WalletTopupService _service;

        public TopupController(WalletTopupService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult TopUp(TopUpRequestDTO dto)
        {
            try
            {
                var result = _service.ProcessTopUp(dto.UserId, dto.Amount);

                return Ok(new
                {
                    status = "SUCCESS",
                    message = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = "FAILED",
                    message = ex.Message
                });
            }
        }
    }
}
