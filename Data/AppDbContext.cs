
using Microsoft.EntityFrameworkCore;
using SecurityDashboard.Api.Models;

namespace SecurityDashboard.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Vulnerability> Vulnerabilities { get; set; }
    }
}

