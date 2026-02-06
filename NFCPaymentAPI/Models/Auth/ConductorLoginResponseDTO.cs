namespace NFCPaymentAPI.Models.Auth
{
    public class ConductorLoginResponseDTO 
    {
        public int UserID { get; set; }
        public string Name { get; set; }

        public string EmpNo { get; set; }
        public int BusID { get; set; }
        public int RouteID { get; set; }

        public string BusNumberPlate { get; set; }
        public string CompanyName { get; set; }
    }
}
