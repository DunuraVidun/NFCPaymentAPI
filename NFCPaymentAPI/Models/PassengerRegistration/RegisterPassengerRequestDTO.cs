namespace NFCPaymentAPI.Models.PassengerRegistration
{
    public class RegisterPassengerRequestDTO
    {
        public string Name { get; set; } = null!;
        public string NIC { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string CardUID { get; set; } = null!;
    }
}
