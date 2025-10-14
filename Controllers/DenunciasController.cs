
using IncluVisionAPI.Data;
using IncluVisionAPI.DTOs;
using IncluVisionAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IncluVisionAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class DenunciasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DenunciasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
        {
            var denuncias = await _context.Denuncias
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(denuncias);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DenunciaDTO dto)
        {
            var denuncia = new Denuncia
            {
                Relato = dto.Relato,
                DataOcorrencia = dto.DataOcorrencia,
                Departamento = dto.Departamento
            };

            _context.Denuncias.Add(denuncia);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = denuncia.Id }, denuncia);
        }
    }
}
