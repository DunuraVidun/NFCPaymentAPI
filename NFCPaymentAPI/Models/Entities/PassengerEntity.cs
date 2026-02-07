namespace NFCPaymentAPI.Models.Entities
{
    public class PassengerEntity
    {
        public int UserID { get; set; }
        public string NIC { get; set; }
        public decimal WalletBalance { get; set; }
    }
}
