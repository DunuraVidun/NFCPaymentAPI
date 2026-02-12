using NFCPaymentAPI.Models.RouteDetails;

namespace NFCPaymentAPI.DataAccess.Interfaces
{
    public interface IRouteDataRepository
    {
        Task<RouteDataDTO?> GetRouteDataAsync(int routeId);
    }
}
