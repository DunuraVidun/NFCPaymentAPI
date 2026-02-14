namespace NFCPaymentAPI.Models.Transaction
{
    public class TicketDTO
    {
        public string CompanyName { get; set; }
        public string RouteName { get; set; }
        public string FromStop { get; set; }
        public string ToStop { get; set; }
        public decimal Fare { get; set; }
        public DateTime DateTime { get; set; }
        public string Status { get; set; }
    }
}
