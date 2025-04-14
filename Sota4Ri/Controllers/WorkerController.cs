using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sota4Ri.Data;
using Sota4Ri.Models;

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


        [HttpPost]
        public async Task<IActionResult> CreateWorker([FromBody] Worker newWorker)
        {
            // Проверка на null
            if (newWorker == null)
            {
                return BadRequest("Данные работника не могут быть пустыми");
            }

            // Проверка на существование офиса
            var office = await _dbContext.Offices.FindAsync(newWorker.OfficeId);
            if (office == null)
            {
                return NotFound($"Офис с ID {newWorker.OfficeId} не найден");
            }

            // Проверка на существование должности
            var position = await _dbContext.PositionAtWorks.FindAsync(newWorker.PositionId);
            if (position == null)
            {
                return NotFound($"Должность с ID {newWorker.PositionId} не найдена");
            }

            // Проверка на корректность даты начала работы
            if (newWorker.StartDate == default)
            {
                return BadRequest("Дата начала работы не может быть пустой");
            }

            // Проверка на пустые строки
            if (string.IsNullOrWhiteSpace(newWorker.Surname) ||
                string.IsNullOrWhiteSpace(newWorker.Name) ||
                string.IsNullOrWhiteSpace(newWorker.Patronymic))
            {
                return BadRequest("Имя, фамилия и отчество не могут быть пустыми");
            }

            // Добавление работника в базу данных
            _dbContext.Workers.Add(newWorker);
            await _dbContext.SaveChangesAsync();

            // Возвращаем созданного работника с указанием его ID
            return CreatedAtAction(nameof(GetWorkerById), new { id = newWorker.WorkerId }, newWorker);
        }


        // Определение метода PUT для обновления данных работника по его ID
        // PUT: api/Worker/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorker(int id, [FromBody] Worker updatedWorker)
        {
            // Проверка на корректность входных данных
            if (updatedWorker == null || updatedWorker.WorkerId != id)
            {
                // Возвращаем ошибку 400 Bad Request, если данные некорректны
                return BadRequest("Данные работника некорректны");
            }

            // Поиск существующего работника в базе данных по ID
            var existingWorker = await _dbContext.Workers
                                                 .FirstOrDefaultAsync(w => w.WorkerId == id);

            // Если работник не найден, возвращаем ошибку 404 Not Found
            if (existingWorker == null)
            {
                return NotFound($"Работник с ID {id} не найден");
            }

            // Обновление свойств существующего работника новыми данными
            existingWorker.PositionId = updatedWorker.PositionId;
            existingWorker.Surname = updatedWorker.Surname;
            existingWorker.Name = updatedWorker.Name;
            existingWorker.Patronymic = updatedWorker.Patronymic;
            existingWorker.StartDate = updatedWorker.StartDate;
            existingWorker.EndDate = updatedWorker.EndDate;

            // Проверка, изменяется ли OfficeId
            if (existingWorker.OfficeId != updatedWorker.OfficeId)
            {
                // Поиск нового офиса в базе данных по ID
                var newOffice = await _dbContext.Offices.FindAsync(updatedWorker.OfficeId);

                // Если новый офис не найден, возвращаем ошибку 404 Not Found
                if (newOffice == null)
                {
                    return NotFound($"Офис с ID {updatedWorker.OfficeId} не найден");
                }

                // Обновление OfficeId существующего работника
                existingWorker.OfficeId = updatedWorker.OfficeId;
            }

            // Сохранение изменений в базе данных
            await _dbContext.SaveChangesAsync();

            // Возвращаем статус 204 No Content, указывая на успешное обновление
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
