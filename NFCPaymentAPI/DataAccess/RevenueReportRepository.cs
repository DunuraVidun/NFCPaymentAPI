using Microsoft.Data.SqlClient;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.RevenueReport;
using System.Data;

namespace NFCPaymentAPI.DataAccess
{
    public class RevenueReportRepository : IRevenueReportRepository
    {
        private readonly string _connectionString;

        public RevenueReportRepository(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }
        public RevenueReportDTO GetRevenueReport(int ownerId)
        {
            var report = new RevenueReportDTO();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            // Get daily revenue
            using (var cmd = new SqlCommand(@"
                    SELECT RevenueDate, TotalRides, TotalRevenue 
                    FROM vw_DailyRevenue 
                    WHERE OwnerID = @ownerId", conn))
            {
                cmd.Parameters.Add(@"ownerId", SqlDbType.Int).Value = ownerId;

                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    report.DailyRevenue.Add(new DailyRevenueDTO
                    {
                        RevenueDate = reader.GetDateTime(0),
                        TotalRides = reader.GetInt32(1),
                        TotalRevenue = reader.GetDecimal(2)
                    });
                }
                reader.Close();
            }

            // Get monthly revenue
            using (var cmd = new SqlCommand(@"
                    SELECT RevenueYear, RevenueMonth, TotalRides, TotalRevenue 
                    FROM vw_MonthlyRevenue 
                    WHERE OwnerID = @ownerId", conn))
            {
                cmd.Parameters.Add("@ownerId", SqlDbType.Int).Value = ownerId;

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    report.MonthlyRevenue.Add(new MonthlyRevenueDTO
                    {
                        RevenueYear = reader.GetInt32(0),
                        RevenueMonth = reader.GetInt32(1),
                        TotalRides = reader.GetInt32(2),
                        TotalRevenue = reader.GetDecimal(3)
                    });
                }
                reader.Close();
            }

            // Get yearly revenue
            using (var cmd = new SqlCommand(@"
                    SELECT RevenueYear, TotalRides, TotalRevenue 
                    FROM vw_YearlyRevenue 
                    WHERE OwnerID = @ownerId", conn))
            {
                cmd.Parameters.Add("@ownerId", SqlDbType.Int).Value = ownerId;

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    report.YearlyRevenue.Add(new YearlyRevenueDTO
                    {
                        RevenueYear = reader.GetInt32(0),
                        TotalRides = reader.GetInt32(1),
                        TotalRevenue = reader.GetDecimal(2)
                    });
                }
                reader.Close();
            }
            return report;
        }
    }
}
