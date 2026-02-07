using Microsoft.Data.SqlClient;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.Entities;
using System.Data;

namespace NFCPaymentAPI.DataAccess
{
    public class RegisterPassengerRepository : IRegisterPassengerRepository
    {
        private readonly string _connectionString;
        public RegisterPassengerRepository(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }

        public bool UsernameExists(string username)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = new SqlCommand(@"
                    SELECT 1
                    FROM [User]
                    WHERE Username=@u", conn);

            cmd.Parameters.Add("@u", System.Data.SqlDbType.NVarChar, 100).Value = username;
            return cmd.ExecuteScalar() != null;
        }

        public bool NfcCardExists(string uid)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = new SqlCommand(@"
                    SELECT 1
                    FROM NFCCard 
                    WHERE UID = @uid", conn);

            cmd.Parameters.Add("@uid", SqlDbType.NVarChar, 100).Value = uid;

            return cmd.ExecuteScalar() != null;
        }

        public PassengerEntity RegisterPassenger(
            UserEntity user,
            string nic,
            string cardUid)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                // Create User
                var userCmd = new SqlCommand(@"
                    INSERT INTO [User] (Name, Role, Username, Password)
                    OUTPUT INSERTED.UserID
                    VALUES (@n, 'Passenger', @u, @p)",conn, tx);

                userCmd.Parameters.AddWithValue("@n", user.Name);
                userCmd.Parameters.AddWithValue("@u", user.Username);
                userCmd.Parameters.AddWithValue("@p", user.Password);

                int userId = (int)userCmd.ExecuteScalar()!;

                // Create Passenger
                var passengerCmd = new SqlCommand(
                    "INSERT INTO Passenger (UserID, NIC) VALUES (@id, @nic)", conn, tx);

                passengerCmd.Parameters.AddWithValue("@id", userId);
                passengerCmd.Parameters.AddWithValue("@nic", nic);
                passengerCmd.ExecuteNonQuery();

                // Create Wallet
                var walletCmd = new SqlCommand(
                    "INSERT INTO Wallet (UserID, Balance) VALUES (@id, 0.00)",conn, tx);

                walletCmd.Parameters.AddWithValue("@id", userId);
                walletCmd.ExecuteNonQuery();

                // Create NFC card
                var cardCmd = new SqlCommand(@"
                    INSERT INTO NFCCard (UID, Status, UserID)
                    VALUES (@uid, 'Active', @id)",conn, tx);

                cardCmd.Parameters.AddWithValue("@uid", cardUid);
                cardCmd.Parameters.AddWithValue("@id", userId);
                cardCmd.ExecuteNonQuery();

                tx.Commit();

                return new PassengerEntity
                {
                    UserID = userId,
                    NIC = nic,
                    WalletBalance = 0.00m
                };
            }
            catch
            {
                tx.Rollback(); 
                throw;
            }
        }
    }
}
