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
    public class TypePositionController : ControllerBase
    {
        private readonly ApplicationContext _dbContext;

        public TypePositionController(ApplicationContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/TypePosition
        [HttpGet]
        public async Task<IActionResult> GetAllTypePositions()
        {
            var typePositions = await _dbContext.TypePositions.ToListAsync();
            return Ok(typePositions);
        }

        // GET: api/TypePosition/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTypePositionById(int id)
        {
            var typePosition = await _dbContext.TypePositions.FirstOrDefaultAsync(tp => tp.TypeId == id);
            if (typePosition == null)
            {
                return NotFound($"Тип должности с ID {id} не найден");
            }
            return Ok(typePosition);
        }

        // POST: api/TypePosition
        [HttpPost]
        public async Task<IActionResult> CreateTypePosition([FromBody] TypePosition newTypePosition)
        {
            if (newTypePosition == null)
            {
                return BadRequest("Данные типа должности не могут быть пустыми");
            }

            _dbContext.TypePositions.Add(newTypePosition);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTypePositionById), new { id = newTypePosition.TypeId }, newTypePosition);
        }

        // PUT: api/TypePosition/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTypePosition(int id, [FromBody] TypePosition updatedTypePosition)
        {
            if (updatedTypePosition == null || updatedTypePosition.TypeId != id)
            {
                return BadRequest("Данные типа должности некорректны");
            }

            var existingTypePosition = await _dbContext.TypePositions
                                                       .FirstOrDefaultAsync(tp => tp.TypeId == id);

            if (existingTypePosition == null)
            {
                return NotFound($"Тип должности с ID {id} не найден");
            }

            // Update the properties of the existing type position
            existingTypePosition.Name = updatedTypePosition.Name;

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }


        // DELETE: api/TypePosition/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTypePosition(int id)
        {
            var typePosition = await _dbContext.TypePositions.FindAsync(id);
            if (typePosition == null)
            {
                return NotFound($"Тип должности с ID {id} не найден");
            }

            _dbContext.TypePositions.Remove(typePosition);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
