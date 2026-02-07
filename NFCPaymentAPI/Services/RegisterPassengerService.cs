using AutoMapper;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.Entities;
using NFCPaymentAPI.Models.PassengerRegistration;

namespace NFCPaymentAPI.Services
{
    public class RegisterPassengerService
    {
        private readonly IRegisterPassengerRepository _repository;
        private readonly IMapper _mapper;

        public RegisterPassengerService(IRegisterPassengerRepository repo, IMapper mapper)
        {
            _repository = repo;
            _mapper = mapper;
        }

        public RegisterPassengerResponseDTO RegisterPassengers(RegisterPassengerRequestDTO dto)
        {
            if (_repository.UsernameExists(dto.Username))
            {
                throw new BusinessValidationException("Username already exists.");
            }

            if (_repository.NfcCardExists(dto.CardUID))
            {
                throw new BusinessValidationException("NFC card already exists.");
            }

            var user = _mapper.Map<UserEntity>(dto);

            // Hash password
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var passenger = _repository.RegisterPassenger(
                user,
                dto.NIC,
                dto.CardUID);

            return new RegisterPassengerResponseDTO
            {
                Name = dto.Name,
                NIC = passenger.NIC,
                CardUID = dto.CardUID,
                WalletBalance = passenger.WalletBalance
            };
        }
    }
}
