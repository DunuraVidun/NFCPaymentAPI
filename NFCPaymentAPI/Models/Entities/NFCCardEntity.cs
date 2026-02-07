namespace NFCPaymentAPI.Models.Entities
{
    public class NFCCardEntity
    {
        public string UID { get; set; }
        public string Status { get; set; }
        public int UserID { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
