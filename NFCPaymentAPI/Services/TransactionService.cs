using Microsoft.Data.SqlClient;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.Entities;
using NFCPaymentAPI.Models.PassengerRegistration;
using NFCPaymentAPI.Models.Transaction;

namespace NFCPaymentAPI.Services
{
    public class TransactionService
    {
        private const int MAX_OFFLINE_TRIPS = 5;
        private readonly ITransactionRepository _repository;
        private readonly string _connectionString;

        public TransactionService(ITransactionRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _connectionString = configuration["ConnectionStrings:SqlServerDB"] ?? "";
        }

        // Online Transaction
        public TransactionResponseDTO ProcessTransaction(TransactionRequestDTO dto)
        {
            if (dto.FromStopID == dto.ToStopID)
                throw new BusinessValidationException("Boarding and destination stops cannot be the same.");

            var card = _repository.GetCard(dto.UID);

            if (card == null)
                throw new BusinessValidationException("The scanned NFC card is not registered.");

            if (!card.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                throw new BusinessValidationException($"Transaction denied. Card is {card.Status}.");

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                if (!_repository.IsBusAssignedToRoute(dto.BusID, dto.RouteID, conn, tx))
                    throw new BusinessValidationException("The bus is not assigned to this route.");

                if (!_repository.IsConductorAssignedToBus(dto.ConductorUserID, dto.BusID, conn, tx))
                    throw new BusinessValidationException("Conductor is not assigned to this bus.");

                var orders = _repository.GetStopOrders(dto.FromStopID, dto.ToStopID, dto.RouteID, conn, tx);

                if (orders == null)
                    throw new BusinessValidationException("Invalid route or stop selection.");

                var distance = Math.Abs(orders.Value.orderTo - orders.Value.orderFrom);
                decimal fare = distance * 40m;

                if (dto.Fare != fare)
                    throw new BusinessValidationException($"Fare discrepancy. Expected: {fare}, Got: {dto.Fare}.");

                var passengerWallet = _repository.GetWalletByUser(card.UserID, conn, tx);
                if (passengerWallet == null)
                    throw new BusinessValidationException("Passenger wallet not found.");

                var ownerWallet = _repository.GetOwnerWalletByBus(dto.BusID, conn, tx);
                if (ownerWallet == null)
                    throw new BusinessValidationException("Bus owner wallet not found.");

                if (passengerWallet.Balance < fare)
                    throw new BusinessValidationException("Insufficient balance.");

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

                // Deduct passenger wallet 
                _repository.UpdateWalletBalance(passengerWallet.WalletID, -fare, conn, tx);

                // Credit owner wallet 
                _repository.UpdateWalletBalance(ownerWallet.WalletID, fare, conn, tx);

                _repository.InsertTransaction(new TransactionEntity
                {
                    FromWalletID = passengerWallet.WalletID,
                    ToWalletID = ownerWallet.WalletID,
                    Amount = fare,
                    RideID = rideId
                }, conn, tx);

                // reset offline trips after successful online payment
                _repository.UpdateOfflineTripCount(card.UID, MAX_OFFLINE_TRIPS, conn, tx);

                tx.Commit();

                return new TransactionResponseDTO
                {
                    Status = "SUCCESS",
                    Message = "Payment completed successfully.",
                    UID = card.UID,
                    OfflineTripCount = MAX_OFFLINE_TRIPS,
                    RemainingBalance = passengerWallet.Balance - fare
                };
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        //Offline Sync
        public List<OfflineSyncResponseDTO> SyncOfflineTransactions(List<TransactionRequestDTO> transactions)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            var responseMap = new Dictionary<string, OfflineSyncResponseDTO>();
            var otcTracker = new Dictionary<string, int>();
            var balanceTracker = new Dictionary<string, decimal>();

            try
            {
                foreach (var dto in transactions)
                {
                    var card = _repository.GetCard(dto.UID);

                    if (dto.FromStopID == dto.ToStopID)
                        continue;

                    if (card == null || !card.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                        continue;

                    // Track lowest OTC
                    if (!otcTracker.ContainsKey(dto.UID))
                        otcTracker[dto.UID] = dto.OfflineTripCount ?? card.OfflineTripCount;
                    else if (dto.OfflineTripCount.HasValue)
                        otcTracker[dto.UID] = Math.Min(otcTracker[dto.UID], dto.OfflineTripCount.Value);

                    if (!balanceTracker.ContainsKey(dto.UID))
                    {
                        var wallet = _repository.GetWalletByUser(card.UserID, conn, tx);
                        if (wallet == null)
                            continue;

                        balanceTracker[dto.UID] = wallet.Balance;
                    }

                    if (!_repository.IsBusAssignedToRoute(dto.BusID, dto.RouteID, conn, tx))
                        continue;

                    if (!_repository.IsConductorAssignedToBus(dto.ConductorUserID, dto.BusID, conn, tx))
                        continue;

                    var orders = _repository.GetStopOrders(dto.FromStopID, dto.ToStopID, dto.RouteID, conn, tx);
                    if (orders == null)
                        continue;

                    var distance = Math.Abs(orders.Value.orderTo - orders.Value.orderFrom);
                    decimal expectedFare = distance * 40m;

                    if (dto.Fare != expectedFare)
                        continue;

                    var ownerWallet = _repository.GetOwnerWalletByBus(dto.BusID, conn, tx);
                    if (ownerWallet == null)
                        continue;

                    if (balanceTracker[dto.UID] < expectedFare)
                        continue;

                    ProcessOfflineTransactionInternal(dto, conn, tx);

                    balanceTracker[dto.UID] -= expectedFare;

                    responseMap[dto.UID] = new OfflineSyncResponseDTO
                    {
                        UID = dto.UID,
                        RemainingBalance = balanceTracker[dto.UID],
                        OfflineTripCount = otcTracker[dto.UID]
                    };
                }

                foreach (var item in otcTracker)
                {
                    _repository.UpdateOfflineTripCount(item.Key, item.Value, conn, tx);
                }

                tx.Commit();

                return responseMap.Values.ToList();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        // INTERNAL OFFLINE PROCESS 
        private void ProcessOfflineTransactionInternal(TransactionRequestDTO dto, SqlConnection conn, SqlTransaction tx)
        {
            var card = _repository.GetCard(dto.UID);

            if (card == null) return;

            var passengerWallet = _repository.GetWalletByUser(card.UserID, conn, tx);
            var ownerWallet = _repository.GetOwnerWalletByBus(dto.BusID, conn, tx);

            if (passengerWallet == null || ownerWallet == null) return;

            decimal fare = dto.Fare;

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

            _repository.UpdateWalletBalance(passengerWallet.WalletID, -fare, conn, tx);
            _repository.UpdateWalletBalance(ownerWallet.WalletID, fare, conn, tx);

            _repository.InsertTransaction(new TransactionEntity
            {
                FromWalletID = passengerWallet.WalletID,
                ToWalletID = ownerWallet.WalletID,
                Amount = fare,
                RideID = rideId
            }, conn, tx);
        }

        public TicketDTO? GetLatestTicketByUser(int userId)
        {
            return _repository.GetTicketByUser(userId);
        }
    }
}