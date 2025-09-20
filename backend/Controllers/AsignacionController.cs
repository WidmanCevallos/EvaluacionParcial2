using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsignacionController : ControllerBase
    {
        private readonly ServerDbContext _context;

        public AsignacionController(ServerDbContext context)
        {
            _context = context;
        }

        // GET: api/Asignacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAsignaciones()
        {
            var asignaciones = await _context.Asignacion
                                             .Include(a => a.Nino)
                                             .Include(a => a.Cuidador)
                                             .ToListAsync();

            var result = asignaciones.Select(a => new
            {
                a.AsignacionId,
                FechaAsignacion = a.FechaAsignacion.ToString("yyyy-MM-dd"),
                NinoId = a.NinoId,
                CuidadorId = a.CuidadorId,
                Nino = $"{a.Nino.Nombre} {a.Nino.Apellido}",
                Cuidador = a.Cuidador.Nombre
            });

            return Ok(result);
        }

        // GET: api/Asignacion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetAsignacion(int id)
        {
            var asignacion = await _context.Asignacion
                                           .Include(a => a.Nino)
                                           .Include(a => a.Cuidador)
                                           .FirstOrDefaultAsync(a => a.AsignacionId == id);

            if (asignacion == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                asignacion.AsignacionId,
                FechaAsignacion = asignacion.FechaAsignacion.ToString("yyyy-MM-dd"),
                NinoId = asignacion.NinoId,
                CuidadorId = asignacion.CuidadorId,
                Nino = $"{asignacion.Nino.Nombre} {asignacion.Nino.Apellido}",
                Cuidador = asignacion.Cuidador.Nombre
            });
        }

        // POST: api/Asignacion
        [HttpPost]
        public async Task<ActionResult<object>> PostAsignacion(Asignacion asignacion)
        {
            _context.Asignacion.Add(asignacion);
            await _context.SaveChangesAsync();

            var asignacionCreada = await _context.Asignacion
                                                 .Include(a => a.Nino)
                                                 .Include(a => a.Cuidador)
                                                 .FirstOrDefaultAsync(a => a.AsignacionId == asignacion.AsignacionId);

            return Ok(new
            {
                asignacionCreada.AsignacionId,
                FechaAsignacion = asignacionCreada.FechaAsignacion.ToString("yyyy-MM-dd"),
                NinoId = asignacionCreada.NinoId,
                CuidadorId = asignacionCreada.CuidadorId,
                Nino = $"{asignacionCreada.Nino.Nombre} {asignacionCreada.Nino.Apellido}",
                Cuidador = asignacionCreada.Cuidador.Nombre
            });
        }

        // PUT: api/Asignacion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsignacion(int id, Asignacion asignacion)
        {
            if (id != asignacion.AsignacionId)
            {
                return BadRequest();
            }

            _context.Entry(asignacion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AsignacionExists(id))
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

        // DELETE: api/Asignacion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsignacion(int id)
        {
            var asignacion = await _context.Asignacion.FindAsync(id);
            if (asignacion == null)
            {
                return NotFound();
            }

            _context.Asignacion.Remove(asignacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AsignacionExists(int id)
        {
            return _context.Asignacion.Any(e => e.AsignacionId == id);
        }
    }
}


