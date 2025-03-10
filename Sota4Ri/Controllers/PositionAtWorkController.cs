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
    public class PositionAtWorkController : ControllerBase
    {
        private readonly ApplicationContext _dbContext;

        public PositionAtWorkController(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/PositionAtWork
        [HttpGet]
        public async Task<IActionResult> GetAllPositions()
        {
            var positions = await _dbContext.PositionAtWorks
                                           .Include(p => p.Type)
                                           .ToListAsync();
            return Ok(positions);
        }

        // GET: api/PositionAtWork/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPositionById(int id)
        {
            var position = await _dbContext.PositionAtWorks
                                         .Include(p => p.Type)
                                         .FirstOrDefaultAsync(p => p.PositionId == id);
            if (position == null)
            {
                return NotFound($"Должность с ID {id} не найдена");
            }
            return Ok(position);
        }

        // POST: api/PositionAtWork
        [HttpPost]
        public async Task<IActionResult> CreatePosition([FromBody] PositionAtWork newPosition)
        {
            if (newPosition == null)
            {
                return BadRequest("Данные должности не могут быть пустыми");
            }

            // Ensure the TypePosition exists
            var typePosition = await _dbContext.TypePositions.FindAsync(newPosition.TypeId);
            if (typePosition == null)
            {
                return NotFound($"Тип должности с ID {newPosition.TypeId} не найден");
            }

            _dbContext.PositionAtWorks.Add(newPosition);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPositionById), new { id = newPosition.PositionId }, newPosition);
        }

        // PUT: api/PositionAtWork/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePosition(int id, [FromBody] PositionAtWork updatedPosition)
        {
            if (updatedPosition == null || updatedPosition.PositionId != id)
            {
                return BadRequest("Данные должности некорректны");
            }

            var existingPosition = await _dbContext.PositionAtWorks
                                                   .Include(p => p.Type)
                                                   .FirstOrDefaultAsync(p => p.PositionId == id);

            if (existingPosition == null)
            {
                return NotFound($"Должность с ID {id} не найдена");
            }

            // Update the properties of the existing position
            existingPosition.Name = updatedPosition.Name;
            existingPosition.SalaryPerMonth = updatedPosition.SalaryPerMonth;

            // If the TypeId is being updated, ensure the new TypePosition exists
            if (existingPosition.TypeId != updatedPosition.TypeId)
            {
                var newType = await _dbContext.TypePositions.FindAsync(updatedPosition.TypeId);
                if (newType == null)
                {
                    return NotFound($"Тип должности с ID {updatedPosition.TypeId} не найден");
                }
                existingPosition.TypeId = updatedPosition.TypeId;
                existingPosition.Type = newType;
            }

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/PositionAtWork/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePosition(int id)
        {
            var position = await _dbContext.PositionAtWorks.FindAsync(id);
            if (position == null)
            {
                return NotFound($"Должность с ID {id} не найдена");
            }

            _dbContext.PositionAtWorks.Remove(position);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
