using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuidadorController : ControllerBase
    {
        private readonly ServerDbContext _context;

        public CuidadorController(ServerDbContext context)
        {
            _context = context;
        }

        // GET: api/Cuidador
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cuidador>>> GetCuidador()
        {
            return await _context.Cuidador.ToListAsync();
        }

        // GET: api/Cuidador/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cuidador>> GetCuidador(int id)
        {
            var cuidador = await _context.Cuidador.FindAsync(id);

            if (cuidador == null)
            {
                return NotFound();
            }

            return cuidador;
        }

        // PUT: api/Cuidador/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCuidador(int id, Cuidador cuidador)
        {
            if (id != cuidador.CuidadorId)
            {
                return BadRequest();
            }

            _context.Entry(cuidador).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CuidadorExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Cuidador
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Cuidador>> PostCuidador(Cuidador cuidador)
        {
            _context.Cuidador.Add(cuidador);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCuidador", new { id = cuidador.CuidadorId }, cuidador);
        }

        // DELETE: api/Cuidador/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCuidador(int id)
        {
            var cuidador = await _context.Cuidador.FindAsync(id);
            if (cuidador == null)
            {
                return NotFound();
            }

            _context.Cuidador.Remove(cuidador);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CuidadorExists(int id)
        {
            return _context.Cuidador.Any(e => e.CuidadorId == id);
        }
    }
}
