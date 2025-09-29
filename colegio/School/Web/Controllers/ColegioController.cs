using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Data;
using Entity.Entities;
using Entity.Dtos;
using AutoMapper;

namespace Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ColegioController : ControllerBase
    {
        private readonly SchoolDbContext _context;
        private readonly IMapper _mapper;

        public ColegioController(SchoolDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ColegioResponseDto>>> GetColegios()
        {
            var colegios = await _context.Colegios
                .Include(c => c.Estudiantes)
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<ColegioResponseDto>>(colegios));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ColegioResponseDto>> GetColegio(int id)
        {
            var colegio = await _context.Colegios
                .Include(c => c.Estudiantes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (colegio == null) return NotFound();

            return Ok(_mapper.Map<ColegioResponseDto>(colegio));
        }

        [HttpPost]
        public async Task<ActionResult<ColegioResponseDto>> CrearColegio([FromBody] ColegioCreateDto dto)
        {
            var colegio = _mapper.Map<Colegio>(dto);
            _context.Colegios.Add(colegio);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetColegio),
                new { id = colegio.Id },
                _mapper.Map<ColegioResponseDto>(colegio));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditarColegio(int id, [FromBody] ColegioCreateDto dto)
        {
            var colegio = await _context.Colegios.FindAsync(id);
            if (colegio == null) return NotFound();

            _mapper.Map(dto, colegio);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarColegio(int id)
        {
            var colegio = await _context.Colegios.FindAsync(id);
            if (colegio == null) return NotFound();

            _context.Colegios.Remove(colegio);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
