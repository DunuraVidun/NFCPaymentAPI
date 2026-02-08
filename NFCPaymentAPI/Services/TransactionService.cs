using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Data.SqlClient;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.Entities;
using NFCPaymentAPI.Models.FareCalculate;
using NFCPaymentAPI.Models.PassengerRegistration;
using NFCPaymentAPI.Models.Transaction;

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

        public PassengerTicketDTO ProcessTransaction(TransactionRequestDTO dto)
        {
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
                var orders = _repository.GetStopOrders(dto.FromStopID, dto.ToStopID, dto.RouteID, conn, tx);

                // Validate that both stops are on the same route and get their order
                if (orders == null) 
                {
                    throw new BusinessValidationException("Invalid route or stop selection.");
                }

                var distance = Math.Abs(orders.Value.orderTo - orders.Value.orderFrom);

                decimal fare = distance * 40m;

                // Validate fare
                if (dto.Fare != fare)
                {
                    throw new BusinessValidationException($"Fare discrepancy. Expected: {fare}, Got: {dto.Fare}.");
                }

                var passengerWallet =_repository.GetWalletByUser(card.UserID, conn, tx);
                var ownerWallet =_repository.GetOwnerWalletByBus(dto.BusID, conn, tx);
                
                // Check if the passenger has a wallet
                if (passengerWallet == null)
                {
                    throw new BusinessValidationException("Passenger wallet not found.");
                }

                // Check if the bus owner has a wallet
                if (ownerWallet == null)
                {
                    throw new BusinessValidationException("Bus owner wallet not found.");
                }

                // Validate sufficient balance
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

                // Update owner wallet balance
                _repository.UpdateWalletBalance(
                    ownerWallet.WalletID,
                    ownerWallet.Balance + fare,
                    conn, tx);

                // Ticket generation details
                var companyName = _repository.GetCompanyNameByBus(dto.BusID, conn, tx);
                var fromStopName = _repository.GetFromStopName(dto.FromStopID, dto.RouteID, conn, tx);
                var toStopName = _repository.GetToStopName(dto.ToStopID, dto.RouteID, conn, tx);

                tx.Commit(); 

                return new PassengerTicketDTO
                {
                    CompanyName = companyName,
                    FromStop = fromStopName,
                    ToStop = toStopName,
                    Fare = fare,
                    DateTime = DateTime.Now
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
