
using System.ComponentModel.DataAnnotations;

namespace IncluVisionAPI.DTOs
{
    public class DenunciaDTO
    {
        [Required]
        public string Relato { get; set; }

        [Required]
        public DateTime DataOcorrencia { get; set; }

        [Required]
        public string Departamento { get; set; }
    }
}
