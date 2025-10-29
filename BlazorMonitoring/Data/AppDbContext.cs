
using Microsoft.EntityFrameworkCore;
using BlazorMonitoring.Models;

namespace BlazorMonitoring.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Maszyna> Maszyny { get; set; }
        public DbSet<Pomiary> Pomiary { get; set; }
    }
}
