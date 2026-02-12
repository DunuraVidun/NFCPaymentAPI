using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.RevenueReport;

namespace NFCPaymentAPI.Services
{
    public class RevenueReportService
    {
        private readonly IRevenueReportRepository _repository;
        public RevenueReportService(IRevenueReportRepository revenueReportRepository)
        {
            _repository = revenueReportRepository;
        }
        public RevenueReportDTO GetRevenueReport(int ownerId)
        {
            return _repository.GetRevenueReport(ownerId);
        }
    }
}
