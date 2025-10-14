
using System.ComponentModel.DataAnnotations;

namespace IncluVisionAPI.DTOs
{
    public class CandidatoDTO
    {
        [Required]
        public string Nome { get; set; }

        public string Genero { get; set; }

        public string Etnia { get; set; }

        public string Deficiencia { get; set; }

        [Required]
        public string Vaga { get; set; }
    }
}
