namespace NFCPaymentAPI.Models.Entities
{
    public class BusEntity
    {
        public int BusID { get; set; }
        public string NumberPlate { get; set; } = null!;
        public int OwnerUserID { get; set; }
        public int RouteID { get; set; }

    }
}
