using AutoMapper;
using NFCPaymentAPI.DataAccess.Interfaces;
using NFCPaymentAPI.Models.Auth;
using NFCPaymentAPI.Models.Entities;

namespace NFCPaymentAPI.Services
{
    public class AuthService
    {
        private readonly ILoginRepository _repo;
        private readonly IMapper _mapper;

        public AuthService(ILoginRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public UserEntity? ValidateUser(string username, string password)
        {
            return _repo.ValidateUser(username, password);
        }
        public object? Login(string username, string password)
        {
            var user = _repo.ValidateUser(username, password);
            if (user == null) return null;

            // Depending on the user's role, build the appropriate response DTO
            return user.Role switch
            {
                "Passenger" => BuildPassenger(user), 
                "Conductor" => BuildConductor(user),
                "Owner" => BuildOwner(user),
                _ => null
            };
        }

        private PassengerLoginResponseDTO BuildPassenger(UserEntity user)
        {
            var entity = _repo.GetPassengerData(user.UserID);

            if (entity == null) return null;

            var dto = _mapper.Map<PassengerLoginResponseDTO>(entity);

            dto.UserID = user.UserID;
            dto.Name = user.Name;

            return dto;
        }

        private ConductorLoginResponseDTO BuildConductor(UserEntity user)
        {
            var entity = _repo.GetConductorData(user.UserID);

            if(entity == null) return null;


            var dto = _mapper.Map<ConductorLoginResponseDTO>(entity);

            dto.UserID = user.UserID;
            dto.Name = user.Name;

            return dto;
        }

        private OwnerLoginResponseDTO BuildOwner(UserEntity user)
        {
            var entity = _repo.GetOwnerData(user.UserID);

                if(entity == null) return null;

            var dto = _mapper.Map<OwnerLoginResponseDTO>(entity);

            dto.UserID = user.UserID;
            dto.Name = user.Name;

            return dto;
        }
    }
}
