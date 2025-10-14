
namespace IncluVisionAPI.Models
{
    public class Treinamento
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string PublicoAlvo { get; set; }
        public DateTime DataRealizacao { get; set; }
        public int Participantes { get; set; }
    }
}
