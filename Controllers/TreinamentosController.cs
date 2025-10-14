
using IncluVisionAPI.Data;
using IncluVisionAPI.DTOs;
using IncluVisionAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IncluVisionAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TreinamentosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TreinamentosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
        {
            var treinamentos = await _context.Treinamentos
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(treinamentos);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TreinamentoDTO dto)
        {
            var treinamento = new Treinamento
            {
                Titulo = dto.Titulo,
                PublicoAlvo = dto.PublicoAlvo,
                DataRealizacao = dto.DataRealizacao,
                Participantes = dto.Participantes
            };

            _context.Treinamentos.Add(treinamento);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = treinamento.Id }, treinamento);
        }
    }
}
