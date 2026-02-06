using NFCPaymentAPI.DataAccess;
using NFCPaymentAPI.Models;

namespace NFCPaymentAPI.Services
{
    public class ConductorService
    {
        private readonly ConductorRepository _repository;

        public ConductorService(ConductorRepository repository)
        {
            _repository = repository;
        }

        public List<ConductorDTO> GetAllConductors()
        {
            return _repository.GetAllConductors();
        }
    }
}
