namespace NFCPaymentAPI.Models.Transaction
{
    public class PassengerTicketDTO
    {
        public string CompanyName { get; set; }
        public string FromStop { get; set; }
        public string ToStop { get; set; }
        public decimal Fare { get; set; }
        public DateTime DateTime { get; set; }
    }
}
