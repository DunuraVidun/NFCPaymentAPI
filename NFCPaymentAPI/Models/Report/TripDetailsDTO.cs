namespace NFCPaymentAPI.Models.Report
{
    public class TripDetailsDTO
    {
        public string UID { get; set; } = null!;
        public DateTime TripDateTime { get; set; }
        public string RouteName { get; set; } = null!;
        public string Boarding { get; set; } = null!;
        public string Destination { get; set; } = null!;
        public decimal Fare { get; set; }
        public string Status { get; set; } = null!;
        public string NumberPlate { get; set; } = null!;
    }
}
