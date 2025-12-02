using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Torneos.Modelos;

namespace TorneoDeportivo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TorneoEquiposController : ControllerBase
    {
        private readonly TorneoDeportivoAPIContext _context;

        public TorneoEquiposController(TorneoDeportivoAPIContext context)
        {
            _context = context;
        }

        // GET: api/TorneoEquipos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TorneoEquipo>>> GetTorneoEquipo()
        {
            return await _context.TorneoEquipo.ToListAsync();
        }

        // GET: api/TorneoEquipos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TorneoEquipo>> GetTorneoEquipo(int id)
        {
            var torneoEquipo = await _context.TorneoEquipo.FindAsync(id);

            if (torneoEquipo == null)
            {
                return NotFound();
            }

            return torneoEquipo;
        }

        // PUT: api/TorneoEquipos/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTorneoEquipo(int id, TorneoEquipo torneoEquipo)
        {
            if (id != torneoEquipo.Id)
            {
                return BadRequest();
            }

            _context.Entry(torneoEquipo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TorneoEquipoExists(id))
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

        // POST: api/TorneoEquipos
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TorneoEquipo>> PostTorneoEquipo(TorneoEquipo torneoEquipo)
        {
            _context.TorneoEquipo.Add(torneoEquipo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTorneoEquipo", new { id = torneoEquipo.Id }, torneoEquipo);
        }

        // DELETE: api/TorneoEquipos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTorneoEquipo(int id)
        {
            var torneoEquipo = await _context.TorneoEquipo.FindAsync(id);
            if (torneoEquipo == null)
            {
                return NotFound();
            }

            _context.TorneoEquipo.Remove(torneoEquipo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TorneoEquipoExists(int id)
        {
            return _context.TorneoEquipo.Any(e => e.Id == id);
        }
    }
}
