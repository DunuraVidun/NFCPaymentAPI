using Microsoft.AspNetCore.Routing;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.FareCalculate;

namespace NFCPaymentAPI.Services
{
    public class FareCalculateService
    {
        // Repository dependency
        private readonly IFareCalculateRepository _repo;
        public FareCalculateService(IFareCalculateRepository repo)
        {
            _repo = repo;
        }

        public FareServiceResult? CalculateFare(CalculateFareRequestDTO dto)
        {
            // Same stop check
            if (dto.FromStopID == dto.ToStopID) 
                return new FareServiceResult { ErrorMessage = "Source and destination stops cannot be the same.", StatusCode = 400}; 

            // Validate user, bus, route, and stop relationships
            if (!_repo.IsConductorAssignedToBus(dto.UserID, dto.BusID)) 
                return new FareServiceResult { ErrorMessage = "Conductor is not assigned to this bus.", StatusCode = 403};

            if (!_repo.IsBusAssignedToRoute(dto.BusID, dto.RouteID)) 
                return new FareServiceResult { ErrorMessage = "The bus is not assigned to the selected route.", StatusCode = 403};

            var orders = _repo.GetStopOrders(dto.FromStopID, dto.ToStopID, dto.RouteID);

            if(orders==null) 
                return new FareServiceResult { ErrorMessage = "One or both stops were not found on this route.", StatusCode = 404};

            // Calculate distance based on stop orders
            var distance = Math.Abs(orders.Value.orderTo - orders.Value.orderFrom);

            // sample fare calculation logic: base fare + distance-based fare
            decimal fare = distance * 40m;

            return new FareServiceResult
            {
                StatusCode = 200,
                Data = new CalculateFareResponseDTO
                {
                    FromStopID = dto.FromStopID,
                    ToStopID = dto.ToStopID,
                    Fare = fare
                }
            };
        }
    }
}
