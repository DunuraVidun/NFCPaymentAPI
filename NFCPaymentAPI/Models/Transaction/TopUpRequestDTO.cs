namespace NFCPaymentAPI.Models.Transaction
{
    public class TopUpRequestDTO
    {
        public int UserId { get; set; }
        public decimal Amount { get; set; }
    }
}
