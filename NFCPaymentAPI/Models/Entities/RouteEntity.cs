namespace NFCPaymentAPI.Models.Entities
{
    public class RouteEntity
    {
        public int RouteID { get; set; }
        public string RouteName { get; set; }

        public ICollection<StopEntity> Stops { get; set; } = new List<StopEntity>();

    }
}
