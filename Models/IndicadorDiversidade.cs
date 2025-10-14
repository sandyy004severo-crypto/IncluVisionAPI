
namespace IncluVisionAPI.Models
{
    public class IndicadorDiversidade
    {
        public int Id { get; set; }
        public string Departamento { get; set; }
        public int ColaboradoresTotal { get; set; }
        public int ColaboradoresDiversos { get; set; }
        public DateTime DataReferencia { get; set; }
    }
}
