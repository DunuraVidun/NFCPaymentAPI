using Microsoft.Data.SqlClient;
using NFCPaymentAPI.Models.Topup;
using Stripe;

namespace NFCPaymentAPI.Services
{
    public class WalletTopupService
    {
        private readonly ITransactionRepository _repository;
        private readonly string _connectionString;

        public WalletTopupService(ITransactionRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }

        //Create PaymentIntent
        public PaymentIntentResponseDTO CreatePaymentIntent(decimal amount)
        {
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(amount * 100),
                Currency = "usd", 
                PaymentMethodTypes = new List<string> { "card" }
            };

            var service = new PaymentIntentService();
            var intent = service.Create(options);

            return new PaymentIntentResponseDTO
            {
                ClientSecret = intent.ClientSecret,
                PaymentIntentId = intent.Id
            };
        }

        // Confirm payment & update wallet
        public async Task<object> ConfirmTopUp(int userId, string paymentIntentId, decimal amount)
        {
            var service = new PaymentIntentService();
            var intent = await service.GetAsync(paymentIntentId);

            if (intent.Status != "succeeded")
            {
                return new
                {
                    success = false,
                    message = $"Payment not completed. Current status: {intent.Status}"
                };
            }

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                var wallet = _repository.GetWalletByUser(userId, conn, tx);

                if (wallet == null)
                {
                    tx.Rollback();
                    return new { success = false, message = "Wallet not found." };
                }

                // verify amount matches the one from Stripe (convert from cents to dollars)
                decimal stripeAmount = intent.Amount / 100m;

                if (stripeAmount != amount)
                {
                    return new { success = false, message = "Amount mismatch detected." };
                }

                _repository.UpdateWalletBalance(wallet.WalletID, stripeAmount, conn, tx);

                int transactionId = _repository.InsertTopUpTransaction(wallet.WalletID, amount, conn, tx);

                _repository.InsertTopupLink(userId,wallet.WalletID,transactionId,conn,tx);

                tx.Commit();

                return new
                {
                    success = true,
                    message = "Top-up successful"
                };
            }
            catch (Exception ex)
            {
                tx.Rollback();

                return new
                {
                    success = false,
                    message = ex.Message
                };
            }
        }

    }
}
