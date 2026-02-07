namespace NFCPaymentAPI.Models.Entities
{
    public class RideEntity
    {
        public int RideID { get; set; }
        public string CardUID { get; set; }
        public int RouteID { get; set; }
        public int FromStopID { get; set; }
        public int ToStopID { get; set; }
        public decimal Fare { get; set; }
        public int BusID { get; set; }
        public int ConductorUserID { get; set; }
        public DateTime DateTime { get; set; }
    }
}
