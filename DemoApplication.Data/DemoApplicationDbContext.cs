using Microsoft.EntityFrameworkCore;
using DemoApplication.Data.Entities;

namespace DemoApplication.Data
{
    public class DemoApplicationDbContext : DbContext
    {
        public DemoApplicationDbContext(DbContextOptions<DemoApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<CardReplacement> CardReplacements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(256);
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
                entity.Property(e => e.OTP).HasMaxLength(10);
                entity.Property(e => e.PasswordResetToken).HasMaxLength(256);
            });

            // Configure BankAccount entity
            modelBuilder.Entity<BankAccount>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.AccountNumber);
                entity.Property(e => e.AccountName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AccountNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.BankName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.IFSCCode).HasMaxLength(50);
                entity.Property(e => e.BranchName).HasMaxLength(50);
                entity.Property(e => e.AccountType).IsRequired();
                entity.Property(e => e.Currency).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
            });

            // Configure CardReplacement entity
            modelBuilder.Entity<CardReplacement>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId);
                entity.Property(e => e.CardHolderName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CardNumberLast4).IsRequired().HasMaxLength(50);
                entity.Property(e => e.BankName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CardType).IsRequired();
                entity.Property(e => e.ReplacementReason).IsRequired();
                entity.Property(e => e.AdditionalNotes).HasMaxLength(500);
                entity.Property(e => e.RequestStatus).IsRequired();
                entity.Property(e => e.DeliveryAddress).IsRequired().HasMaxLength(500);
                entity.Property(e => e.ContactPhone).IsRequired().HasMaxLength(20);
            });
        }
    }
}
