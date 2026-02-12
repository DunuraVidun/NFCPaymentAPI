namespace NFCPaymentAPI.Models.RevenueReport
{
    public class DailyRevenueDTO
    {
        public DateTime RevenueDate { get; set; }
        public int TotalRides { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
