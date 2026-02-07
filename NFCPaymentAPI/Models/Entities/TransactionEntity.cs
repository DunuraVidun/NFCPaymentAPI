namespace NFCPaymentAPI.Models.Entities
{
    public class TransactionEntity
    {
        public int TransactionID { get; set; }
        public int FromWalletID { get; set; }
        public int ToWalletID { get; set; }
        public string Type { get; set; } 
        public decimal Amount { get; set; }
        public int? RideID { get; set; } 
        public DateTime CreatedAt { get; set; }
    }
}
