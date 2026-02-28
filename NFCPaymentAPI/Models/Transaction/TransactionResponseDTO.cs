namespace NFCPaymentAPI.Models.Transaction
{
    public class TransactionResponseDTO
    {
            public string Status { get; set; }
            public string Message { get; set; }

            // Offline eligibility info
            public string UID { get; set; }
            public int OfflineTripCount { get; set; }
            public decimal RemainingBalance { get; set; }
        }
}
