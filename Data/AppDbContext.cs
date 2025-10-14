
using IncluVisionAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace IncluVisionAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<IndicadorDiversidade> Indicadores { get; set; }
        public DbSet<Candidato> Candidatos { get; set; }
        public DbSet<Treinamento> Treinamentos { get; set; }
        public DbSet<Denuncia> Denuncias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
