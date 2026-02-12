using NFCPaymentAPI.Models.RevenueReport;

namespace NFCPaymentAPI.DataAccess.Interfaces
{
    public interface IRevenueReportRepository
    {
        public RevenueReportDTO GetRevenueReport(int ownerId);
    }
}
