using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Data.SqlClient;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.Entities;
using NFCPaymentAPI.Models.PassengerRegistration;
using NFCPaymentAPI.Models.Transaction;
using Stripe;

namespace NFCPaymentAPI.Services
{
    public class TransactionService
    {
        private readonly ITransactionRepository _repository;
        private readonly string _connectionString;

        public TransactionService(ITransactionRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }

        public TransactionResponseDTO ProcessTransaction(TransactionRequestDTO dto)
        {

            if (dto.FromStopID == dto.ToStopID)
                throw new BusinessValidationException("Boarding and destination stops cannot be the same.");

            var card = _repository.GetCard(dto.UID);

            // Validate card existence and status
            if (card == null)
            {
                throw new BusinessValidationException("The scanned NFC card is not registered.");
            }

            if (!card.Status.Equals("Active", StringComparison.OrdinalIgnoreCase)) 
            {
                throw new BusinessValidationException($"Transaction denied. Card is {card.Status}.");

            }

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                //Bus assigned to route validation
                if (!_repository.IsBusAssignedToRoute(dto.BusID, dto.RouteID, conn, tx))
                    throw new BusinessValidationException("The bus is not assigned to this route.");

                // Conductor assigned to bus validation
                if (!_repository.IsConductorAssignedToBus(dto.ConductorUserID, dto.BusID, conn, tx))
                    throw new BusinessValidationException("Conductor is not assigned to this bus.");

                // Stop validation
                var orders = _repository.GetStopOrders(dto.FromStopID, dto.ToStopID, dto.RouteID, conn, tx);

                if (orders == null)
                    throw new BusinessValidationException("Invalid route or stop selection.");

                // Calculate distance and fare
                var distance = Math.Abs(orders.Value.orderTo - orders.Value.orderFrom);

                decimal fare = distance * 40m;

                // Validate fare
                if (dto.Fare != fare)
                {
                    throw new BusinessValidationException($"Fare discrepancy. Expected: {fare}, Got: {dto.Fare}.");
                }

                var passengerWallet =_repository.GetWalletByUser(card.UserID, conn, tx);

                // Check if the passenger has a wallet
                if (passengerWallet == null)
                {
                    throw new BusinessValidationException("Passenger wallet not found.");
                }

                var ownerWallet =_repository.GetOwnerWalletByBus(dto.BusID, conn, tx);
                
                // Check if the bus owner has a wallet
                if (ownerWallet == null)
                {
                    throw new BusinessValidationException("Bus owner wallet not found.");
                }

                // Validate sufficient balance in passenger wallet
                if (passengerWallet.Balance < fare) 
                {
                    throw new BusinessValidationException("Insufficient balance.");

                }

                // Perform the transaction
                var rideId = _repository.InsertRide(new RideEntity
                {
                    CardUID = dto.UID,
                    RouteID = dto.RouteID,
                    FromStopID = dto.FromStopID,
                    ToStopID = dto.ToStopID,
                    Fare = fare,
                    BusID = dto.BusID,
                    ConductorUserID = dto.ConductorUserID
                }, conn, tx);

                // Deduct fare from passenger wallet
                _repository.UpdateWalletBalance(
                    passengerWallet.WalletID,
                    passengerWallet.Balance - fare,
                    conn, tx);

                // Credit fare to owner wallet
                _repository.InsertTransaction(new TransactionEntity
                {
                    FromWalletID = passengerWallet.WalletID,
                    ToWalletID = ownerWallet.WalletID,
                    Amount = fare,
                    RideID = rideId
                }, conn, tx);

                decimal newPassengerBalance = passengerWallet.Balance - fare;


                // Update owner wallet balance
                _repository.UpdateWalletBalance(
                    ownerWallet.WalletID,
                    ownerWallet.Balance + fare,
                    conn, tx);

                tx.Commit();

                return new TransactionResponseDTO
                {
                    Status = "SUCCESS",
                    Message = "Payment completed successfully.",
                    UID = card.UID,
                    OfflineTripCount = card.OfflineTripCount,
                    RemainingBalance = newPassengerBalance
                };
            }
            catch
            {
                tx.Rollback(); 
                throw;
            }
        }

        public TicketDTO? GetLatestTicketByUser(int userId)
        {
            return _repository.GetTicketByUser(userId);
        }
    }
}
