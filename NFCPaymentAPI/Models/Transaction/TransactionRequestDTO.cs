namespace NFCPaymentAPI.Models.Transaction
{
    public class TransactionRequestDTO
    {
        public string UID { get; set; }
        public int FromStopID { get; set; }
        public int ToStopID { get; set; }
        public decimal Fare { get; set; }
        public int BusID { get; set; }
        public int RouteID { get; set; }
        public int ConductorUserID { get; set; }
        public int? OfflineTripCount { get; set; }
    }
}
