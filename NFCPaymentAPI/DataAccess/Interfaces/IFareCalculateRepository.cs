namespace NFCPaymentAPI.DataAccess.Interfaces
{
    public interface IFareCalculateRepository
    {
        bool IsConductorAssignedToBus(int conductorUserId, int busId);
        bool IsBusAssignedToRoute(int busId, int routeId);
        (int orderFrom, int orderTo)? GetStopOrders(int fromStopId, int toStopId, int routeId);
    }
}
