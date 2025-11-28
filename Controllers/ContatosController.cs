using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgendaApi.Data;
using AgendaApi.Models;

namespace AgendaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContatosController : ControllerBase
    {
        private readonly AgendaDbContext _context;

        public ContatosController(AgendaDbContext context)
        {
            _context = context;
        }

        // GET: api/contatos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contato>>> GetContatos()
        {
            return await _context.Contatos.ToListAsync();
        }

        // GET: api/contatos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Contato>> GetContato(int id)
        {
            var contato = await _context.Contatos.FindAsync(id);

            if (contato == null)
                return NotFound();

            return contato;
        }

        // POST: api/contatos
        [HttpPost]
        public async Task<ActionResult<Contato>> CreateContato(Contato contato)
        {
            if (string.IsNullOrWhiteSpace(contato.Nome) || string.IsNullOrWhiteSpace(contato.Telefone))
                return BadRequest("Nome e telefone são obrigatórios.");

            bool nomeExiste = await _context.Contatos
                .AnyAsync(c => c.Nome.ToLower() == contato.Nome.ToLower());

            if (nomeExiste)
                return Conflict("Já existe um contato com esse nome.");

            _context.Contatos.Add(contato);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetContato), new { id = contato.Id }, contato);
        }

        // PUT: api/contatos/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContato(int id, Contato contato)
        {
            var existente = await _context.Contatos.FindAsync(id);

            if (existente == null)
                return NotFound();

            bool nomeExiste = await _context.Contatos
                .AnyAsync(c => c.Id != id && c.Nome.ToLower() == contato.Nome.ToLower());

            if (nomeExiste)
                return Conflict("Já existe outro contato com esse nome.");

            existente.Nome = contato.Nome;
            existente.Telefone = contato.Telefone;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/contatos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContato(int id)
        {
            var contato = await _context.Contatos.FindAsync(id);

            if (contato == null)
                return NotFound();

            _context.Contatos.Remove(contato);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
