using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models;
using NFCPaymentAPI.Models.Auth;
using NFCPaymentAPI.Models.Entities;
using System.Data;
using System.Runtime.ConstrainedExecution;

namespace NFCPaymentAPI.DataAccess
{
    public class AuthRepository : ILoginRepository
    {
        private readonly string _connectionString;

        public AuthRepository(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }

        public UserEntity? ValidateUser(string username, string password)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(@"
            SELECT UserID, Role, Name
            FROM [User]
            WHERE Username=@u AND Password=@p", conn);

            cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = username;
            cmd.Parameters.Add("@p", SqlDbType.NVarChar, 255).Value = password;

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new UserEntity
            {
                UserID = r.GetInt32(0),
                Role = r.GetString(1),
                Name = r.GetString(2)
            };
        }

        public PassengerEntity? GetPassengerData(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(@"
            SELECT p.NIC, w.Balance
            FROM Passenger p
            JOIN Wallet w ON p.UserID=w.UserID
            WHERE p.UserID=@id", conn);

            cmd.Parameters.Add("@id", SqlDbType.Int).Value= userId;
            using var r = cmd.ExecuteReader();

            if (!r.Read()) return null; 

            return new PassengerEntity
            {

                NIC = r.GetString(0),
                WalletBalance = r.GetDecimal(1)
            };
        }

        public ConductorEntity? GetConductorData(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(@"
            SELECT c.EmpNo, b.BusID, b.RouteID, b.NumberPlate, o.CompanyName
            FROM Conductor c
            JOIN BusConductor bc ON c.UserID=bc.UserID
            JOIN Bus b ON bc.BusID=b.BusID
            JOIN Owner o ON b.UserID=o.UserID
            WHERE c.UserID=@id", conn);

            cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;

            using var r = cmd.ExecuteReader();

            if (!r.Read()) return null;

            return new ConductorEntity
            {
                EmpNo = r.GetString(0),
                BusID = r.IsDBNull(1) ? null : r.GetInt32(1),
                RouteID = r.IsDBNull(2) ? null : r.GetInt32(2),
                NumberPlate = r.IsDBNull(3) ? null : r.GetString(3),
                CompanyName = r.IsDBNull(4) ? null : r.GetString(4)
            };
        }

        public OwnerEntity? GetOwnerData(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(
            "SELECT CompanyName FROM Owner WHERE UserID=@id", conn);

            cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;

            using var r = cmd.ExecuteReader();

            if (!r.Read())
                return null;

            return new OwnerEntity
            {
                CompanyName = r.GetString(0)
            };
        }
    }
}

