using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.Report;
using NFCPaymentAPI.Models.RevenueReport;

namespace NFCPaymentAPI.Services
{
    public class ReportService
    {
        private readonly IReportRepository _repository;
        public ReportService(IReportRepository ReportRepository)
        {
            _repository = ReportRepository;
        }
        public RevenueReportDTO GetRevenueReport(int ownerId)
        {
            return _repository.GetRevenueReport(ownerId);
        }

        public List<TripDetailsDTO> GetTripDetailsByUser(int userId)
        {
            return _repository.GetTripsByUser(userId);
        }
    }
}
