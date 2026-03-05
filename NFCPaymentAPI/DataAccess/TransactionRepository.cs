using Microsoft.Data.SqlClient;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.Entities;
using NFCPaymentAPI.Models.Transaction;
using System.Data;

namespace NFCPaymentAPI.DataAccess
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly string _connectionString;
        public TransactionRepository(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }

        public NFCCardEntity GetCard(string uid)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = new SqlCommand(@"
                SELECT UID, Status, OfflineTripCount, UserID
                FROM NFCCard
                WHERE UID = @uid", conn);

            cmd.Parameters.Add("@uid", SqlDbType.NVarChar, 100).Value = uid;

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new NFCCardEntity
            {
                UID = r.GetString(0),
                Status = r.GetString(1),
                OfflineTripCount = r.GetInt32(2),
                UserID = r.GetInt32(3)
            };
        }

        public bool IsBusAssignedToRoute(int busId, int routeId, SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                    SELECT 1
                    FROM Bus
                    WHERE BusID = @busid AND RouteID = @routeid",
                            conn, tx);

            cmd.Parameters.Add("@busid", SqlDbType.Int).Value = busId;
            cmd.Parameters.Add("@routeid", SqlDbType.Int).Value = routeId;

            return cmd.ExecuteScalar() != null;
        }


        public bool IsConductorAssignedToBus(int conductorUserId, int busId, SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                    SELECT 1
                    FROM BusConductor
                    WHERE UserID = @uid AND BusID = @busid",
                            conn, tx);

            cmd.Parameters.Add("@uid", SqlDbType.Int).Value = conductorUserId;
            cmd.Parameters.Add("@busid", SqlDbType.Int).Value = busId;

            return cmd.ExecuteScalar() != null;
        }


        public WalletEntity GetWalletByUser(
            int userId, SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                SELECT WalletID, Balance, UserID
                FROM Wallet
                WHERE UserID = @id",
                conn, tx);

            cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new WalletEntity
            {
                WalletID = r.GetInt32(0),
                Balance = r.GetDecimal(1),
                UserID = r.GetInt32(2)
            };
        }

        public WalletEntity GetOwnerWalletByBus(
            int busId, SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                SELECT w.WalletID, w.Balance, w.UserID
                FROM Bus b
                JOIN Wallet w ON b.UserID = w.UserID
                WHERE b.BusID = @id",
                conn, tx);

            cmd.Parameters.Add("@id", SqlDbType.Int).Value = busId;

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new WalletEntity
            {
                WalletID = r.GetInt32(0),
                Balance = r.GetDecimal(1),
                UserID = r.GetInt32(2)
            };
        }

        public (int orderFrom, int orderTo)? GetStopOrders(int fromStopId, int toStopId, int routeId,SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                SELECT
                    (SELECT OrderNo FROM Stops WHERE StopID = @from AND RouteID = @route),
                    (SELECT OrderNo FROM Stops WHERE StopID = @to AND RouteID = @route)",
                conn, tx);

            cmd.Parameters.Add("@from", SqlDbType.Int).Value = fromStopId;
            cmd.Parameters.Add("@to", SqlDbType.Int).Value = toStopId;
            cmd.Parameters.Add("@route", SqlDbType.Int).Value = routeId;

            using var r = cmd.ExecuteReader();
            if (!r.Read() || r.IsDBNull(0) || r.IsDBNull(1))
                return null;

            return (r.GetInt32(0), r.GetInt32(1));
        }

        public int InsertRide(RideEntity ride, SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                INSERT INTO Ride
                (UID, RouteID, FromStop, ToStop, Fare, BusID, UserID)
                OUTPUT INSERTED.RideID
                VALUES (@uid,@route,@from,@to,@fare,@bus,@conductor)",
                conn, tx);

            cmd.Parameters.Add("@uid", SqlDbType.NVarChar, 100).Value = ride.CardUID;
            cmd.Parameters.Add("@route", SqlDbType.Int).Value = ride.RouteID;
            cmd.Parameters.Add("@from", SqlDbType.Int).Value = ride.FromStopID;
            cmd.Parameters.Add("@to", SqlDbType.Int).Value = ride.ToStopID;
            cmd.Parameters.Add("@fare", SqlDbType.Decimal).Value = ride.Fare;
            cmd.Parameters.Add("@bus", SqlDbType.Int).Value = ride.BusID;
            cmd.Parameters.Add("@conductor", SqlDbType.Int).Value = ride.ConductorUserID;

            return (int)cmd.ExecuteScalar();
        }

        public void InsertTransaction(TransactionEntity transaction, SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                INSERT INTO [Transaction]
                (FromWallet, ToWallet, Type, Amount, Status, RideID)
                VALUES (@from,@to,'FARE',@amt,'SUCCESS',@ride)",
                conn, tx);

            cmd.Parameters.Add("@from", SqlDbType.Int).Value = transaction.FromWalletID;
            cmd.Parameters.Add("@to", SqlDbType.Int).Value = transaction.ToWalletID;
            cmd.Parameters.Add("@amt", SqlDbType.Decimal).Value = transaction.Amount;
            cmd.Parameters.Add("@ride", SqlDbType.Int).Value = transaction.RideID;

            cmd.ExecuteNonQuery();
        }

        public void UpdateWalletBalance(int walletId, decimal newBalance,SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                UPDATE Wallet
                SET Balance = Balance + @b
                WHERE WalletID = @id",
                conn, tx);

            cmd.Parameters.Add("@b", SqlDbType.Decimal).Value = newBalance;
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = walletId;

            cmd.ExecuteNonQuery();
        }
                                
        public TicketDTO? GetTicketByUser(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = new SqlCommand(@"
                    SELECT TOP 1 
                            CompanyName, RouteName, FromStop, ToStop, Fare, DateTime, Status
                    FROM vw_ViewTicket
                    WHERE UserID = @userId
                    ORDER BY DateTime DESC", conn);

            cmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new TicketDTO
            {
                CompanyName = reader.GetString(0),
                RouteName = reader.GetString(1),
                FromStop = reader.GetString(2),
                ToStop = reader.GetString(3),
                Fare = reader.GetDecimal(4),
                DateTime = reader.GetDateTime(5),
                Status = reader.GetString(6)
            };
        }

        public int InsertTopUpTransaction(int walletId, decimal amount, SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                    INSERT INTO [Transaction]
                    (FromWallet, ToWallet, Type, Amount, Status, RideID)
                    OUTPUT INSERTED.TransactionID
                    VALUES (NULL, @to, 'TOPUP', @amt, 'SUCCESS', NULL)",
                    conn, tx);

            cmd.Parameters.Add("@to", SqlDbType.Int).Value = walletId;
            cmd.Parameters.Add("@amt", SqlDbType.Decimal).Value = amount;

            return (int)cmd.ExecuteScalar();
        }

        public void InsertTopupLink(int userId, int walletId, int transactionId, SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                    INSERT INTO Topup (PassengerUserID, WalletID, TransactionID)
                    VALUES (@uid, @wid, @tid)", conn, tx);

            cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
            cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletId;
            cmd.Parameters.Add("@tid", SqlDbType.Int).Value = transactionId;

            cmd.ExecuteNonQuery();
        }

        public void UpdateOfflineTripCount(string uid, int count, SqlConnection conn, SqlTransaction tx)
        {
            using var cmd = new SqlCommand(@"
                    UPDATE NFCCard
                    SET OfflineTripCount = @count
                    WHERE UID = @uid", conn, tx);

            cmd.Parameters.AddWithValue("@count", count);
            cmd.Parameters.AddWithValue("@uid", uid);

            cmd.ExecuteNonQuery();
        }
    }
}
