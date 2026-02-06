using AutoMapper;
using NFCPaymentAPI.Models.Auth;
using NFCPaymentAPI.Models.Entities;

namespace NFCPaymentAPI.Mappers
{
    public class AuthMapper : Profile
    {
        public AuthMapper()
        {
            // Passenger
            CreateMap<PassengerEntity, PassengerLoginResponseDTO>();

            // Conductor
            CreateMap<ConductorEntity, ConductorLoginResponseDTO>()
                .ForMember(dest => dest.BusNumberPlate,
                           opt => opt.MapFrom(src => src.NumberPlate));

            // Owner
            CreateMap<OwnerEntity, OwnerLoginResponseDTO>();
        }
    }
}
