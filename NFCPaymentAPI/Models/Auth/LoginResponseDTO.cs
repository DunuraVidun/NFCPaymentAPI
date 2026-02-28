namespace NFCPaymentAPI.Models.Auth
{
    public class LoginResponseDTO
    {
        public string Role { get; set; } = null!;
        public object Data { get; set; } = null!;
    }
}
