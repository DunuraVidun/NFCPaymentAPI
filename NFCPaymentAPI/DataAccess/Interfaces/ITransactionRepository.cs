using Microsoft.Data.SqlClient;
using NFCPaymentAPI.Models.Entities;
using NFCPaymentAPI.Models.Transaction;

public interface ITransactionRepository
{
    NFCCardEntity GetCard(string uid);

    WalletEntity GetWalletByUser(int userId, SqlConnection conn, SqlTransaction tx);
    WalletEntity GetOwnerWalletByBus(int busId, SqlConnection conn, SqlTransaction tx);
    bool IsConductorAssignedToBus(int conductorUserId, int busId, SqlConnection conn, SqlTransaction tx);
    bool IsBusAssignedToRoute(int busId, int routeId, SqlConnection conn, SqlTransaction tx);
    (int orderFrom, int orderTo)? GetStopOrders(int fromStopId, int toStopId, int routeId, SqlConnection conn, SqlTransaction tx);

    int InsertRide(RideEntity ride, SqlConnection conn, SqlTransaction tx);
    void InsertTransaction(TransactionEntity transaction, SqlConnection conn, SqlTransaction tx);
    void UpdateWalletBalance(int walletId, decimal newBalance, SqlConnection conn, SqlTransaction tx);
    TicketDTO? GetTicketByUser(int userId);

    int InsertTopUpTransaction(int walletId, decimal amount, SqlConnection conn, SqlTransaction tx);

    void InsertTopupLink(int userId, int walletId, int transactionId, SqlConnection conn, SqlTransaction tx);
    public void UpdateOfflineTripCount(string uid, int count, SqlConnection conn, SqlTransaction tx);
}
