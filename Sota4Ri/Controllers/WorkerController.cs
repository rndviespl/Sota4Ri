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
    public class WorkerController : ControllerBase
    {
        private readonly ApplicationContext _dbContext;

        public WorkerController(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/Worker
        [HttpGet]
        public async Task<IActionResult> GetAllWorkers()
        {
            var workers = await _dbContext.Workers
                                         .ToListAsync();
            return Ok(workers);
        }

        // GET: api/Worker/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkerById(int id)
        {
            var worker = await _dbContext.Workers
                                         .FirstOrDefaultAsync(w => w.WorkerId == id);
            if (worker == null)
            {
                return NotFound($"Работник с ID {id} не найден");
            }
            return Ok(worker);
        }

        [HttpGet("{id}/workshifts")]
        public async Task<IActionResult> GetWorkShiftsByWorkerId(int id)
        {
            var workShifts = await _dbContext.WorkShifts
                                             .Where(ws => ws.WorkerId == id)
                                             .ToListAsync();
            if (workShifts == null || workShifts.Count == 0)
            {
                return NotFound($"Смены для работника с ID {id} не найдены");
            }
            return Ok(workShifts);
        }


        // POST: api/Worker
        [HttpPost]
        public async Task<IActionResult> CreateWorker([FromBody] Worker newWorker)
        {
            if (newWorker == null)
            {
                return BadRequest("Данные работника не могут быть пустыми");
            }

            // Ensure the Office exists
            var office = await _dbContext.Offices.FindAsync(newWorker.OfficeId);
            if (office == null)
            {
                return NotFound($"Офис с ID {newWorker.OfficeId} не найден");
            }

            _dbContext.Workers.Add(newWorker);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWorkerById), new { id = newWorker.WorkerId }, newWorker);
        }

        // PUT: api/Worker/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorker(int id, [FromBody] Worker updatedWorker)
        {
            if (updatedWorker == null || updatedWorker.WorkerId != id)
            {
                return BadRequest("Данные работника некорректны");
            }

            var existingWorker = await _dbContext.Workers
                                                .FirstOrDefaultAsync(w => w.WorkerId == id);

            if (existingWorker == null)
            {
                return NotFound($"Работник с ID {id} не найден");
            }

            // Update the properties of the existing worker
            existingWorker.PositionId = updatedWorker.PositionId;
            existingWorker.Surname = updatedWorker.Surname;
            existingWorker.Name = updatedWorker.Name;
            existingWorker.Patronymic = updatedWorker.Patronymic;
            existingWorker.StartDate = updatedWorker.StartDate;
            existingWorker.EndDate = updatedWorker.EndDate;

            // If the OfficeId is being updated, ensure the new Office exists
            if (existingWorker.OfficeId != updatedWorker.OfficeId)
            {
                var newOffice = await _dbContext.Offices.FindAsync(updatedWorker.OfficeId);
                if (newOffice == null)
                {
                    return NotFound($"Офис с ID {updatedWorker.OfficeId} не найден");
                }
                existingWorker.OfficeId = updatedWorker.OfficeId;
            }

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Worker/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorker(int id)
        {
            var worker = await _dbContext.Workers.FindAsync(id);
            if (worker == null)
            {
                return NotFound($"Работник с ID {id} не найден");
            }

            _dbContext.Workers.Remove(worker);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
