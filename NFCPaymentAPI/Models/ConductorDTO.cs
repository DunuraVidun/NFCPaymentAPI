using System.ComponentModel.DataAnnotations;

namespace NFCPaymentAPI.Models
{
    public class ConductorDTO
    {
        [Required]
        public int UserID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Role { get; set; }

        [Required]
        public string EmpNo { get; set; }
    }
}
