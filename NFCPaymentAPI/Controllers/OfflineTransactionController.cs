using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Models.Transaction;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/offline")]
    [ApiController]
    public class OfflineTransactionController : ControllerBase
    {
        private readonly TransactionService _service;

        public OfflineTransactionController(TransactionService service)
        {
            _service = service;
        }

        [HttpPost("sync")]
        public IActionResult SyncOfflineTransactions(OfflineSyncRequestDTO dto)
        {
            try
            {
                var result = _service.SyncOfflineTransactions(dto.Transactions);

                return Ok(new
                {
                    status = "SUCCESS",
                    results = result
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Offline sync failed"
                });
            }
        }
    }
}
