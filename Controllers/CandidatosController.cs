
using IncluVisionAPI.Data;
using IncluVisionAPI.DTOs;
using IncluVisionAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IncluVisionAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CandidatosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CandidatosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
        {
            var candidatos = await _context.Candidatos
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(candidatos);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CandidatoDTO dto)
        {
            var candidato = new Candidato
            {
                Nome = dto.Nome,
                Genero = dto.Genero,
                Etnia = dto.Etnia,
                Deficiencia = dto.Deficiencia,
                Vaga = dto.Vaga
            };

            _context.Candidatos.Add(candidato);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = candidato.Id }, candidato);
        }
    }
}
