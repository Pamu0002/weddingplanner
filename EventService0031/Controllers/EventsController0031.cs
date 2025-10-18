using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventService0031.Data;
using EventService0031.Models;
using System.Net.Http.Json;

namespace EventService0031.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController0031 : ControllerBase
    {
        private readonly EventDbContext0031 _context;
        private readonly HttpClient _httpClient;

        public EventsController0031(EventDbContext0031 context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClient = httpClientFactory.CreateClient("ApiGateway");
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Event0031>>> GetEvents()
        {
            var events = await _context.Events.AsNoTracking().ToListAsync();
            return Ok(events);
        }

        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Event0031>> GetEventById(int id)
        {
            var event0031 = await _context.Events.FindAsync(id);

            if (event0031 == null)
                return NotFound(new { Message = $"Event with ID {id} not found." });

            return Ok(event0031);
        }

       
        [HttpPost]
        public async Task<ActionResult<Event0031>> CreateEvent(Event0031 event0031)
        {
            if (event0031 == null)
                return BadRequest(new { Message = "Invalid event data." });

            _context.Events.Add(event0031);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEventById), new { id = event0031.EventId }, event0031);
        }

      
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEvent(int id, Event0031 event0031)
        {
            if (id != event0031.EventId)
                return BadRequest(new { Message = "Event ID mismatch." });

            var existingEvent = await _context.Events.FindAsync(id);
            if (existingEvent == null)
                return NotFound(new { Message = $"Event with ID {id} not found." });

            existingEvent.Title = event0031.Title;
            existingEvent.Date = event0031.Date;
            existingEvent.Venue = event0031.Venue;

            _context.Entry(existingEvent).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var event0031 = await _context.Events.FindAsync(id);
            if (event0031 == null)
                return NotFound(new { Message = $"Event with ID {id} not found." });

            _context.Events.Remove(event0031);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Event with ID {id} deleted successfully." });
        }

        private bool EventExists(int id) =>
            _context.Events.Any(e => e.EventId == id);
    }
}
