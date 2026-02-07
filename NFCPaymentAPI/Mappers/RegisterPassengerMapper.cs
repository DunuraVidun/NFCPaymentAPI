using AutoMapper;
using NFCPaymentAPI.Models.PassengerRegistration;
using NFCPaymentAPI.Models.Entities;

namespace NFCPaymentAPI.Mappers
{
    public class RegisterPassengerMapper : Profile
    {
        public RegisterPassengerMapper()
        {
            CreateMap<RegisterPassengerRequestDTO, UserEntity>()
                .ForMember(d => d.Role, o => o.MapFrom(_ => "Passenger"));
        }
    }
}
