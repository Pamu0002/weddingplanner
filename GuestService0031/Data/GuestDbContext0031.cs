using Microsoft.EntityFrameworkCore;
using GuestService0031.Models;

namespace GuestService0031.Data
{
    public class GuestDbContext0031 : DbContext
    {
        public GuestDbContext0031(DbContextOptions<GuestDbContext0031> options) : base(options) { }
        public DbSet<Guest0031> Guests0031 { get; set; }
    }
}
