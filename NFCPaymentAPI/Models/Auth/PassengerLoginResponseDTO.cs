namespace NFCPaymentAPI.Models.Auth
{
    public class PassengerLoginResponseDTO 
    {
        public int UserID { get; set; }
        public string Name { get; set; }
        public string NIC { get; set; }
        public decimal WalletBalance { get; set; }
    }
}
