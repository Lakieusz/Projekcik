using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorMonitoring.Data;
using BlazorMonitoring.Models;
using System.Linq;

namespace BlazorMonitoring.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaszynyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MaszynyController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetMaszyny()
        {
            var maszyny = await _context.Maszyny.ToListAsync();
            return Ok(maszyny);
        }

        [HttpGet("{id}/pomiary")]
        public async Task<IActionResult> GetPomiary(Guid id)
        {
            var pomiary = await _context.Pomiary
                .Where(p => p.IdMaszyny == id)
                .OrderBy(p => p.CzasPomiaru)
                .ToListAsync();
            return Ok(pomiary);
        }

        [HttpPost("{id}/pomiary")]
        public async Task<IActionResult> DodajPomiar(Guid id, [FromBody] Pomiary pomiar)
        {
            var maszyna = await _context.Maszyny.FindAsync(id);
            if (maszyna == null)
                return NotFound("Maszyna nie istnieje.");

            pomiar.Id = Guid.NewGuid();
            pomiar.IdMaszyny = id;
            pomiar.CzasPomiaru = DateTime.UtcNow;

            _context.Pomiary.Add(pomiar);
            await _context.SaveChangesAsync();

            return Ok(pomiar);
        }
    }
}