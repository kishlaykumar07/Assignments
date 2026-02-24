using Microsoft.EntityFrameworkCore;
using MoneyTransferAPI.Entities;

namespace MoneyTransferAPI.Data
{
    /// <summary>
    /// Application database context
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Accounts DbSet
        /// </summary>
        public DbSet<Account> Accounts { get; set; }

        /// <summary>
        /// Transactions DbSet
        /// </summary>
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Account configuration
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.AccountId);
                entity.HasIndex(e => e.AccountNumber).IsUnique();
                entity.Property(e => e.AccountNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.AccountHolderName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Currency).IsRequired().HasMaxLength(3);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
                entity.Property(e => e.RowVersion).IsRowVersion();
            });

            // Transaction configuration
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.TransactionId);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Currency).IsRequired().HasMaxLength(3);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Description).HasMaxLength(500);

                // Foreign key relationships
                entity.HasOne(e => e.SourceAccount)
                    .WithMany()
                    .HasForeignKey(e => e.SourceAccountId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.TargetAccount)
                    .WithMany()
                    .HasForeignKey(e => e.TargetAccountId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed sample accounts
            modelBuilder.Entity<Account>().HasData(
                new Account
                {
                    AccountId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    AccountNumber = "ACC001",
                    AccountHolderName = "John Doe",
                    Balance = 10000.00m,
                    Currency = "USD",
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Account
                {
                    AccountId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    AccountNumber = "ACC002",
                    AccountHolderName = "Jane Smith",
                    Balance = 5000.00m,
                    Currency = "USD",
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Account
                {
                    AccountId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    AccountNumber = "ACC003",
                    AccountHolderName = "Bob Johnson",
                    Balance = 15000.00m,
                    Currency = "USD",
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
