using Microsoft.EntityFrameworkCore;
using BankingAppWithoutCleanArchitecture.Models;

namespace BankingAppWithoutCleanArchitecture.Data
{
    public class BankingDbContext : DbContext
    {
        public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options)
        {
        }

        public DbSet<BankAccount> BankAccounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed initial data
            modelBuilder.Entity<BankAccount>().HasData(
                new BankAccount { Id = 1, OwnerName = "Alice", Balance = 1000m, CreatedAt = DateTime.UtcNow },
                new BankAccount { Id = 2, OwnerName = "Bob", Balance = 500m, CreatedAt = DateTime.UtcNow }
            );
        }
    }
}
