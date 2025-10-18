using Microsoft.EntityFrameworkCore;
using TaskService0031.Models;

namespace TaskService0031.Data
{
    public class TaskDbContext0031 : DbContext
    {
        public TaskDbContext0031(DbContextOptions<TaskDbContext0031> options) : base(options) { }
        public DbSet<Task0031> Tasks0031 { get; set; }
    }
}
