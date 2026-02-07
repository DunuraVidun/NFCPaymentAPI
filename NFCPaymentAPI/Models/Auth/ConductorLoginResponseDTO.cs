namespace NFCPaymentAPI.Models.Auth
{
    public class ConductorLoginResponseDTO 
    {
        public int UserID { get; set; }
        public string Name { get; set; } = null!;
        public string EmpNo { get; set; } = null!;

        public int? BusID { get; set; }
        public int? RouteID { get; set; }
        public string? BusNumberPlate { get; set; }
        public string? CompanyName { get; set; }
    }
}
