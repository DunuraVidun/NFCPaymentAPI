using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NFCPaymentAPI.Models.PassengerRegistration;
using NFCPaymentAPI.Models.Transaction;
using NFCPaymentAPI.Services;

namespace NFCPaymentAPI.Controllers
{
    [Route("api/transaction")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly TransactionService _service;

        public TransactionController(TransactionService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Pay(TransactionRequestDTO dto)
        {
            try
            {
                _service.ProcessTransaction(dto);

                return Ok(new
                {
                    status = "SUCCESS",
                    message = "Payment completed successfully."
                });
            }
            catch (BusinessValidationException ex)
            {
                return BadRequest(new
                {
                    status = "FAILED",
                    message = ex.Message
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Transaction failed due to a system error."
                });
            }
        }
    }
}
