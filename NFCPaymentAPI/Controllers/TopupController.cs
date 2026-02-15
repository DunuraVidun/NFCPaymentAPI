using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Models.Topup;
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

        // Create PaymentIntent
        [HttpPost("create-intent")]
        public IActionResult CreateIntent(CreateTopupIntentDTO dto)
        {
            var result = _service.CreatePaymentIntent(dto.Amount);
            return Ok(result);
        }

        // Confirm & update wallet
        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmTopUp(int userId, string paymentIntentId, decimal amount)
        {
            var result = await _service.ConfirmTopUp(userId, paymentIntentId, amount);

            return Ok(result);
        }
    }
}
