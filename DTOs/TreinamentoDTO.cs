
using System.ComponentModel.DataAnnotations;

namespace IncluVisionAPI.DTOs
{
    public class TreinamentoDTO
    {
        [Required]
        public string Titulo { get; set; }

        [Required]
        public string PublicoAlvo { get; set; }

        [Required]
        public DateTime DataRealizacao { get; set; }

        [Range(0, int.MaxValue)]
        public int Participantes { get; set; }
    }
}
