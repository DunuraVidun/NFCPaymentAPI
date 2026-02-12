namespace NFCPaymentAPI.Models.RevenueReport
{
    public class RevenueReportDTO
    {
        public List<DailyRevenueDTO> DailyRevenue { get; set; } = new ();
        public List<MonthlyRevenueDTO> MonthlyRevenue { get; set; } = new ();
        public List<YearlyRevenueDTO> YearlyRevenue { get; set; } = new ();
    }
}
