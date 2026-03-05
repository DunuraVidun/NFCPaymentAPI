namespace NFCPaymentAPI.Models.Transaction
{
    public class OfflineSyncRequestDTO
    {
        public List<TransactionRequestDTO> Transactions { get; set; }
    }
}