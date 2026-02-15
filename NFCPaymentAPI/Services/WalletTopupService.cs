using Microsoft.Data.SqlClient;
using NFCPaymentAPI.DataAccess.Interfaces;
using Stripe;
using System.Data;

namespace NFCPaymentAPI.Services
{
    public class WalletTopupService
    {
        private readonly ITransactionRepository _repository;
        private readonly string _connectionString;

        public WalletTopupService(
            ITransactionRepository repository,
            IConfiguration configuration)
        {
            _repository = repository;
            _connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }

        public string ProcessTopUp(int userId, decimal amount)
        {
            // 1️⃣ Create Stripe PaymentIntent (Test Mode)
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(amount * 100), // cents
                Currency = "usd",
                PaymentMethodTypes = new List<string> { "card" },
            };

            var paymentIntentService = new PaymentIntentService();
            var paymentIntent = paymentIntentService.Create(options);

            if (paymentIntent.Status != "requires_payment_method" &&
                paymentIntent.Status != "requires_confirmation")
            {
                throw new Exception("Stripe payment creation failed.");
            }

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                var wallet = _repository.GetWalletByUser(userId, conn, tx);

                if (wallet == null)
                    throw new Exception("Wallet not found.");

                //Update wallet balance
                decimal newBalance = wallet.Balance + amount;

                _repository.UpdateWalletBalance(
                    wallet.WalletID,
                    newBalance,
                    conn,
                    tx);

                //Insert into Transaction table
                int transactionId =
                    _repository.InsertTopUpTransaction(wallet.WalletID, amount, conn, tx);

                //Insert into Topup ternary table
                _repository.InsertTopupLink(
                    userId,
                    wallet.WalletID,
                    transactionId,
                    conn,
                    tx);

                tx.Commit();

                return "Top-up successful (Stripe Test Mode).";
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
