using Microsoft.Data.SqlClient;
using NFCPaymentAPI.DataAccess.Interfaces;
using System.Data;

namespace NFCPaymentAPI.DataAccess
{

    public class FareCalculateRepository : IFareCalculateRepository
    {
        private readonly string _connectionString;

        public FareCalculateRepository(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }
        public (int orderFrom, int orderTo)? GetStopOrders(int fromStopId, int toStopId, int routeId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = new SqlCommand(@"
                SELECT 
                    (SELECT OrderNo FROM Stops WHERE StopID = @from AND RouteID = @route),
                    (SELECT OrderNo FROM Stops WHERE StopID = @to AND RouteID = @route)", conn);

            cmd.Parameters.Add("@from", SqlDbType.Int).Value = fromStopId;
            cmd.Parameters.Add("@to", SqlDbType.Int).Value = toStopId;
            cmd.Parameters.Add("@route", SqlDbType.Int).Value = routeId;

            using var r = cmd.ExecuteReader();
            if(!r.Read() || r.IsDBNull(0) || r.IsDBNull(1)) return null;

            return (r.GetInt32(0), r.GetInt32(1));
        }

        public bool IsBusAssignedToRoute(int busId, int routeId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = new SqlCommand(@"
            SELECT 1 
            FROM Bus
            WHERE BusID=@busid AND RouteID=@routeid", conn);

            cmd.Parameters.Add("@busid", SqlDbType.Int).Value = busId;
            cmd.Parameters.Add("@routeid", SqlDbType.Int).Value = routeId;

            return cmd.ExecuteScalar() != null;
        }

        public bool IsConductorAssignedToBus(int conductorUserId, int busId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = new SqlCommand(@"
            SELECT 1
            FROM BusConductor
            WHERE UserID=@uid AND BusID=@busid", conn);

            cmd.Parameters.Add("@uid", SqlDbType.Int).Value = conductorUserId;
            cmd.Parameters.Add("@busid", SqlDbType.Int).Value = busId;

            return cmd.ExecuteScalar() != null;
        }
    }
}
