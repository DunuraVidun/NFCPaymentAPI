namespace NFCPaymentAPI.Models.FareCalculate
{
    public class FareServiceResult
    {
        public CalculateFareResponseDTO? Data { get; set; }
        public string? ErrorMessage { get; set; }
        public int StatusCode { get; set; }
    }
}
