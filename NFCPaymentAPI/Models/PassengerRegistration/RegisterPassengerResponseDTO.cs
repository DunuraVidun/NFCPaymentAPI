namespace NFCPaymentAPI.Models.PassengerRegistration
{
    public class RegisterPassengerResponseDTO
    {
        public string Name { get; set; } = null!;
        public string NIC { get; set; } = null!;
        public string CardUID { get; set; } = null!;
        public decimal WalletBalance { get; set; }
    }
}
