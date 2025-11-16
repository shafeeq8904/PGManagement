using Microsoft.EntityFrameworkCore;
using PGManagement.API.Entities;

namespace PGManagement.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<TenantPayment> TenantPayments { get; set; }
        public DbSet<Issue> Issues { get; set; }
        public DbSet<CleaningLog> CleaningLogs { get; set; }
        public DbSet<WorkerActivityLog> WorkerActivityLogs { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
