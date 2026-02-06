using NFCPaymentAPI.Models.Auth;
using NFCPaymentAPI.Models.Entities;

namespace NFCPaymentAPI.DataAccess.Interfaces
{
    public interface ILoginRepository
    {
        UserEntity? ValidateUser(string username, string password);

        PassengerEntity GetPassengerData(int userId);
        ConductorEntity GetConductorData(int userId);
        OwnerEntity GetOwnerData(int userId);
    }
}
