using LoggingDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace LoggingDemo.Data
{
    public class LoggingDbContext:DbContext
    {
        public LoggingDbContext(DbContextOptions<LoggingDbContext> options) : base(options)
        {
        }
        public DbSet<LogEntry> LogEntries { get; set; }
    }
}
