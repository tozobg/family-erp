using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FERP.Models;

namespace FERP.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
    {
        public DbSet<Family> Families { get; set; } = null!;

        public DbSet<FamilyMember> FamilyMembers { get; set; } = null!;

        public DbSet<FamilySettings> FamilySettings { get; set; } = null!;

        public DbSet<FinancialAccount> FinancialAccounts { get; set; } = null!;

        public DbSet<Category> Categories { get; set; } = null!;

        public DbSet<Transaction> Transactions { get; set; } = null!;

        public DbSet<Transfer> Transfers { get; set; } = null!;

        public DbSet<RecurringTransaction> RecurringTransactions { get; set; } = null!;

        public DbSet<RecurringTransactionSkip> RecurringTransactionSkips { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
        }
    }
}
