using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskService0031.Data;
using TaskService0031.Models;
using System.Net.Http.Json;

namespace TaskService0031.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController0031 : ControllerBase
    {
        private readonly TaskDbContext0031 _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public TasksController0031(TaskDbContext0031 context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Task0031>>> GetTasks0031()
        {
            var tasks = await _context.Tasks0031.AsNoTracking().ToListAsync();
            return Ok(tasks);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Task0031>> GetTask0031(int id)
        {
            var task = await _context.Tasks0031.FindAsync(id);
            if (task == null)
                return NotFound(new { Message = $"Task with ID {id} not found." });

            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<Task0031>> PostTask0031(Task0031 task)
        {
            if (task == null)
                return BadRequest(new { Message = "Invalid task data." });

            // ✅ Verify Event via API Gateway
            var client = _httpClientFactory.CreateClient("ApiGateway");
            var eventResponse = await client.GetAsync($"/events/{task.EventId}");
            if (!eventResponse.IsSuccessStatusCode)
                return BadRequest(new { Message = $"Event with ID {task.EventId} does not exist." });

            _context.Tasks0031.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTask0031), new { id = task.TaskId }, task);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutTask0031(int id, Task0031 task)
        {
            if (id != task.TaskId)
                return BadRequest(new { Message = "Task ID mismatch." });

            var existingTask = await _context.Tasks0031.FindAsync(id);
            if (existingTask == null)
                return NotFound(new { Message = $"Task with ID {id} not found." });

            existingTask.Description = task.Description;
            existingTask.Status = task.Status;
            existingTask.EventId = task.EventId;

            _context.Entry(existingTask).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTask0031(int id)
        {
            var task = await _context.Tasks0031.FindAsync(id);
            if (task == null)
                return NotFound(new { Message = $"Task with ID {id} not found." });

            _context.Tasks0031.Remove(task);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Task with ID {id} deleted successfully." });
        }

        private bool Task0031Exists(int id) =>
            _context.Tasks0031.Any(e => e.TaskId == id);
    }
}
