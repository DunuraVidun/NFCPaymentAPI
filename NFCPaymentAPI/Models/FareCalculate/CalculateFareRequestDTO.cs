namespace NFCPaymentAPI.Models.FareCalculate
{
    public class CalculateFareRequestDTO
    {
        public int UserID { get; set; }
        public int BusID { get; set; }
        public int RouteID { get; set; }
        public int FromStopID { get; set; }
        public int ToStopID { get; set; }
    }
}
