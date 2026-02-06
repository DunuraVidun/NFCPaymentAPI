using Microsoft.Data.SqlClient;
using NFCPaymentAPI.Models;

namespace NFCPaymentAPI.DataAccess
{
    public class ConductorRepository
    {
        private readonly string connectionString;

        public ConductorRepository(IConfiguration configuration)
        {
            connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }

        public List<ConductorDTO> GetAllConductors()
        {
            var conductors = new List<ConductorDTO>();

            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            string query = @"
                SELECT 
                    u.UserID,
                    u.Name,
                    u.Role,
                    c.EmpNo
                FROM [User] u
                INNER JOIN Conductor c ON u.UserID = c.UserID
            ";

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                conductors.Add(new ConductorDTO
                {
                    UserID = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Role = reader.GetString(2),
                    EmpNo = reader.GetString(3)
                });
            }

            return conductors;
        }
    }
}

