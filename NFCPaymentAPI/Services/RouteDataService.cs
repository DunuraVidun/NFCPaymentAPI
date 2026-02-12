using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.RouteDetails;

namespace NFCPaymentAPI.Services
{
    public class RouteDataService
    {
        private readonly IRouteDataRepository _repository;

        public RouteDataService(IRouteDataRepository repository)
        {
            _repository = repository;
        }

        public async Task<RouteDataDTO?> GetRouteDataAsync(int routeId)
        {
            return await _repository.GetRouteDataAsync(routeId);
        }
    } 
}
