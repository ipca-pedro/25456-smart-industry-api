using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartIndustry.API.Models;

namespace SmartIndustry.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MachineController : ControllerBase
    {
        private readonly SmartIndustryContext _context;

        // Injeção de Dependência (Recebe a BD pronta a usar)
        public MachineController(SmartIndustryContext context)
        {
            _context = context;
        }

        // GET: api/machines
        // Requisito: Listar todas as máquinas (Read)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Machine>>> GetMachines()
        {
            // Vai à tabela 'Machines' e traz tudo
            return await _context.Machines.ToListAsync();
        }

        // GET: api/machines/5
        // Requisito: Detalhes de uma máquina
        [HttpGet("{id}")]
        public async Task<ActionResult<Machine>> GetMachine(int id)
        {
            var machine = await _context.Machines.FindAsync(id);

            if (machine == null)
            {
                return NotFound();
            }

            return machine;
        }

        // POST: api/machines
        // Requisito: Criar nova máquina
        [HttpPost]
        public async Task<ActionResult<Machine>> PostMachine(Machine machine)
        {
            _context.Machines.Add(machine);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMachine", new { id = machine.Id }, machine);
        }
    }
}