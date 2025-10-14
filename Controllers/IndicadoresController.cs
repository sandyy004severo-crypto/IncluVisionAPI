
using IncluVisionAPI.Data;
using IncluVisionAPI.DTOs;
using IncluVisionAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IncluVisionAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class IndicadoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public IndicadoresController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
        {
            var indicadores = await _context.Indicadores
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(indicadores);
        }

        [HttpPost]
        public async Task<IActionResult> Create(IndicadorDiversidadeDTO dto)
        {
            var indicador = new IndicadorDiversidade
            {
                Departamento = dto.Departamento,
                ColaboradoresTotal = dto.ColaboradoresTotal,
                ColaboradoresDiversos = dto.ColaboradoresDiversos,
                DataReferencia = dto.DataReferencia
            };

            _context.Indicadores.Add(indicador);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = indicador.Id }, indicador);
        }
    }
}
