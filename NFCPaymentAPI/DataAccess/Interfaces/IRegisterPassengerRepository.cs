using NFCPaymentAPI.Models.Entities;

namespace NFCPaymentAPI.DataAccess.Interfaces
{
    public interface IRegisterPassengerRepository
    {
        public PassengerEntity RegisterPassenger(UserEntity user,string nic,string cardUid);
        bool UsernameExists(string username);
        bool NfcCardExists(string uid);
    }
}
