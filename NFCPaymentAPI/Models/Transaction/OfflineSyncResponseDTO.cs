namespace NFCPaymentAPI.Models.Transaction
{
    public class OfflineSyncResponseDTO
    {
        public string UID { get; set; }
        public decimal RemainingBalance { get; set; }
        public int OfflineTripCount { get; set; }
    }
}
