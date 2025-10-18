using Microsoft.EntityFrameworkCore;
using EventService0031.Models;

namespace EventService0031.Data
{
    public class EventDbContext0031 : DbContext
    {
        public EventDbContext0031(DbContextOptions<EventDbContext0031> options)
            : base(options)
        {
        }

        public DbSet<Event0031> Events { get; set; } = default!;
    }
}
