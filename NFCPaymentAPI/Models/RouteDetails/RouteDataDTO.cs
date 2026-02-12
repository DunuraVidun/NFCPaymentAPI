namespace NFCPaymentAPI.Models.RouteDetails
{
    public class RouteDataDTO
    {
        public string RouteName { get; set; } = null!;
        public List<StopDTO> Stops { get; set; } = new();
    }
}
