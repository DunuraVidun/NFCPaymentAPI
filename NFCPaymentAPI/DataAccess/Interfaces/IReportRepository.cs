using NFCPaymentAPI.Models.Report;
using NFCPaymentAPI.Models.RevenueReport;

namespace NFCPaymentAPI.DataAccess.Interfaces
{
    public interface IReportRepository
    {
        public RevenueReportDTO GetRevenueReport(int ownerId);
        List<TripDetailsDTO> GetTripsByUser(int userId);

    }
}
