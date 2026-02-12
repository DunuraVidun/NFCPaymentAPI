namespace NFCPaymentAPI.Models.Entities
{
    public class StopEntity
    {
        public int StopID { get; set; }
        public int RouteID { get; set; }
        public string StopName { get; set; }
        public int OrderNo { get; set; }

        public RouteEntity Route { get; set; } = null!;
    }
}
