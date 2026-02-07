namespace NFCPaymentAPI.Models.FareCalculate
{
    public class CalculateFareResponseDTO
    {
        public int FromStopID { get; set; }
        public int ToStopID { get; set; }
        public decimal Fare { get; set; }
    }
}
