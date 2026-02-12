using Microsoft.Data.SqlClient;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.RouteDetails;
using System.Data;

namespace NFCPaymentAPI.DataAccess
{
    public class RouteDataRepository : IRouteDataRepository
    {
        private readonly string _connectionString;

        public RouteDataRepository(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }   
        public async Task<RouteDataDTO?> GetRouteDataAsync(int routeId)
        {
            RouteDataDTO? routeData = null;

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(@"
                    SELECT 
                        r.RouteName,
                        s.StopID,
                        s.StopName,
                        s.OrderNo
                    FROM Route r
                    INNER JOIN Stops s ON r.RouteID = s.RouteID
                    WHERE r.RouteID = @RouteID
                    ORDER BY s.OrderNo
                    ", conn);

            cmd.Parameters.Add("@RouteID", SqlDbType.Int).Value = routeId;

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync()) 
            {
                if (routeData == null)
                {
                    routeData = new RouteDataDTO
                    {
                        RouteName = reader.GetString(0),
                        Stops = new List<StopDTO>()
                    };
                }

                routeData.Stops.Add(new StopDTO
                {
                    StopID = reader.GetInt32(1),
                    StopName = reader.GetString(2),
                    OrderNo = reader.GetInt32(3)
                });
            }
            return routeData;
        }
    }
}
