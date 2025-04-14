using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sota4Ri.Data;
using Sota4Ri.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sota4Ri.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkShiftController : ControllerBase
    {
        private readonly ApplicationContext _dbContext;

        public WorkShiftController(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/WorkShift
        [HttpGet]
        public async Task<IActionResult> GetAllWorkShifts()
        {
            var workShifts = await _dbContext.WorkShifts.ToListAsync();
            return Ok(workShifts);
        }

        // GET: api/WorkShift/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkShiftById(int id)
        {
            var workShift = await _dbContext.WorkShifts.FindAsync(id);
            if (workShift == null)
            {
                return NotFound($"Смена с ID {id} не найдена");
            }
            return Ok(workShift);
        }
     
        [HttpGet("worker/{workerId}")]
        public async Task<IActionResult> GetWorkShiftsByWorkerId(int workerId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
            {
                return BadRequest("Номер страницы и размер страницы должны быть больше 0");
            }

            var workShiftsQuery = _dbContext.WorkShifts
                                            .Where(ws => ws.WorkerId == workerId);

            var totalWorkShifts = await workShiftsQuery.CountAsync();
            var workShifts = await workShiftsQuery
                                            .Skip((pageNumber - 1) * pageSize)
                                            .Take(pageSize)
                                            .ToListAsync();

            if (workShifts == null || workShifts.Count == 0)
            {
                return NotFound($"Смены для работника с ID {workerId} не найдены");
            }

            var result = new
            {
                TotalWorkShifts = totalWorkShifts,
                PageNumber = pageNumber,
                PageSize = pageSize,
                WorkShifts = workShifts
            };

            return Ok(result);
        }

        // GET: api/WorkShift/date
        [HttpGet("date")]
        public async Task<IActionResult> GetWorkShiftsByDate([FromQuery] DateTime date)
        {
            var workShifts = await _dbContext.WorkShifts
                                             .Where(ws => ws.ScheduledStartShift.Date == date.Date)
                                             .ToListAsync();
            if (workShifts == null || workShifts.Count == 0)
            {
                return NotFound($"Смены на дату {date.ToShortDateString()} не найдены");
            }
            return Ok(workShifts);
        }

        // POST: api/WorkShift
        [HttpPost]
        public async Task<IActionResult> CreateWorkShift([FromBody] WorkShift newWorkShift)
        {
            if (newWorkShift == null)
            {
                return BadRequest("Данные смены не могут быть пустыми");
            }

            if (!await WorkerExistsAsync(newWorkShift.WorkerId))
            {
                return NotFound($"Работник с ID {newWorkShift.WorkerId} не найден");
            }

            newWorkShift.IsCompleted = false; // Установите значение по умолчанию
            newWorkShift.IsStarted = false; // Установите значение по умолчанию
            _dbContext.WorkShifts.Add(newWorkShift);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWorkShiftById), new { id = newWorkShift.WorkShiftId }, newWorkShift);
        }

        // PUT: api/WorkShift/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorkShift(int id, [FromBody] WorkShift updatedWorkShift)
        {
            if (updatedWorkShift == null || updatedWorkShift.WorkShiftId != id)
            {
                return BadRequest("Данные смены некорректны");
            }

            var existingWorkShift = await _dbContext.WorkShifts.FindAsync(id);
            if (existingWorkShift == null)
            {
                return NotFound($"Смена с ID {id} не найдена");
            }

            existingWorkShift.WorkerId = updatedWorkShift.WorkerId;
            existingWorkShift.ScheduledStartShift = updatedWorkShift.ScheduledStartShift;
            existingWorkShift.ScheduledEndShift = updatedWorkShift.ScheduledEndShift;
            existingWorkShift.StartShift = updatedWorkShift.StartShift;
            existingWorkShift.EndShift = updatedWorkShift.EndShift;
            existingWorkShift.DescriptionManualEntry = updatedWorkShift.DescriptionManualEntry;
            existingWorkShift.IsCompleted = updatedWorkShift.IsCompleted;
            existingWorkShift.IsStarted = updatedWorkShift.IsStarted;

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        // PUT: api/WorkShift/{id}/start
        [HttpPut("{id}/start")]
        public async Task<IActionResult> StartWorkShift(int id)
        {
            var workShift = await _dbContext.WorkShifts.FindAsync(id);
            if (workShift == null)
            {
                return NotFound($"Смена с ID {id} не найдена");
            }

            workShift.StartShift = DateTime.Now;
            workShift.IsStarted = true;
            workShift.IsCompleted = false;

            await _dbContext.SaveChangesAsync();
            return Ok($"Смена с ID {id} началась");
        }

        // PUT: api/WorkShift/{id}/end
        [HttpPut("{id}/end")]
        public async Task<IActionResult> EndWorkShift(int id)
        {
            var workShift = await _dbContext.WorkShifts.FindAsync(id);
            if (workShift == null)
            {
                return NotFound($"Смена с ID {id} не найдена");
            }

            workShift.EndShift = DateTime.Now;
            workShift.IsCompleted = true;

            await _dbContext.SaveChangesAsync();
            return Ok($"Смена с ID {id} завершена");
        }

        // PUT: api/WorkShift/{id}/mark-started
        [HttpPut("{id}/mark-started")]
        public async Task<IActionResult> MarkWorkShiftAsStarted(int id)
        {
            var workShift = await _dbContext.WorkShifts.FindAsync(id);
            if (workShift == null)
            {
                return NotFound($"Смена с ID {id} не найдена");
            }

            workShift.IsStarted = true;
            await _dbContext.SaveChangesAsync();
            return Ok($"Смена с ID {id} отмечена как начатая");
        }

        // PUT: api/WorkShift/{id}/mark-not-started
        [HttpPut("{id}/mark-not-started")]
        public async Task<IActionResult> MarkWorkShiftAsNotStarted(int id)
        {
            var workShift = await _dbContext.WorkShifts.FindAsync(id);
            if (workShift == null)
            {
                return NotFound($"Смена с ID {id} не найдена");
            }

            workShift.IsStarted = false;
            await _dbContext.SaveChangesAsync();
            return Ok($"Смена с ID {id} отмечена как не начатая");
        }

        // DELETE: api/WorkShift/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkShift(int id)
        {
            var workShift = await _dbContext.WorkShifts.FindAsync(id);
            if (workShift == null)
            {
                return NotFound($"Смена с ID {id} не найдена");
            }

            _dbContext.WorkShifts.Remove(workShift);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        private async Task<bool> WorkerExistsAsync(int workerId)
        {
            return await _dbContext.Workers.AnyAsync(w => w.WorkerId == workerId);
        }
    }
}
