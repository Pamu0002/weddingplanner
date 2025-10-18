using GuestService0031.Data;
using GuestService0031.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;

namespace GuestService0031.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController0031 : ControllerBase
    {
        private readonly GuestDbContext0031 _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public GuestsController0031(GuestDbContext0031 context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Guest0031>>> GetGuests0031()
        {
            var guests = await _context.Guests0031.AsNoTracking().ToListAsync();
            return Ok(guests);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Guest0031>> GetGuest0031(int id)
        {
            var guest = await _context.Guests0031.FindAsync(id);
            if (guest == null)
                return NotFound(new { Message = $"Guest with ID {id} not found." });

            return Ok(guest);
        }

        [HttpPost]
        public async Task<ActionResult<Guest0031>> PostGuest0031(Guest0031 guest)
        {
            if (guest == null)
                return BadRequest(new { Message = "Invalid guest data." });

            // ✅ Check event through API Gateway
            var client = _httpClientFactory.CreateClient("ApiGateway");
            var eventResponse = await client.GetAsync($"/events/{guest.EventId}");
            if (!eventResponse.IsSuccessStatusCode)
                return BadRequest(new { Message = $"Event with ID {guest.EventId} does not exist." });

            _context.Guests0031.Add(guest);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGuest0031), new { id = guest.GuestId }, guest);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutGuest0031(int id, Guest0031 guest)
        {
            if (id != guest.GuestId)
                return BadRequest(new { Message = "Guest ID mismatch." });

            var existingGuest = await _context.Guests0031.FindAsync(id);
            if (existingGuest == null)
                return NotFound(new { Message = $"Guest with ID {id} not found." });

            existingGuest.Name = guest.Name;
            existingGuest.Email = guest.Email;
            existingGuest.RSVP = guest.RSVP;
            existingGuest.EventId = guest.EventId;

            _context.Entry(existingGuest).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGuest0031(int id)
        {
            var guest = await _context.Guests0031.FindAsync(id);
            if (guest == null)
                return NotFound(new { Message = $"Guest with ID {id} not found." });

            _context.Guests0031.Remove(guest);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Guest with ID {id} deleted successfully." });
        }
    }
}
