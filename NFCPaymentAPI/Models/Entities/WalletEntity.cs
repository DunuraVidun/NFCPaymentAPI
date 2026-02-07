namespace NFCPaymentAPI.Models.Entities
{
    public class WalletEntity
    {
        public int WalletID { get; set; }
        public int UserID { get; set; }
        public decimal Balance { get; set; }
    }
}
