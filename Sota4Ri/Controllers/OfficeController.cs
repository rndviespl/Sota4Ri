using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sota4Ri.Data;
using Sota4Ri.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sota4Ri.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficeController : ControllerBase
    {
        private readonly ApplicationContext _dbContext;

        public OfficeController(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/Office
        [HttpGet]
        public async Task<IActionResult> GetAllOffices()
        {
            var offices = await _dbContext.Offices
                                          .ToListAsync();
            return Ok(offices);
        }

        // GET: api/Office/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOfficeById(int id)
        {
            var office = await _dbContext.Offices
                                         .FirstOrDefaultAsync(o => o.OfficeId == id);
            if (office == null)
            {
                return NotFound($"Офис с ID {id} не найден");
            }
            return Ok(office);
        }

        // GET: api/Office/{id}/Workers
        [HttpGet("{id}/Workers")]
        public async Task<IActionResult> GetWorkersByOfficeId(int id)
        {
            var workers = await _dbContext.Workers
                                          .Where(w => w.OfficeId == id)
                                          .ToListAsync();
            if (workers == null || workers.Count == 0)
            {
                return NotFound($"Работники в офисе с ID {id} не найдены");
            }
            return Ok(workers);
        }

        // POST: api/Office
        [HttpPost]
        public async Task<IActionResult> CreateOffice([FromBody] Office newOffice)
        {
            if (newOffice == null)
            {
                return BadRequest("Данные офиса не могут быть пустыми");
            }

            _dbContext.Offices.Add(newOffice);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOfficeById), new { id = newOffice.OfficeId }, newOffice);
        }

        // PUT: api/Office/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOffice(int id, [FromBody] Office updatedOffice)
        {
            if (updatedOffice == null || updatedOffice.OfficeId != id)
            {
                return BadRequest("Данные офиса некорректны");
            }

            var existingOffice = await _dbContext.Offices
                                                .FirstOrDefaultAsync(o => o.OfficeId == id);

            if (existingOffice == null)
            {
                return NotFound($"Офис с ID {id} не найден");
            }

            // Update the properties of the existing office
            existingOffice.Town = updatedOffice.Town;
            existingOffice.Address = updatedOffice.Address;
            existingOffice.OfficeNum = updatedOffice.OfficeNum;
            existingOffice.WorkersCount = updatedOffice.WorkersCount;

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Office/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOffice(int id)
        {
            var office = await _dbContext.Offices.FindAsync(id);
            if (office == null)
            {
                return NotFound($"Офис с ID {id} не найден");
            }

            _dbContext.Offices.Remove(office);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
