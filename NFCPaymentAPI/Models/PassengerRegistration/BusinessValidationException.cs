namespace NFCPaymentAPI.Models.PassengerRegistration
{
    public class BusinessValidationException : Exception
    { 
        public BusinessValidationException(string message): base(message) { }
    }
}
