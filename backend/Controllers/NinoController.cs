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
    public class NinoController : ControllerBase
    {
        private readonly ServerDbContext _context;

        public NinoController(ServerDbContext context)
        {
            _context = context;
        }

        // GET: api/Nino
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Nino>>> GetNino()
        {
            return await _context.Nino.ToListAsync();
        }

        // GET: api/Nino/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Nino>> GetNino(int id)
        {
            var nino = await _context.Nino.FindAsync(id);

            if (nino == null)
            {
                return NotFound();
            }

            return nino;
        }

        // PUT: api/Nino/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutNino(int id, Nino nino)
        {
            if (id != nino.NinoId)
            {
                return BadRequest();
            }

            _context.Entry(nino).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NinoExists(id))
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

        // POST: api/Nino
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Nino>> PostNino(Nino nino)
        {
            _context.Nino.Add(nino);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetNino", new { id = nino.NinoId }, nino);
        }

        // DELETE: api/Nino/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNino(int id)
        {
            var nino = await _context.Nino.FindAsync(id);
            if (nino == null)
            {
                return NotFound();
            }

            _context.Nino.Remove(nino);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool NinoExists(int id)
        {
            return _context.Nino.Any(e => e.NinoId == id);
        }
    }
}
