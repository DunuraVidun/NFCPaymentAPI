namespace NFCPaymentAPI.Models.Entities
{
    public class ConductorEntity
    {
        public string EmpNo { get; set; }
        public int? BusID { get; set; }
        public int? RouteID { get; set; }
        public string? NumberPlate { get; set; }
        public string? CompanyName { get; set; }
    }
}
