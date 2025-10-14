
using System.ComponentModel.DataAnnotations;

namespace IncluVisionAPI.DTOs
{
    public class IndicadorDiversidadeDTO
    {
        [Required]
        public string Departamento { get; set; }

        [Range(0, int.MaxValue)]
        public int ColaboradoresTotal { get; set; }

        [Range(0, int.MaxValue)]
        public int ColaboradoresDiversos { get; set; }

        [Required]
        public DateTime DataReferencia { get; set; }
    }
}
