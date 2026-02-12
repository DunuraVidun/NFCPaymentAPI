namespace NFCPaymentAPI.Models.RevenueReport
{
    public class MonthlyRevenueDTO
    {
        public int RevenueYear { get; set; }
        public int RevenueMonth { get; set; }
        public int TotalRides { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
